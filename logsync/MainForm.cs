using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using EQLogParser;
using EQLogParser.Helpers;

namespace LogSync
{
    public partial class MainForm : Form
    {
        private readonly IConfigAdapter config;
        //private readonly SynchronizationContext syncContext;
        private LogSession session;
        // tracks sessions that are still shutting down so a new session doesn't start until the old one has fully exited
        private Task stopping = Task.CompletedTask;
        private bool closeReady;
        private bool closePending;
        private bool manualUploadBusy;
        private bool lootUploading;
        private SpellParser spells;
        private List<FightInfo> fightList;
        private List<FightInfo> fightListSearchResults;
        private Dictionary<string, string> fightStatus;
        private List<LootInfo> lootList;
        private Uploader uploader;

        public MainForm()
        {
            InitializeComponent();
            SetDoubleBuffered(lvFights, true);
            config = new RegConfigAdapter();
            //config = new XmlConfigAdapter();
            spells = new SpellParser();
            //parser.MinDate = DateTime.Parse("2020-09-27");
            fightList = new List<FightInfo>(2000);
            fightStatus = new Dictionary<string, string>();
            lootList = new List<LootInfo>();
            uploader = new Uploader(LogInfo);
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            //LogInfo(Application.ExecutablePath);
            Text = Application.ProductName;

            // refresh the screen before we run tasks that may make it look frozen
            Refresh();

            // open the last log file
            var path = config.Read("filename");
            if (File.Exists(path))
            {
                textLogPath.Text = path;
                WatchFile(path);
            }
            else if (String.IsNullOrEmpty(path))
            {
                var dir = new DirectoryInfo(@"C:/Users/Public/Daybreak Game Company/Installed Games/Everquest/Logs");
                if (dir.Exists)
                    openLogDialog.InitialDirectory = dir.FullName;

                dir = new DirectoryInfo(@"C:/Users/Public/Sony Online Entertainment/Installed Games/Everquest/Logs");
                if (dir.Exists)
                    openLogDialog.InitialDirectory = dir.FullName;
            }

            _ = uploader.Hello(config);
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

            StopSession();
            // don't let a stuck reader hold the app open forever
            await Task.WhenAny(stopping, Task.Delay(5000));

            closeReady = true;
            Close();
        }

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

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                textSearch.Focus();
            }

            if (e.Control && e.KeyCode == Keys.A)
            {
                lvFights.BeginUpdate();
                for (var i = 0; i < lvFights.VirtualListSize; i++)
                    lvFights.SelectedIndices.Add(i);
                lvFights.EndUpdate();
            }

            if (e.Control && e.KeyCode == Keys.C)
            {
                var f = GetSelectedListViewFights().FirstOrDefault();
                if (f != null)
                {
                    var json = JsonSerializer.Serialize(f, new JsonSerializerOptions() { WriteIndented = true });
                    Clipboard.SetText(json);
                }
            }
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {
            // ignore clicks (and held-down space key repeats) while a manual upload is already running
            if (manualUploadBusy)
                return;

            manualUploadBusy = true;
            btnUpload.Enabled = false;
            try
            {
                await UploadSelected();
            }
            finally
            {
                manualUploadBusy = false;
                btnUpload.Enabled = true;
            }
        }

        private async Task UploadSelected()
        {
            if (!uploader.IsReady)
            {
                await uploader.Hello(config);
                return;
            }

            await UploadLoot();

            var selected = GetSelectedListViewFights();
            if (selected.Count == 0)
            {
                LogInfo("Nothing to upload. Select some fights from the fight list.");
                return;
            }

            foreach (var f in selected)
            {
                fightStatus[f.ID] = "Queued";
            }
            lvFights.Invalidate();

            foreach (var f in selected)
            {
                await UploadFight(f);
                // throttle uploads if sending a large batch
                if (selected.Count > 10)
                    await Task.Delay(500);
            }
        }

        private void btnCombine_Click(object sender, EventArgs e)
        {
            // MobCount == 0 so that combined fights don't get combined into other fights
            var selected = GetSelectedListViewFights()
                .Where(x => x.MobCount == 0)
                .OrderBy(x => x.StartedOn)
                .ToList();

            var total = new MergedFightInfo(selected);
            total.Finish();
            if (total.MobCount > 1)
            {
                AddFight(total);
                lvFights.LabelEdit = true;
                lvFights.Items[0].BeginEdit();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            uploader.LaunchBrowser();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var result = openLogDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                textLogPath.Text = openLogDialog.FileName;
                WatchFile(openLogDialog.FileName);
            }
        }

