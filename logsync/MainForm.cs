using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using EQLogParser;
using EQLogParser.Helpers;

namespace LogSync
{
    public partial class MainForm : Form
    {
        private const int MaxRecentLogs = 8;
        private const int MaxCombine = 500;
        private const string UploadFailed = "Failed";

        // fight list column indexes (must match the designer column order)
        private const int ColMob = 0, ColZone = 1, ColWhen = 2, ColHP = 3, ColTime = 4, ColDPS = 5, ColParty = 6, ColResult = 7, ColUpload = 8;

        private readonly IConfigAdapter config;
        private readonly SpellParser spells = new SpellParser();
        private readonly Uploader uploader;

        private LogSession session;
        // tracks sessions that are still shutting down so a new session doesn't start until the old one has fully exited
        private Task stopping = Task.CompletedTask;
        private bool closeReady;
        private bool closePending;
        private bool manualUploadBusy;
        private bool lootUploading;
        // true once the log reader has caught up to the end of the file and is following new lines
        private bool caughtUp;

        // every fight in arrival order
        private readonly List<FightInfo> fightList = new List<FightInfo>(2000);
        // the filtered + sorted subset shown in the virtual list view
        private List<FightInfo> view = new List<FightInfo>();
        private readonly IComparer<FightInfo> fightComparer;
        private int sortColumn = ColWhen;
        private bool sortDescending = true;
        private bool hideTrash;
        private readonly string[] fightColumnTitles;

        private readonly Dictionary<string, string> uploadStatus = new Dictionary<string, string>();
        private List<LootInfo> lootList = new List<LootInfo>();

        private bool selectionUpdatePending;
        // set while re-applying an unchanged selection (e.g. shifting indices after an insert)
        private bool suppressSelectionEvents;
        private Font boldFont;
        private Font linkFont;
        private readonly Font defaultCommandFont;
        // list/chart divider position, shared by the Damage, Tanking and Healing tabs
        private int detailSplitDistance;

        public MainForm()
        {
            InitializeComponent();
            SetDoubleBuffered(lvFights);
            SetDoubleBuffered(lvPlayers);
            SetDoubleBuffered(lvTanking);
            // tool strips use the system menu font (9pt) rather than the app default, so match them to the window
            toolStrip.Font = tsSearch.Font = statusStrip.Font = fightsMenu.Font = Font;
            // bold marks the main command in the right-click menu
            defaultCommandFont = new Font(fightsMenu.Font, FontStyle.Bold);
            cmdUpload.Font = defaultCommandFont;
            SetDoubleBuffered(lvHealing);
            // the "vs. Top" columns are drawn as bars in each tab's color
            colShare.Tag = Color.FromArgb(0x1f, 0x77, 0xb4);
            colTakenShare.Tag = Color.FromArgb(0xd6, 0x27, 0x28);
            colHealShare.Tag = Color.FromArgb(0x2c, 0xa0, 0x2c);
            config = new RegConfigAdapter();
            uploader = new Uploader(LogInfo);
            fightComparer = Comparer<FightInfo>.Create(CompareFights);
            fightColumnTitles = lvFights.Columns.Cast<ColumnHeader>().Select(x => x.Text).ToArray();
            tsSearch.TextBox.PlaceholderText = "Search mob, zone or player";
            lvFights.ShowItemToolTips = true;
            Disposed += (s, e) =>
            {
                boldFont?.Dispose();
                linkFont?.Dispose();
                defaultCommandFont.Dispose();
            };

            UpdateSortIndicator();
            UpdateAutoUpload();
            UpdateCounts();
            UpdateCommands();
            ShowSelection();
        }


        #region Form lifecycle

        private void MainForm_Load(object sender, EventArgs e)
        {
            RestoreLayout();

            hideTrash = config.Read("hideTrash") == "1";
            tsHideTrash.Checked = hideTrash;

            // seed the recent list with the last file opened by older versions
            var last = config.Read("filename");
            if (!String.IsNullOrEmpty(last) && ReadRecentLogs().Count == 0)
                AddRecentLog(last);
            RebuildRecentMenu();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            // refresh the screen before we run tasks that may make it look frozen
            Refresh();

            // open the last log file
            var path = config.Read("filename");
            if (File.Exists(path))
            {
                WatchFile(path);
            }
            else
            {
                var dir = new DirectoryInfo(@"C:/Users/Public/Daybreak Game Company/Installed Games/Everquest/Logs");
                if (dir.Exists)
                    openLogDialog.InitialDirectory = dir.FullName;

                dir = new DirectoryInfo(@"C:/Users/Public/Sony Online Entertainment/Installed Games/Everquest/Logs");
                if (dir.Exists)
                    openLogDialog.InitialDirectory = dir.FullName;

                LogInfo("Click Open to select your EverQuest log file.");
            }

            _ = ConnectAsync();
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // second pass: the session has been shut down, let the form close
            if (closeReady)
                return;

            // FormClosing can't be awaited, so cancel this close, shut down the session, then close again.
            // this guarantees the reader has exited (and the player list was saved) before the form is disposed.
            e.Cancel = true;
            if (closePending)
                return;
            closePending = true;

            SaveLayout();
            StopSession();
            // don't let a stuck reader hold the app open forever
            await Task.WhenAny(stopping, Task.Delay(5000));

            closeReady = true;
            Close();
        }

        #endregion


        #region Log session

        /// <summary>
        /// Stop the current session (if any). The shutdown is tracked by the <see cref="stopping"/> task.
        /// </summary>
        private void StopSession()
        {
            if (session == null)
                return;

            var old = session;
            session = null;
            stopping = Task.WhenAll(stopping, old.StopAsync());
        }

