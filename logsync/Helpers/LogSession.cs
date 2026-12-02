using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EQLogParser;
using EQLogParser.Helpers;


namespace LogSync
{
    /// <summary>
    /// Owns everything needed to parse a single log file: the background reader, the trackers and the cancellation token.
    ///
    /// Threading model:
    /// - All parsing runs on a background thread.
    /// - Events are raised on the SynchronizationContext that created the session (i.e. the UI thread), so handlers
    ///   can touch UI controls directly without Invoke/BeginInvoke.
    /// - Once StopAsync() has been called no further events are raised, even if the background thread had already
    ///   queued some. This prevents a stale session from leaking fights into a newly opened log.
    /// </summary>
    public sealed class LogSession
    {
        public string Path { get; }
        public LogOpenEvent Open { get; }

        /// <summary>
        /// The task for the background work (setup + reading). Completes after cancellation or a fatal error.
        /// </summary>
        public Task Completion { get; private set; } = Task.CompletedTask;

        public event Action<FightInfo> FightFinished;
        public event Action<LootInfo> LootFound;
        public event Action<LogReaderStatus> ProgressChanged;
        public event Action<string> Message;

        private readonly SpellParser spells;
        private readonly IConfigAdapter config;
        private readonly SynchronizationContext context;
        private readonly CancellationTokenSource cts = new CancellationTokenSource();
        private volatile bool stopped;
        private bool started;
        private CharTracker charTracker;
        private Task stopTask;

        /// <param name="spells">Shared spell list. Will be loaded on first use if not already loaded.</param>
        /// <param name="config">Used to load/save the known player list for the log's server. Only accessed from the calling thread.</param>
        public LogSession(string path, SpellParser spells, IConfigAdapter config)
        {
            if (String.IsNullOrEmpty(LogOpenEvent.GetPlayerFromFileName(path)))
                throw new ArgumentException($"Cannot open {path} because it doesn't use the standard naming convention.");

            Path = path;
            Open = LogOpenEvent.FromFileName(path);
            this.spells = spells;
            this.config = config;
            context = SynchronizationContext.Current;
        }

        /// <summary>
        /// Start parsing the log on a background thread. Returns immediately; use Completion or StopAsync() to wait for it.
        /// </summary>
        public void Start()
        {
            if (started)
                throw new InvalidOperationException("Session has already been started.");
            started = true;

            // read config on the calling thread so the config adapter never needs to be thread-safe
            var knownPlayers = Open.Server != null ? config.Read("chars:" + Open.Server) : null;

            Completion = Task.Run(() => RunAsync(knownPlayers, cts.Token));
        }

        /// <summary>
        /// Stop the background reader, wait for it to exit, and save the known player list.
        /// Safe to call multiple times. Must be called from the same thread that created the session.
        /// </summary>
        public Task StopAsync()
        {
            return stopTask ??= StopCoreAsync();
        }

        private async Task StopCoreAsync()
        {
            // set before cancelling so any callbacks already queued on the UI thread get dropped
            stopped = true;
            cts.Cancel();

            try
            {
                await Completion;
            }
            catch
            {
                // errors were already reported via the Message event while running
            }

            // the reader has exited so the tracker is no longer being mutated and can be read safely
            if (charTracker != null && Open.Server != null)
                config.Write("chars:" + Open.Server, charTracker.ExportPlayers());

            cts.Dispose();
        }

        private async Task RunAsync(string knownPlayers, CancellationToken token)
        {
            try
            {
                LoadSpells();
                token.ThrowIfCancellationRequested();

                var parser = new LogParser();
                parser.Player = Open.Player;

                var tracker = new CharTracker(spells);
                tracker.Files = new FileService(System.IO.Path.GetDirectoryName(Path) + @"\..\");
                tracker.HandleEvent(Open);
                tracker.ImportPlayers(knownPlayers);

                var fightTracker = new FightTracker(spells, tracker);
                fightTracker.OnFightFinished += f => Post(() => FightFinished?.Invoke(f));
                fightTracker.HandleEvent(Open);

                var lootTracker = new LootTracker();
                lootTracker.OnLoot += l => Post(() => LootFound?.Invoke(l));
                lootTracker.HandleEvent(Open);

                LoadRoster(tracker);

                // only publish the tracker once it's fully initialized; StopAsync() will use it to export players
                charTracker = tracker;
                token.ThrowIfCancellationRequested();

                // all tracker processing in this handler runs on the reader's background thread
                void handler(string line)
                {
                    try
                    {
                        var e = parser.ParseLine(line);
                        if (e != null)
                        {
                            tracker.HandleEvent(e);
                            fightTracker.HandleEvent(e);
                            lootTracker.HandleEvent(e);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log("Error: " + ex.Message);
                        Log("Last Line: " + line);
                    }
                }

                var progress = new CallbackProgress<LogReaderStatus>(p => Post(() => ProgressChanged?.Invoke(p)));
                var reader = new BackgroundLogReader(Path, token, handler, progress);
                await reader.Start();
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // normal shutdown during setup
            }
            catch (Exception ex)
            {
                Log("Error: " + ex.Message);
                Log("Closing " + Path);
                throw;
            }
        }

        private void LoadSpells()
        {
            // we don't know where to find the spells_us.txt file until we open a log file
            // spells should be one folder down from the log folder
            if (spells.IsReady)
                return;

            var spellpath = System.IO.Path.GetDirectoryName(Path) + @"\..\spells_us.txt";
            if (File.Exists(spellpath))
            {
                Log("Loading " + spellpath);
                spells.Load(spellpath);
                if (!spells.IsReady)
                    Log("spells_us.txt could not be loaded. Class detection and buff tracking will not work properly.");
            }
            else
            {
                Log("spells_us.txt not found. Class detection and buff tracking will not work properly.");
            }
        }

        private void LoadRoster(CharTracker tracker)
        {
            // read recent /who roster files to assist player tracking
            if (String.IsNullOrEmpty(Open.Server))
                return;

            var files = new DirectoryInfo(System.IO.Path.GetDirectoryName(Path)).Parent
                .GetFiles("*_" + Open.Server + "-*.txt")
                .Where(x => x.CreationTime > DateTime.Today.AddDays(-14))
                .Take(20);
            foreach (var who in RosterParser.Load(files))
                tracker.HandleEvent(who);
        }

        private void Log(string text)
        {
            Post(() => Message?.Invoke(text));
        }

        /// <summary>
        /// Marshal a callback to the owning thread, dropping it if the session has been stopped in the meantime.
        /// </summary>
        private void Post(Action action)
        {
            if (stopped)
                return;

            if (context == null)
            {
                action();
                return;
            }

            context.Post(_ =>
            {
                if (!stopped)
                    action();
            }, null);
        }

        /// <summary>
        /// IProgress implementation that invokes the callback inline (unlike Progress&lt;T&gt; which captures a context).
        /// </summary>
        private sealed class CallbackProgress<T> : IProgress<T>
        {
            private readonly Action<T> callback;
            public CallbackProgress(Action<T> callback) => this.callback = callback;
            public void Report(T value) => callback(value);
        }
    }
}