        private void textSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                textSearch.Text = "";
                lvFights.SelectedIndices.Clear();
            }
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(textSearch.Text))
            {
                fightListSearchResults = fightList
                    .Where(IsFilterMatch)
                    .ToList();
                lvFights.VirtualListSize = fightListSearchResults.Count;
            }
            else
            {
                fightListSearchResults = null;
                lvFights.VirtualListSize = fightList.Count;
            }
            lvFights.SelectedIndices.Clear();
        }

        private void lvFights_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            var f = GetListViewFight(e.ItemIndex);

            e.Item = new ListViewItem();
            e.Item.Text = f.Name;
            e.Item.SubItems.Add(f.Zone);
            e.Item.SubItems.Add(f.UpdatedOn.ToLocalTime().ToString());
            e.Item.SubItems.Add(FightUtils.FormatNum(f.HP));
            e.Item.SubItems.Add(f.Duration.ToString() + "s");
            e.Item.SubItems.Add(FightUtils.FormatNum(f.HP / f.Duration));
            e.Item.SubItems.Add(f.Party + ": " + f.Participants.Count);
            fightStatus.TryGetValue(f.ID, out string status);
            e.Item.SubItems.Add(status ?? "-");
        }

        private void lvFights_BeforeLabelEdit(object sender, LabelEditEventArgs e)
        {
        }

        private void lvFights_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(e.Label))
            {
                e.CancelEdit = true;
            }
            else
            {
                var f = GetListViewFight(e.Item);
                f.Name = e.Label;
                // flag as synthetic
                if (f.MobCount == 0)
                    f.MobCount = 1;
                // reset status to allow another upload
                fightStatus[f.ID] = null;
            }

            lvFights.LabelEdit = false;
        }

        private void lvFights_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                btnUpload.PerformClick();
            }
        }

        private void lvFights_VirtualItemsSelectionRangeChanged(object sender, ListViewVirtualItemsSelectionRangeChangedEventArgs e)
        {
            // this only fires for shift+arrow selects
            lvFights_ItemSelectionChanged(sender, null);
        }

        private void lvFights_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            // this only fires for mouse selects
            btnCombine.Text = lvFights.SelectedIndices.Count + " → 1";
            btnCombine.Enabled = lvFights.SelectedIndices.Count > 1 && lvFights.SelectedIndices.Count < 500;
            var selected = GetSelectedListViewFights();
            if (selected.Count == 1)
                ViewFight(selected[0]);
        }

        private void lvFights_Click(object sender, EventArgs e)
        {
            //var f = lvFights.SelectedItems[0].Tag as FightInfo;
            //lnkSelectDate.Text = f.StartedOn.ToLocalTime().ToShortDateString();
            //lnkSelectZone.Text = f.Zone;
        }

        private void lnkSelectDate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lvFights.SelectedItems.Count == 0)
                return;

            var copy = lvFights.SelectedItems[0].Tag as FightInfo;
            lvFights.SelectedItems.Clear();
            foreach (var item in lvFights.Items.OfType<ListViewItem>())
            {
                var f = item.Tag as FightInfo;
                //item.Selected = f.StartedOn.ToShortDateString() == lnkSelectDate.Text;
                item.Selected = f.StartedOn.ToLocalTime().Date == copy.StartedOn.ToLocalTime().Date && f.Party == copy.Party && f.MobCount == 0;
            }
        }

        private void lnkSelectZone_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lvFights.SelectedItems.Count == 0)
                return;

            var copy = lvFights.SelectedItems[0].Tag as FightInfo;
            lvFights.SelectedItems.Clear();
            foreach (var item in lvFights.Items.OfType<ListViewItem>())
            {
                var f = item.Tag as FightInfo;
                //item.Selected = f.StartedOn.ToShortDateString() == lnkSelectDate.Text;
                item.Selected = f.StartedOn.ToLocalTime().Date == copy.StartedOn.ToLocalTime().Date && f.Party == copy.Party && f.Zone == copy.Zone && f.MobCount == 0;
            }
        }

        private FightInfo GetListViewFight(int index)
        {
            if (fightListSearchResults != null)
                return fightListSearchResults[index];

            return fightList[index];
        }

        private List<FightInfo> GetSelectedListViewFights()
        {
            var list = new List<FightInfo>();

            foreach (var index in lvFights.SelectedIndices.OfType<int>())
            {
                list.Add(GetListViewFight(index));
            }

            return list;
        }

        /// <summary>
        /// Start monitoring a log file from a background task.
        /// </summary>
        private async void WatchFile(string path)
        {
            if (!File.Exists(path) || closePending)
                return;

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
            chkAutoUpload.Checked = chkAutoUpload.Enabled = false;

            // reset UI
            lvFights.VirtualListSize = 0;
            fightList.Clear();
            fightListSearchResults = null;
            toolStripStatusLabel1.Text = "-";
            toolStripStatusLabel2.Text = "-";

            config.Write("filename", path);
            LogInfo("Loading " + path);

            // session events are raised on the UI thread so no Invoke/BeginInvoke is needed
            next.FightFinished += AddFight;
            next.LootFound += AddLoot;
            next.Message += LogInfo;
            next.ProgressChanged += p =>
            {
                toolStripStatusLabel1.Text = p.Percent.ToString("P0") + " " + p.Notes;
                chkAutoUpload.Enabled = p.Percent > 0.99;
            };
            next.Start();
        }

        /*
        /// <summary>
        /// Process log file using task-based async pattern. 
        /// This code is easy to read and doesn't block the UI but runs about 2x slower than a blocking reader.
        /// </summary>
        public async Task ProcessLogFileAsync(string path)
        {
            var timer = Stopwatch.StartNew();
            var log = new LogReader(path);
            var count = 0;
            while (true)
            {
                var line = await log.ReadLineAsync();

                // have we reached the end of the file?
                if (line == null)
                {
                    await Task.Delay(100);
                    continue;
                }

                // update progress
                count += 1;
                if (count % 500 == 0)
                {
                    //await Task.Yield(); // switch to main thread for UI update
                    toolStripStatusLabel2.Text = $"{log.PercentRead:P1} in {timer.Elapsed.TotalSeconds:F1}s";
                    statusStrip1.Refresh();
                }

                // parse line and update trackers
                var e = parser.ParseLine(line);
                if (e != null)
                {
                    tracker.HandleEvent(e);
                }
            }
        }
        */

        private void AddFight(FightInfo f)
        {
            if (f.Zone == null)
                f.Zone = "Unknown";

            if (IsTrashMob(f))
                fightStatus[f.ID] = "Trash";

            // ignore mobs we may have hit but blurred, rooted, or otherwise ignored
            if (IsTrashMob(f) && f.Status == FightStatus.Timeout)
            {
                //LogInfo("Ignoring trash: " + f.Name);
                return;
            }

            /*
            // consolidate with recent "trash" mobs
            if (IsTrashMob(f))
            {
                // find the last synthetic "trash" fight that we can consolidate this with
                var trash = fightList.OfType<MergedFightInfo>()
                    .Where(x => x.Zone == f.Zone && x.Name.StartsWith("Trash"))
                    //.Where(x => x.StartedOn <= f.StartedOn) // prevents out of order merges, but creates extra "trash" fights sometimes
                    .Where(x => x.StartedOn >= f.StartedOn.AddMinutes(-5))
                    .FirstOrDefault();

                if (trash == null)
                {
                    trash = new MergedFightInfo();
                    fightList.Insert(0, trash);
                }
                else
                {
                    fightList.Remove(trash);
                    fightList.Insert(0, trash);
                }
                trash.Merge(f);
                trash.Trim();
                trash.Finish();
                trash.Name = $"Trash ({trash.MobCount} mobs)";

                // return without uploading
                return;
            }
            */

            fightList.Insert(0, f);

            if (fightListSearchResults == null)
            {
                lvFights.VirtualListSize = fightList.Count;
            }
            else if (IsFilterMatch(f) || f.MobCount > 1)
            {
                fightListSearchResults.Insert(0, f);
                lvFights.VirtualListSize = fightListSearchResults.Count;
            }
            toolStripStatusLabel2.Text = fightList.Count + " fights";

            if (f.MobCount > 1)
            {
                // if we just combined several fights then clear the selection
                lvFights.SelectedIndices.Clear();
                lvFights.SelectedIndices.Add(0);
                lvFights.EnsureVisible(0);
            }
            else if (lvFights.SelectedIndices.Count > 1)
            {
                // if inserting the fight at index 0, we need to shift all the SelectedIndices down by one
                var selected = lvFights.SelectedIndices.OfType<int>().ToList();
                lvFights.SelectedIndices.Clear();
                foreach (var i in selected)
                    lvFights.SelectedIndices.Add(i + 1);
            }

            if (chkAutoUpload.Checked && f.Status == FightStatus.Killed && !IsTrashMob(f))
            {
                _ = UploadFight(f);
            }

            if (chkAutoUpload.Checked && lootList.Count >= 10)
            {
                _ = UploadLoot();
            }
        }

        private void AddLoot(LootInfo l)
        {
            if (LootTracker.IsStandardServer(l.Server))
                lootList.Add(l);
            //LogInfo($"Looted {l.Item} from {l.Source} in {l.Zone}");
        }

        private void LogInfo(string text)
        {
            if (InvokeRequired)
            {
                // BeginInvoke so a background caller never blocks waiting on the UI thread
                BeginInvoke(() => textLog.AppendText(text + "\r\n"));
            }
            else
            {
                textLog.AppendText(text + "\r\n");
            }
        }

        private void ViewFight(FightInfo f)
        {
            //var s = new StringBuilder();
            //var writer = new StringWriter(s);
            //f.WriteNotes(writer);
            //LogInfo(s.ToString());

            lvPlayers.BeginUpdate();
            lvPlayers.Items.Clear();
            var top = f.Participants.Max(x => x.OutboundHitSum);
            // show participants that did damage
            foreach (var p in f.Participants.Where(x => x.OutboundHitSum > 0))
            {
                var item = lvPlayers.Items.Add(p.Name);
                item.SubItems.Add(p.Class);
                item.SubItems.Add(FightUtils.FormatNum(p.OutboundHitSum));
                item.SubItems.Add(((double)p.OutboundHitSum / top).ToString("P0"));
                item.SubItems.Add(p.Duration.ToString() + 's');
                item.SubItems.Add(FightUtils.FormatNum(p.OutboundHitSum / f.Duration));
                //var damage = String.Join(", ", p.AttackTypes.Take(4).Select(x => $"{(double)x.HitSum / p.OutboundHitSum:P0} {x.Type}"));
                var notes = String.Join(", ", p.AttackTypes.Take(4).Select(x => $"{FightUtils.FormatNum(x.HitSum / f.Duration)} {x.Type}"));
                var other = p.AttackTypes.Skip(4).Sum(x => x.HitSum);
                if (other > 0)
                    notes += $", {FightUtils.FormatNum(other / f.Duration)} other";
                if (p.Buffs.Any(x => x.Name == BuffTracker.DEATH))
                    notes = "DIED - " + notes;
                item.SubItems.Add(notes);
            }
            lvPlayers.EndUpdate();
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

            fightStatus[f.ID] = "Uploading...";
            lvFights.Invalidate();

            var result = await uploader.UploadFight(f);

            fightStatus[f.ID] = result ? "Uploaded" : "Failed";
            lvFights.Invalidate();

            return result;
        }

        private bool IsTrashMob(FightInfo f)
        {
            //var zoneAvg = fightList.Take(20).Where(x => x.Zone == f.Zone && x.Status == FightStatus.Killed).Select(x => x.HP).DefaultIfEmpty(0).Average();
            //LogInfo("Avg: " + zoneAvg);
            //if (zoneAvg > 0 && f.HP > zoneAvg * 0.5)
            //    return false;

            return FightInfo.IsTrash(f);
        }

        private bool IsFilterMatch(FightInfo f)
        {
            return f.Name.Contains(textSearch.Text, StringComparison.OrdinalIgnoreCase)
                || f.Zone.Contains(textSearch.Text, StringComparison.OrdinalIgnoreCase)
                || f.Participants.Any(x => x.Name.StartsWith(textSearch.Text, StringComparison.OrdinalIgnoreCase))
                ;
        }

        private static void SetDoubleBuffered(Control control, bool enable)
        {
            // https://stackoverflow.com/questions/87795/how-to-prevent-flickering-in-listview-when-updating-a-single-listviewitems-text/3886695
            var doubleBufferPropertyInfo = control.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            doubleBufferPropertyInfo.SetValue(control, enable, null);
        }
    }
}