        /// <summary>
        /// Start monitoring a log file from a background task.
        /// </summary>
        private async void WatchFile(string path)
        {
            if (closePending)
                return;

            if (!File.Exists(path))
            {
                LogInfo("File not found: " + path);
                RemoveRecentLog(path);
                return;
            }

            LogSession next;
            try
            {
                next = new LogSession(path, spells, config);
            }
            catch (ArgumentException ex)
            {
                LogInfo(ex.Message);
                return;
            }

            // stop the previous session and wait until its reader has exited.
            // once stopped it raises no more events, so its fights can't leak into the new list.
            StopSession();
            // claim the slot so that if WatchFile is called again while we're waiting, only the newest call wins
            session = next;
            await stopping;
            if (session != next || closePending)
                return;

            // always disable auto uploads when opening a file to avoid accidentally uploading a lot of data
            caughtUp = false;
            tsAutoUpload.Checked = false;
            UpdateAutoUpload();

            // reset UI
            lvFights.SelectedIndices.Clear();
            fightList.Clear();
            view.Clear();
            lvFights.VirtualListSize = 0;
            ShowSelection();
            lblStatus.Text = "Opening…";
            lblStatus.Visible = true;
            progressBar.Value = 0;
            progressBar.Visible = true;
            var who = next.Open.Server != null ? $"{next.Open.Player} ({next.Open.Server})" : next.Open.Player;
            Text = $"{who} — {Application.ProductName}";
            openLogDialog.InitialDirectory = Path.GetDirectoryName(path);

            config.Write("filename", path);
            AddRecentLog(path);
            LogInfo("Loading " + path);

            // session events are raised on the UI thread so no Invoke/BeginInvoke is needed
            next.FightFinished += f => AddFight(f);
            next.LootFound += AddLoot;
            next.Message += LogInfo;
            next.ProgressChanged += Session_ProgressChanged;
            next.Start();

            UpdateCounts();
            UpdateCommands();
        }

        private void Session_ProgressChanged(LogReaderStatus p)
        {
            var done = p.Percent > 0.99;
            if (done)
            {
                // progress is only shown while catching up
                lblStatus.Visible = false;
                progressBar.Visible = false;
            }
            else
            {
                lblStatus.Text = "Reading log " + p.Percent.ToString("P0");
                lblStatus.ToolTipText = p.Notes;
                lblStatus.Visible = true;
                progressBar.Visible = true;
                progressBar.Value = Math.Clamp((int)(p.Percent * 100), 0, 100);
            }

            if (done != caughtUp)
            {
                caughtUp = done;
                UpdateAutoUpload();
            }
        }

        private void AddFight(FightInfo f)
        {
            if (f.Zone == null)
                f.Zone = "Unknown";

            // ignore mobs we may have hit but blurred, rooted, or otherwise ignored
            if (IsTrashMob(f) && f.Status == FightStatus.Timeout)
                return;

            fightList.Add(f);
            if (IsVisible(f))
                InsertIntoView(f);
            UpdateCounts();

            if (tsAutoUpload.Checked && f.Status == FightStatus.Killed && !IsTrashMob(f))
                _ = UploadFight(f);

            if (tsAutoUpload.Checked && lootList.Count >= 10)
                _ = UploadLoot();
        }

        private void AddLoot(LootInfo l)
        {
            if (LootTracker.IsStandardServer(l.Server))
            {
                lootList.Add(l);
            }
        }

        private void LogInfo(string text)
        {
            if (InvokeRequired)
            {
                // BeginInvoke so a background caller never blocks waiting on the UI thread
                BeginInvoke(() => LogInfo(text));
                return;
            }

            textLog.AppendText($"{DateTime.Now:HH:mm:ss}  {text}\r\n");
            lblMessage.Text = text;
        }

        #endregion


        #region Fight list (filtering, sorting, display)

        private void lvFights_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            // the list view can briefly ask for rows that no longer exist while the view is being swapped
            if (e.ItemIndex >= view.Count)
            {
                e.Item = new ListViewItem("") { SubItems = { "", "", "", "", "", "", "", "" } };
                return;
            }

            var f = view[e.ItemIndex];
            var item = new ListViewItem(f.Name);
            item.SubItems.Add(f.Zone);
            item.SubItems.Add(FormatWhen(f.UpdatedOn));
            item.SubItems.Add(FightUtils.FormatNum(f.HP));
            item.SubItems.Add(FormatDuration(f.Duration));
            item.SubItems.Add(FightUtils.FormatNum(GetDps(f)));
            item.SubItems.Add($"{f.Party} ({f.Participants.Count(x => x.OutboundHitSum > 0)})");
            item.SubItems.Add(GetResultText(f));
            var upload = item.SubItems.Add(GetUploadText(f));
            if (IsTrashMob(f) && f.MobCount <= 1)
            {
                item.ForeColor = SystemColors.GrayText;
                item.ToolTipText = "Trash: a short or low-HP fight. Not auto-uploaded.";
            }
            else if (f.MobNotes != null)
            {
                item.ToolTipText = f.MobNotes;
            }

            // fights that can be uploaded get a clickable "Upload"/"Retry" link (see lvFights_MouseClick)
            if (GetUploadLink(f) is string link)
            {
                // per sub item styles turn off the row's style, so copy the row's color to the other cells
                item.UseItemStyleForSubItems = false;
                foreach (ListViewItem.ListViewSubItem sub in item.SubItems)
                    sub.ForeColor = item.ForeColor;
                upload.Text = link;
                upload.ForeColor = SystemColors.HotTrack;
                upload.Font = GetLinkFont();
            }
            e.Item = item;
        }

        private void lvFights_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == sortColumn)
            {
                sortDescending = !sortDescending;
            }
            else
            {
                sortColumn = e.Column;
                // numbers and dates are most useful largest/newest first; text is most useful A-Z
                sortDescending = e.Column is ColWhen or ColHP or ColTime or ColDPS;
            }
            UpdateSortIndicator();
            RebuildView();
        }

        private void UpdateSortIndicator()
        {
            for (var i = 0; i < lvFights.Columns.Count; i++)
                lvFights.Columns[i].Text = fightColumnTitles[i] + (i == sortColumn ? (sortDescending ? " ▼" : " ▲") : "");
        }

        private int CompareFights(FightInfo a, FightInfo b)
        {
            var c = sortColumn switch
            {
                ColMob => String.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
                ColZone => String.Compare(a.Zone, b.Zone, StringComparison.OrdinalIgnoreCase),
                ColWhen => a.UpdatedOn.CompareTo(b.UpdatedOn),
                ColHP => a.HP.CompareTo(b.HP),
                ColTime => a.Duration.CompareTo(b.Duration),
                ColDPS => GetDps(a).CompareTo(GetDps(b)),
                ColParty => String.Compare(a.Party, b.Party, StringComparison.OrdinalIgnoreCase),
                ColResult => String.Compare(GetResultText(a), GetResultText(b), StringComparison.Ordinal),
                ColUpload => String.Compare(GetUploadText(a), GetUploadText(b), StringComparison.Ordinal),
                _ => 0
            };
            if (c == 0)
                c = a.UpdatedOn.CompareTo(b.UpdatedOn);
            return sortDescending ? -c : c;
        }

        private bool IsVisible(FightInfo f)
        {
            // combined fights are always shown so they don't vanish right after being created
            if (f.MobCount > 1)
                return true;

            if (hideTrash && IsTrashMob(f))
                return false;

            var search = tsSearch.Text.Trim();
            if (search.Length == 0)
                return true;

            return f.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || f.Zone.Contains(search, StringComparison.OrdinalIgnoreCase)
                || f.Participants.Any(x => x.Name.StartsWith(search, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Insert a fight into the view at its sorted position and keep the current selection pointing at the same fights.
        /// </summary>
        private int InsertIntoView(FightInfo f)
        {
            var index = view.BinarySearch(f, fightComparer);
            if (index < 0)
                index = ~index;

            // selected indices at or after the insert point need to shift down by one
            var selected = lvFights.SelectedIndices.Cast<int>().ToList();
            var shift = selected.Any(x => x >= index);

            view.Insert(index, f);
            if (shift)
            {
                // the same fights stay selected so there's no need to refresh the details panel
                suppressSelectionEvents = true;
                try
                {
                    lvFights.BeginUpdate();
                    lvFights.SelectedIndices.Clear();
                    lvFights.VirtualListSize = view.Count;
                    foreach (var i in selected)
                        lvFights.SelectedIndices.Add(i >= index ? i + 1 : i);
                    lvFights.EndUpdate();
                }
                finally
                {
                    suppressSelectionEvents = false;
                }
            }
            else
            {
                lvFights.VirtualListSize = view.Count;
                lvFights.Invalidate();
            }
            return index;
        }

        /// <summary>
        /// Rebuild the view after the filter or sort order changes, keeping the same fights selected.
        /// </summary>
        private void RebuildView()
        {
            var selected = GetSelectedFights();

            // clear the selection while the old view is still in place: deselecting raises ItemSelectionChanged,
            // which fetches the old rows by index and would read past the end of a shorter new view
            lvFights.BeginUpdate();
            lvFights.SelectedIndices.Clear();

            var next = fightList.Where(IsVisible).ToList();
            next.Sort(fightComparer);
            view = next;
            lvFights.VirtualListSize = view.Count;
            SelectFights(selected);
            lvFights.EndUpdate();
            lvFights.Invalidate();
            UpdateCounts();
        }

        private void SelectFights(ICollection<FightInfo> fights, bool scrollTo = false)
        {
            var set = fights as HashSet<FightInfo> ?? new HashSet<FightInfo>(fights);
            lvFights.BeginUpdate();
            lvFights.SelectedIndices.Clear();
            var first = -1;
            if (set.Count > 0)
            {
                for (var i = 0; i < view.Count; i++)
                {
                    if (set.Contains(view[i]))
                    {
                        lvFights.SelectedIndices.Add(i);
                        if (first < 0)
                            first = i;
                    }
                }
            }
            lvFights.EndUpdate();
            if (scrollTo && first >= 0)
                lvFights.EnsureVisible(first);
            QueueSelectionUpdate();
        }

        private List<FightInfo> GetSelectedFights()
        {
            return lvFights.SelectedIndices.Cast<int>().Where(i => i < view.Count).Select(i => view[i]).ToList();
        }

        private void tsSearch_TextChanged(object sender, EventArgs e)
        {
            RebuildView();

            if (!String.IsNullOrWhiteSpace(tsSearch.Text))
            {
                // select the top match so its details show while typing, and Enter/Down continues from it in the list
                if (view.Count > 0)
                {
                    SelectFights(new[] { view[0] });
                    lvFights.FocusedItem = lvFights.Items[0];
                    lvFights.EnsureVisible(0);
                }
            }
            else if (lvFights.SelectedIndices.Count > 0)
            {
                // search cleared: keep whatever was picked from the results in view
                lvFights.EnsureVisible(lvFights.SelectedIndices[0]);
            }
        }

        /// <summary>
        /// Keys for the search box. These are handled at the form level because the toolbar swallows Escape
        /// before the text box's KeyDown event sees it.
        /// </summary>
        private bool ProcessSearchKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Escape:
                    // first Escape clears the search, a second one returns to the list
                    if (tsSearch.Text.Length > 0)
                        tsSearch.Text = "";
                    else
                        lvFights.Focus();
                    return true;
                case Keys.Enter:
                case Keys.Down:
                    lvFights.Focus();
                    return true;
            }
            return false;
        }

        private void HideTrash_Click(object sender, EventArgs e)
        {
            hideTrash = !hideTrash;
            tsHideTrash.Checked = hideTrash;
            RebuildView();
        }

        private void Find_Click(object sender, EventArgs e)
        {
            tsSearch.Focus();
            tsSearch.SelectAll();
        }

        private void UpdateCounts()
        {
            lblFightCount.Text = view.Count == fightList.Count
                ? $"{fightList.Count} fights"
                : $"{view.Count} of {fightList.Count} fights";
        }

        #endregion


        #region Selection and fight details

        private void lvFights_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            QueueSelectionUpdate();
        }

        private void lvFights_VirtualItemsSelectionRangeChanged(object sender, ListViewVirtualItemsSelectionRangeChangedEventArgs e)
        {
            QueueSelectionUpdate();
        }

        /// <summary>
        /// Selection events can fire once per item (e.g. Ctrl+A) so coalesce them into a single update.
        /// </summary>
        private void QueueSelectionUpdate()
        {
            if (selectionUpdatePending || suppressSelectionEvents || !IsHandleCreated)
                return;
            selectionUpdatePending = true;
            BeginInvoke(() =>
            {
                selectionUpdatePending = false;
                UpdateCommands();
                ShowSelection();
            });
        }

        private void ShowSelection()
        {
            var selected = GetSelectedFights();
            if (selected.Count == 0)
            {
                ShowFight(null, "No fight selected", "Select a fight to see its details. Select several to see combined totals.");
                return;
            }

            if (selected.Count == 1)
            {
                ShowFight(selected[0]);
                return;
            }

            // multiple fights: preview what combining them would look like
            var originals = GetCombinable(selected);
            if (originals.Count < 2 || selected.Count > MaxCombine)
            {
                ShowFight(null, $"{selected.Count} fights selected", $"Combined totals are available for 2 to {MaxCombine} single fights.");
                return;
            }

            var total = new MergedFightInfo(originals);
            total.Finish();
            var skipped = selected.Count - originals.Count;
            ShowFight(total, $"{originals.Count} fights selected — combined totals",
                skipped > 0 ? $"{skipped} combined/raid fights not included" : null);
        }

        private void ShowFight(FightInfo f, string title = null, string info = null)
        {
            lblFightName.Text = title ?? f?.Name ?? "";
            lblFightInfo.Text = f == null ? (info ?? "") : DescribeFight(f) + (info != null ? " · " + info : "");

            lvPlayers.BeginUpdate();
            lvPlayers.Items.Clear();
            if (f != null && f.Participants.Count > 0)
            {
                var top = Math.Max(1, f.Participants.Max(x => x.OutboundHitSum));
                var duration = Math.Max(1, f.Duration);
                foreach (var p in f.Participants.Where(x => x.OutboundHitSum > 0))
                {
                    var share = (double)p.OutboundHitSum / top;
                    var item = new ListViewItem(p.Name) { Tag = share };
                    item.SubItems.Add(p.Class ?? "");
                    item.SubItems.Add(FightUtils.FormatNum(p.OutboundHitSum));
                    item.SubItems.Add(share.ToString("P0"));
                    item.SubItems.Add(FormatDuration(p.Duration));
                    item.SubItems.Add(FightUtils.FormatNum(p.OutboundHitSum / duration));
                    var notes = String.Join(", ", p.AttackTypes.Take(4).Select(x => $"{FightUtils.FormatNum(x.HitSum / duration)} {x.Type}"));
                    var other = p.AttackTypes.Skip(4).Sum(x => x.HitSum);
                    if (other > 0)
                        notes += $", {FightUtils.FormatNum(other / duration)} other";
                    if (p.Buffs.Any(x => x.Name == BuffTracker.DEATH))
                        notes = "DIED - " + notes;
                    item.SubItems.Add(notes);
                    // highlight the log owner
                    if (p.Name == f.Player)
                        item.Font = GetBoldFont();
                    lvPlayers.Items.Add(item);
                }
            }
            lvPlayers.EndUpdate();

            damageChart.SetFight(f);
            ShowTanking(f);
            tankingChart.SetFight(f);
            ShowHealing(f);
            healingChart.SetFight(f);
        }

        private void ShowTanking(FightInfo f)
        {
            lvTanking.BeginUpdate();
            lvTanking.Items.Clear();
            var tanks = f?.Participants.Where(x => x.InboundHitSum > 0 || x.InboundMissCount > 0).OrderByDescending(x => x.InboundHitSum).ToList();
            if (tanks?.Count > 0)
            {
                var top = Math.Max(1, tanks.Max(x => x.InboundHitSum));
                foreach (var p in tanks)
                {
                    var share = (double)p.InboundHitSum / top;
                    var item = new ListViewItem(p.Name) { Tag = share };
                    item.SubItems.Add(GetClassText(p));
                    item.SubItems.Add(FightUtils.FormatNum(p.InboundHitSum));
                    item.SubItems.Add(share.ToString("P0"));
                    item.SubItems.Add(p.InboundHitCount.ToString("N0"));
                    // melee defenses in the standard order. "unknown" is logged for strikethrough hits, which landed anyway,
                    // and anything outside the list (e.g. spell resists) isn't a melee avoidance
                    var defenses = p.DefenseTypes
                        .Where(x => x.Count > 0 && x.Type != "unknown" && Array.IndexOf(FightMiss.MissOrder, x.Type) >= 0)
                        .OrderBy(x => Array.IndexOf(FightMiss.MissOrder, x.Type))
                        .ToList();
                    // share of melee swings that were avoided
                    var avoided = defenses.Sum(x => x.Count);
                    var swings = p.InboundMeleeCount + avoided;
                    item.SubItems.Add(swings > 0 ? ((double)avoided / swings).ToString("P0") : "");
                    item.SubItems.Add(p.InboundHealSum > 0 ? FightUtils.FormatNum(p.InboundHealSum) : "");
                    item.SubItems.Add(p.DeathCount > 0 ? p.DeathCount.ToString() : "");
                    item.SubItems.Add(String.Join(", ", defenses.Select(x => $"{x.Count} {x.Type}")));
                    if (p.Name == f.Player)
                        item.Font = GetBoldFont();
                    lvTanking.Items.Add(item);
                }
            }
            lvTanking.EndUpdate();
        }

        private void ShowHealing(FightInfo f)
        {
            lvHealing.BeginUpdate();
            lvHealing.Items.Clear();
            if (f != null)
            {
                // pet healing is credited to the owner, the same as damage and the healing timeline
                var names = f.Participants.Select(x => x.Name).ToHashSet();
                var healers = f.Participants
                    .Where(x => x.OutboundHealSum > 0)
                    .GroupBy(x => x.PetOwner != null && names.Contains(x.PetOwner) ? x.PetOwner : x.Name)
                    .Select(g => (
                        Name: g.Key,
                        Source: f.Participants.FirstOrDefault(x => x.Name == g.Key) ?? g.First(),
                        Members: g.ToList(),
                        Sum: g.Sum(x => (long)x.OutboundHealSum),
                        FullSum: g.Sum(x => (long)x.OutboundFullHealSum)))
                    .OrderByDescending(x => x.Sum)
                    .ToList();

                var top = Math.Max(1, healers.Select(x => x.Sum).DefaultIfEmpty(0).Max());
                var duration = Math.Max(1, f.Duration);
                foreach (var h in healers)
                {
                    var share = (double)h.Sum / top;
                    var item = new ListViewItem(h.Name) { Tag = share };
                    item.SubItems.Add(GetClassText(h.Source));
                    item.SubItems.Add(FightUtils.FormatNum(h.Sum));
                    item.SubItems.Add(share.ToString("P0"));
                    item.SubItems.Add(FightUtils.FormatNum(h.Sum / duration));
                    // full amount is what the heal would have landed for on a target with no missing HP
                    var overheal = h.FullSum > h.Sum ? 1 - (double)h.Sum / h.FullSum : 0;
                    item.SubItems.Add(overheal.ToString("P0"));
                    var targets = h.Members.SelectMany(x => x.Heals)
                        .GroupBy(x => x.Target)
                        .Select(g => (g.Key, g.Sum(x => x.HitSum)));
                    item.SubItems.Add(FormatTop(targets, 4));
                    var spells = h.Members.SelectMany(m => m.Spells.Where(x => x.Type == "heal")
                        .Select(x => (Name: m.Name != h.Name ? "pet:" + x.Name : x.Name, x.HitSum)));
                    item.SubItems.Add(FormatTop(spells, 3));
                    if (h.Name == f.Player)
                        item.Font = GetBoldFont();
                    lvHealing.Items.Add(item);
                }
            }
            lvHealing.EndUpdate();
        }

        /// <summary>
        /// Format the largest few amounts as "name 1.2M, name 300K, ..." with the rest summed as "other".
        /// </summary>
        private static string FormatTop(IEnumerable<(string Name, long Sum)> values, int count)
        {
            var sorted = values.Where(x => x.Sum > 0).OrderByDescending(x => x.Sum).ToList();
            var text = String.Join(", ", sorted.Take(count).Select(x => $"{x.Name} {FightUtils.FormatNum(x.Sum)}"));
            var other = sorted.Skip(count).Sum(x => x.Sum);
            if (other > 0)
                text += $", other {FightUtils.FormatNum(other)}";
            return text;
        }

        private static string GetClassText(FightParticipant p)
        {
            return p.PetOwner != null ? $"pet of {p.PetOwner}" : p.Class ?? "";
        }

        private static string DescribeFight(FightInfo f)
        {
            var parts = new List<string>();
            parts.Add(f.MobCount > 1 && f.MobNotes != null ? f.MobNotes : GetResultText(f));
            parts.Add($"{FightUtils.FormatNum(f.HP)} HP in {FormatDuration(f.Duration)}");
            parts.Add($"{FightUtils.FormatNum(GetDps(f))} DPS");
            parts.Add($"{f.Participants.Count(x => x.OutboundHitSum > 0)} players");
            parts.Add(f.Zone);
            parts.Add(f.StartedOn.ToLocalTime().ToString("g"));
            return String.Join(" · ", parts.Where(x => !String.IsNullOrEmpty(x)));
        }

        private void DetailList_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void DetailList_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            // drawing is done per sub item
        }

        private void DetailList_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            var list = (ListView)sender;
            if (list.Columns[e.ColumnIndex].Tag is not Color baseColor || e.Item.Tag is not double share)
            {
                e.DrawDefault = true;
                return;
            }

            // draw a "% vs top" bar with the percentage to its right
            var g = e.Graphics;
            var bounds = e.Bounds;
            var selected = e.Item.Selected;
            var textColor = selected && list.Focused ? SystemColors.HighlightText : SystemColors.WindowText;
            if (selected)
                g.FillRectangle(list.Focused ? SystemBrushes.Highlight : SystemBrushes.Control, bounds);
            else
                e.DrawBackground();

            var font = e.Item.Font ?? list.Font;
            var pad = font.Height / 4;
            var textWidth = TextRenderer.MeasureText(g, "100%", font).Width;
            var barMax = bounds.Width - textWidth - pad * 3;
            if (barMax > 0)
            {
                var bar = new Rectangle(bounds.Left + pad, bounds.Top + pad, Math.Max(1, (int)(barMax * share)), bounds.Height - pad * 2);
                var barColor = selected && list.Focused ? Color.FromArgb(160, SystemColors.HighlightText) : baseColor;
                using var brush = new SolidBrush(barColor);
                g.FillRectangle(brush, bar);
            }
            var textBounds = new Rectangle(bounds.Right - textWidth - pad, bounds.Top, textWidth, bounds.Height);
            TextRenderer.DrawText(g, e.SubItem.Text, font, textBounds, textColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        private Font GetLinkFont()
        {
            if (linkFont == null || linkFont.Size != lvFights.Font.Size || linkFont.FontFamily.Name != lvFights.Font.FontFamily.Name)
            {
                linkFont?.Dispose();
                linkFont = new Font(lvFights.Font, FontStyle.Underline);
            }
            return linkFont;
        }

        private Font GetBoldFont()
        {
            // recreated if the list font changes (e.g. after a DPI change)
            if (boldFont == null || boldFont.Size != lvPlayers.Font.Size || boldFont.FontFamily.Name != lvPlayers.Font.FontFamily.Name)
            {
                boldFont?.Dispose();
                boldFont = new Font(lvPlayers.Font, FontStyle.Bold);
            }
            return boldFont;
        }

        #endregion


        #region Fight commands (menu, toolbar, keyboard)

        private void UpdateCommands()
        {
            var selected = GetSelectedFights();
            var n = selected.Count;
            var combinable = n <= MaxCombine ? GetCombinable(selected).Count : 0;

            tsUpload.Text = n > 0 ? $"Upload ({n})" : "Upload";
            tsUpload.Enabled = cmdUpload.Enabled = n > 0 && !manualUploadBusy;

            tsCombine.Text = combinable >= 2 ? $"Combine ({combinable})" : "Combine";
            tsCombine.Enabled = cmdCombine.Enabled = combinable >= 2;

            cmdRename.Enabled = n == 1;
            cmdCopySummary.Enabled = cmdCopyJson.Enabled = n > 0;
            cmdSelectSameDate.Enabled = cmdSelectSameZone.Enabled = n > 0;
            cmdSelectAll.Enabled = view.Count > 0;
        }

        private void fightsMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            UpdateCommands();
        }

        /// <summary>
        /// Form-wide keyboard shortcuts. The right-click menu's own shortcuts (F2, Ctrl+U) only fire when the fight list has focus.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tsSearch.Focused && ProcessSearchKey(keyData))
                return true;

            switch (keyData)
            {
                case Keys.Control | Keys.O:
                    Open_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.F:
                    Find_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Control | Keys.U:
                    if (tsUpload.Enabled)
                        Upload_Click(this, EventArgs.Empty);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void lvFights_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                SelectAll_Click(sender, e);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.Shift && e.KeyCode == Keys.C)
            {
                CopyJson_Click(sender, e);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                CopySummary_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void Combine_Click(object sender, EventArgs e)
        {
            var originals = GetCombinable(GetSelectedFights());
            if (originals.Count < 2 || originals.Count > MaxCombine)
                return;

            var total = new MergedFightInfo(originals);
            total.Finish();
            // default to the biggest mob's name; the user is prompted to rename it below
            total.Name = originals.OrderByDescending(x => x.HP).First().Name + $" (+{originals.Count - 1})";
            AddFight(total);

            SelectFights(new[] { total }, scrollTo: true);
            if (lvFights.SelectedIndices.Count == 1)
                BeginRename(lvFights.SelectedIndices[0]);
        }

        private void Rename_Click(object sender, EventArgs e)
        {
            if (lvFights.SelectedIndices.Count == 1)
                BeginRename(lvFights.SelectedIndices[0]);
        }

        private void BeginRename(int index)
        {
            lvFights.Focus();
            lvFights.LabelEdit = true;
            lvFights.Items[index].BeginEdit();
        }

        private void lvFights_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            lvFights.LabelEdit = false;

            // label is null if the edit was cancelled or nothing changed
            if (e.Label == null)
                return;

            if (String.IsNullOrWhiteSpace(e.Label))
            {
                e.CancelEdit = true;
                return;
            }

            var f = view[e.Item];
            f.Name = e.Label.Trim();
            // flag as synthetic
            if (f.MobCount == 0)
                f.MobCount = 1;
            // reset status to allow another upload
            uploadStatus.Remove(f.ID);
            uploader.Forget(f.ID);
            lvFights.Invalidate();
            QueueSelectionUpdate();
        }

        private void CopySummary_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedFights();
            if (selected.Count == 0)
                return;

            var writer = new StringWriter();
            foreach (var f in selected.Take(50))
                writer.WriteShortSummary(f);
            Clipboard.SetText(writer.ToString().Trim());
        }

        private void CopyJson_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedFights();
            if (selected.Count == 0)
                return;

            var options = new JsonSerializerOptions() { WriteIndented = true };
            var json = selected.Count == 1 ? JsonSerializer.Serialize(selected[0], options) : JsonSerializer.Serialize(selected, options);
            Clipboard.SetText(json);
        }

        private void SelectAll_Click(object sender, EventArgs e)
        {
            lvFights.BeginUpdate();
            for (var i = 0; i < view.Count; i++)
                lvFights.SelectedIndices.Add(i);
            lvFights.EndUpdate();
        }

        private void SelectSameDate_Click(object sender, EventArgs e)
        {
            SelectSimilar(false);
        }

        private void SelectSameZone_Click(object sender, EventArgs e)
        {
            SelectSimilar(true);
        }

        /// <summary>
        /// Select all single fights from the same day and party type (and optionally zone) as the first selected fight.
        /// Useful for combining a whole raid night before uploading.
        /// </summary>
        private void SelectSimilar(bool sameZone)
        {
            var anchor = GetSelectedFights().FirstOrDefault();
            if (anchor == null)
                return;

            var date = anchor.StartedOn.ToLocalTime().Date;
            var matches = view.Where(f => f.MobCount == 0
                && f.StartedOn.ToLocalTime().Date == date
                && f.Party == anchor.Party
                && (!sameZone || f.Zone == anchor.Zone));
            SelectFights(matches.ToHashSet());
        }

        private static List<FightInfo> GetCombinable(IEnumerable<FightInfo> fights)
        {
            // MobCount == 0 so that combined fights don't get combined into other fights
            return fights.Where(x => x.MobCount == 0).OrderBy(x => x.StartedOn).ToList();
        }

        #endregion


        #region Uploading

        private async Task<bool> ConnectAsync()
        {
            // the uploader reports connection problems (and version notices) through the activity log
            return await uploader.Hello(config);
        }

        private void UpdateAutoUpload()
        {
            tsAutoUpload.Enabled = caughtUp && session != null;
            tsAutoUpload.ToolTipText = tsAutoUpload.Enabled
                ? "Automatically upload kills (not trash) that finish from now on, plus collected loot"
                : "Available once the log has been read up to the present";
        }

        private void tsAutoUpload_CheckedChanged(object sender, EventArgs e)
        {
            if (tsAutoUpload.Checked && !uploader.IsReady)
                _ = ConnectAsync();
        }

        private async void Upload_Click(object sender, EventArgs e)
        {
            // ignore clicks while a manual upload is already running
            if (manualUploadBusy)
                return;

            manualUploadBusy = true;
            UpdateCommands();
            try
            {
                await UploadSelected();
            }
            finally
            {
                manualUploadBusy = false;
                UpdateCommands();
            }
        }

        private Task UploadSelected()
        {
            return UploadFights(GetSelectedFights());
        }

        private async Task UploadFights(IReadOnlyList<FightInfo> selected)
        {
            if (selected.Count == 0)
                return;

            if (!uploader.IsReady && !await ConnectAsync())
                return;

            await UploadLoot();

            foreach (var f in selected)
                uploadStatus[f.ID] = "Queued";
            lvFights.Invalidate();

            foreach (var f in selected)
            {
                await UploadFight(f);
                // throttle uploads if sending a large batch
                if (selected.Count > 10)
                    await Task.Delay(500);
            }
        }

        private async Task<bool> UploadLoot()
        {
            // only one loot upload at a time -- anything that arrives meanwhile goes out with the next batch
            if (!uploader.IsReady || lootUploading)
                return false;

            if (lootList.Count == 0)
                return true;

            // swap in a fresh list so loot that arrives during the upload isn't lost when the batch completes
            var batch = lootList;
            lootList = new List<LootInfo>();
            lootUploading = true;
            try
            {
                var result = await uploader.UploadLoot(batch);
                // put a failed batch back at the front so it's retried with the next upload
                if (!result)
                    lootList.InsertRange(0, batch);
                return result;
            }
            finally
            {
                lootUploading = false;
            }
        }

        private async Task<bool> UploadFight(FightInfo f)
        {
            if (!uploader.IsReady)
                return false;

            uploadStatus[f.ID] = "Uploading…";
            lvFights.Invalidate();

            var result = await uploader.UploadFight(f);

            uploadStatus[f.ID] = result ? "✓ Uploaded" : UploadFailed;
            lvFights.Invalidate();

            return result;
        }

        /// <summary>
        /// Return the fight whose Upload/Retry link is under the mouse, if any.
        /// Only the link text is clickable, not the whole cell.
        /// </summary>
        private FightInfo HitTestUploadLink(Point location)
        {
            var hit = lvFights.HitTest(location);
            if (hit.Item == null || hit.SubItem == null || hit.Item.Index >= view.Count)
                return null;
            if (hit.Item.SubItems.IndexOf(hit.SubItem) != ColUpload)
                return null;

            var f = view[hit.Item.Index];
            var link = GetUploadLink(f);
            if (link == null)
                return null;

            // sub items have a small left margin before the text
            var bounds = hit.SubItem.Bounds;
            var textWidth = TextRenderer.MeasureText(link, GetLinkFont()).Width;
            return location.X <= bounds.Left + textWidth + LogicalToDeviceUnits(6) ? f : null;
        }

        private void lvFights_MouseMove(object sender, MouseEventArgs e)
        {
            var cursor = HitTestUploadLink(e.Location) != null ? Cursors.Hand : Cursors.Default;
            if (lvFights.Cursor != cursor)
                lvFights.Cursor = cursor;
        }

        private async void lvFights_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || ModifierKeys != Keys.None)
                return;

            var f = HitTestUploadLink(e.Location);
            if (f == null)
                return;

            lvFights.Cursor = Cursors.Default;
            await UploadFights(new[] { f });
        }

        private void Website_Click(object sender, EventArgs e)
        {
            uploader.LaunchBrowser();
        }

        #endregion


        #region Open and recent logs

        private void Open_Click(object sender, EventArgs e)
        {
            if (openLogDialog.ShowDialog() == DialogResult.OK)
                WatchFile(openLogDialog.FileName);
        }

        private List<string> ReadRecentLogs()
        {
            return (config.Read("recentLogs") ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        }

        private void AddRecentLog(string path)
        {
            var list = ReadRecentLogs();
            list.RemoveAll(x => String.Equals(x, path, StringComparison.OrdinalIgnoreCase));
            list.Insert(0, path);
            config.Write("recentLogs", String.Join("\n", list.Take(MaxRecentLogs)));
            RebuildRecentMenu();
        }

        private void RemoveRecentLog(string path)
        {
            var list = ReadRecentLogs();
            if (list.RemoveAll(x => String.Equals(x, path, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                config.Write("recentLogs", String.Join("\n", list));
                RebuildRecentMenu();
            }
        }

        private void RebuildRecentMenu()
        {
            tsOpen.DropDownItems.Clear();
            var list = ReadRecentLogs();
            for (var i = 0; i < list.Count; i++)
            {
                var path = list[i];
                var item = new ToolStripMenuItem($"&{i + 1}  {Path.GetFileName(path)}") { ToolTipText = path };
                item.Click += (s, e) => WatchFile(path);
                tsOpen.DropDownItems.Add(item);
            }
            if (list.Count == 0)
                tsOpen.DropDownItems.Add(new ToolStripMenuItem("No recent logs") { Enabled = false });
        }

        #endregion


        #region Layout persistence

        private void SaveLayout()
        {
            try
            {
                var b = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                var max = WindowState == FormWindowState.Maximized ? 1 : 0;
                config.Write("layout:window", $"{b.X},{b.Y},{b.Width},{b.Height},{max}");
                // sizes inside the window are saved in 96 DPI units so they restore correctly on other monitors
                config.Write("layout:splitter", ToLogical(splitContainer.SplitterDistance).ToString());
                config.Write("layout:fightColumns", String.Join(",", lvFights.Columns.Cast<ColumnHeader>().Select(x => ToLogical(x.Width))));
                config.Write("layout:detailSplit", ToLogical(detailSplitDistance).ToString());
                config.Write("layout:playerColumns", String.Join(",", lvPlayers.Columns.Cast<ColumnHeader>().Select(x => ToLogical(x.Width))));
                config.Write("layout:tankColumns", String.Join(",", lvTanking.Columns.Cast<ColumnHeader>().Select(x => ToLogical(x.Width))));
                config.Write("layout:healColumns", String.Join(",", lvHealing.Columns.Cast<ColumnHeader>().Select(x => ToLogical(x.Width))));
                config.Write("hideTrash", hideTrash ? "1" : "0");
            }
            catch (Exception ex)
            {
                // never block closing because of a settings problem
                LogInfo("Could not save layout: " + ex.Message);
            }
        }

        private void RestoreLayout()
        {
            try
            {
                var w = ParseInts(config.Read("layout:window"));
                if (w?.Length == 5)
                {
                    var bounds = new Rectangle(w[0], w[1], w[2], w[3]);
                    // only restore if the window would still be on a connected screen
                    if (bounds.Width >= MinimumSize.Width && bounds.Height >= MinimumSize.Height
                        && Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(bounds)))
                    {
                        StartPosition = FormStartPosition.Manual;
                        Bounds = bounds;
                    }
                    if (w[4] == 1)
                        WindowState = FormWindowState.Maximized;
                }

                RestoreSplitter(splitContainer, config.Read("layout:splitter"));
                foreach (var split in DetailSplits)
                    RestoreSplitter(split, config.Read("layout:detailSplit"));
                detailSplitDistance = splitDamage.SplitterDistance;

                RestoreColumnWidths(lvFights, config.Read("layout:fightColumns"));
                RestoreColumnWidths(lvPlayers, config.Read("layout:playerColumns"));
                RestoreColumnWidths(lvTanking, config.Read("layout:tankColumns"));
                RestoreColumnWidths(lvHealing, config.Read("layout:healColumns"));
            }
            catch (Exception ex)
            {
                LogInfo("Could not restore layout: " + ex.Message);
            }
        }

        private void RestoreSplitter(SplitContainer split, string value)
        {
            var saved = ParseInts(value);
            if (saved?.Length != 1)
                return;
            var distance = LogicalToDeviceUnits(saved[0]);
            if (distance >= split.Panel1MinSize && distance <= MaxSplitterDistance(split))
                split.SplitterDistance = distance;
        }

        private static int MaxSplitterDistance(SplitContainer split)
        {
            var size = split.Orientation == Orientation.Horizontal ? split.Height : split.Width;
            return size - split.Panel2MinSize - split.SplitterWidth;
        }

        private void RestoreColumnWidths(ListView list, string value)
        {
            var widths = ParseInts(value);
            if (widths == null || widths.Length != list.Columns.Count)
                return;
            for (var i = 0; i < widths.Length; i++)
                list.Columns[i].Width = LogicalToDeviceUnits(Math.Max(20, widths[i]));
        }

        private int ToLogical(int value)
        {
            return (int)Math.Round(value * 96.0 / DeviceDpi);
        }

        private static int[] ParseInts(string value)
        {
            if (String.IsNullOrEmpty(value))
                return null;
            var parts = value.Split(',');
            var result = new int[parts.Length];
            for (var i = 0; i < parts.Length; i++)
                if (!Int32.TryParse(parts[i], out result[i]))
                    return null;
            return result;
        }

        #endregion


        #region Helpers

        /// <summary>
        /// Size the message label to fill the space left over by the other status items.
        /// This replaces ToolStripStatusLabel.Spring, which can permanently hide items after the spring label
        /// if they were ever dropped during an earlier (narrower) layout pass.
        /// </summary>
        private void statusStrip_Layout(object sender, LayoutEventArgs e)
        {
            var used = 0;
            foreach (ToolStripItem item in statusStrip.Items)
            {
                if (item == lblMessage || !item.Available)
                    continue;
                var width = item.AutoSize ? item.GetPreferredSize(Size.Empty).Width : item.Width;
                used += width + item.Margin.Horizontal;
            }
            var remaining = statusStrip.DisplayRectangle.Width - used - lblMessage.Margin.Horizontal - 1;
            var target = Math.Max(LogicalToDeviceUnits(60), remaining);
            // only assign on change since setting the width triggers another layout pass
            if (lblMessage.Width != target)
                lblMessage.Width = target;
        }

        private SplitContainer[] DetailSplits => new[] { splitDamage, splitTanking, splitHealing };

        private void DetailSplit_SplitterMoved(object sender, SplitterEventArgs e)
        {
            // only track moves on the visible tab; hidden tabs may be laid out at a stale size
            var split = (SplitContainer)sender;
            if (split.Visible)
                detailSplitDistance = split.SplitterDistance;
        }

        private void tabsDetail_SelectedIndexChanged(object sender, EventArgs e)
        {
            // keep the list/chart divider in the same place on every tab
            var split = DetailSplits.FirstOrDefault(x => x.Parent == tabsDetail.SelectedTab);
            if (split != null && detailSplitDistance >= split.Panel1MinSize && detailSplitDistance <= MaxSplitterDistance(split) && split.SplitterDistance != detailSplitDistance)
                split.SplitterDistance = detailSplitDistance;
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {
            tabsDetail.SelectedTab = tabActivity;
        }

        private string GetUploadText(FightInfo f)
        {
            return uploadStatus.TryGetValue(f.ID, out var status) ? status : "";
        }

        /// <summary>
        /// The link text shown in the Upload column, or null if the fight is already queued, uploading or uploaded.
        /// </summary>
        private string GetUploadLink(FightInfo f)
        {
            if (!uploadStatus.TryGetValue(f.ID, out var status))
                return "Upload";
            return status == UploadFailed ? "Retry" : null;
        }

        private static string GetResultText(FightInfo f)
        {
            if (f is RaidFightInfo)
                return "Raid";
            if (f.MobCount > 1 || f.Status == FightStatus.Merged)
                return $"Combined ({f.MobCount})";
            return f.Status switch
            {
                FightStatus.Killed => "Killed",
                FightStatus.Timeout => "Timed out",
                _ => f.Status.ToString()
            };
        }

        private static long GetDps(FightInfo f)
        {
            return f.HP / Math.Max(1, f.Duration);
        }

        private static string FormatDuration(int seconds)
        {
            return seconds < 60 ? seconds + "s" : $"{seconds / 60}:{seconds % 60:00}";
        }

        private static string FormatWhen(DateTime utc)
        {
            var t = utc.ToLocalTime();
            var today = DateTime.Today;
            if (t.Date == today)
                return t.ToShortTimeString();
            if (t.Date == today.AddDays(-1))
                return "Yesterday " + t.ToShortTimeString();
            if (t.Year == today.Year)
                return t.ToString("MMM d") + " " + t.ToShortTimeString();
            return t.ToShortDateString() + " " + t.ToShortTimeString();
        }

        private static bool IsTrashMob(FightInfo f)
        {
            return FightInfo.IsTrash(f);
        }

        private static void SetDoubleBuffered(Control control)
        {
            // https://stackoverflow.com/questions/87795/how-to-prevent-flickering-in-listview-when-updating-a-single-listviewitems-text/3886695
            var property = control.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            property.SetValue(control, true, null);
        }

        #endregion
    }
}
