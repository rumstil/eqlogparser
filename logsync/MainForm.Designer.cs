﻿namespace LogSync
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.openLogDialog = new System.Windows.Forms.OpenFileDialog();
            this.fightsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cmdUpload = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdCombine = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdRename = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdCopySummary = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdCopyJson = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdSelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdSelectSameDate = new System.Windows.Forms.ToolStripMenuItem();
            this.cmdSelectSameZone = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsOpen = new System.Windows.Forms.ToolStripSplitButton();
            this.tsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsUpload = new System.Windows.Forms.ToolStripButton();
            this.tsCombine = new System.Windows.Forms.ToolStripButton();
            this.tsAutoUpload = new System.Windows.Forms.ToolStripButton();
            this.tsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsWebsite = new System.Windows.Forms.ToolStripButton();
            this.tsSearch = new System.Windows.Forms.ToolStripTextBox();
            this.tsHideTrash = new System.Windows.Forms.ToolStripButton();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.lvFights = new System.Windows.Forms.ListView();
            this.colMob = new System.Windows.Forms.ColumnHeader();
            this.colZone = new System.Windows.Forms.ColumnHeader();
            this.colWhen = new System.Windows.Forms.ColumnHeader();
            this.colHP = new System.Windows.Forms.ColumnHeader();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.colDPS = new System.Windows.Forms.ColumnHeader();
            this.colParty = new System.Windows.Forms.ColumnHeader();
            this.colResult = new System.Windows.Forms.ColumnHeader();
            this.colUpload = new System.Windows.Forms.ColumnHeader();
            this.tabsDetail = new System.Windows.Forms.TabControl();
            this.tabDamage = new System.Windows.Forms.TabPage();
            this.lvPlayers = new System.Windows.Forms.ListView();
            this.colPlayer = new System.Windows.Forms.ColumnHeader();
            this.colClass = new System.Windows.Forms.ColumnHeader();
            this.colDamage = new System.Windows.Forms.ColumnHeader();
            this.colShare = new System.Windows.Forms.ColumnHeader();
            this.colActive = new System.Windows.Forms.ColumnHeader();
            this.colPlayerDPS = new System.Windows.Forms.ColumnHeader();
            this.colAttacks = new System.Windows.Forms.ColumnHeader();
            this.splitDamage = new System.Windows.Forms.SplitContainer();
            this.damageChart = new LogSync.TimelineChart();
            this.splitTanking = new System.Windows.Forms.SplitContainer();
            this.tankingChart = new LogSync.TimelineChart();
            this.splitHealing = new System.Windows.Forms.SplitContainer();
            this.healingChart = new LogSync.TimelineChart();
            this.tabTanking = new System.Windows.Forms.TabPage();
            this.lvTanking = new System.Windows.Forms.ListView();
            this.colTankPlayer = new System.Windows.Forms.ColumnHeader();
            this.colTankClass = new System.Windows.Forms.ColumnHeader();
            this.colTaken = new System.Windows.Forms.ColumnHeader();
            this.colTakenShare = new System.Windows.Forms.ColumnHeader();
            this.colHitsTaken = new System.Windows.Forms.ColumnHeader();
            this.colAvoided = new System.Windows.Forms.ColumnHeader();
            this.colHealed = new System.Windows.Forms.ColumnHeader();
            this.colDeaths = new System.Windows.Forms.ColumnHeader();
            this.colDefenses = new System.Windows.Forms.ColumnHeader();
            this.tabHealing = new System.Windows.Forms.TabPage();
            this.lvHealing = new System.Windows.Forms.ListView();
            this.colHealPlayer = new System.Windows.Forms.ColumnHeader();
            this.colHealClass = new System.Windows.Forms.ColumnHeader();
            this.colHealing = new System.Windows.Forms.ColumnHeader();
            this.colHealShare = new System.Windows.Forms.ColumnHeader();
            this.colHPS = new System.Windows.Forms.ColumnHeader();
            this.colOverheal = new System.Windows.Forms.ColumnHeader();
            this.colHealTargets = new System.Windows.Forms.ColumnHeader();
            this.colHealSpells = new System.Windows.Forms.ColumnHeader();
            this.tabActivity = new System.Windows.Forms.TabPage();
            this.textLog = new System.Windows.Forms.TextBox();
            this.summaryPanel = new System.Windows.Forms.Panel();
            this.lblFightInfo = new System.Windows.Forms.Label();
            this.lblFightName = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.lblFightCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.fightsMenu.SuspendLayout();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.tabsDetail.SuspendLayout();
            this.tabDamage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDamage)).BeginInit();
            this.splitDamage.Panel1.SuspendLayout();
            this.splitDamage.Panel2.SuspendLayout();
            this.splitDamage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitTanking)).BeginInit();
            this.splitTanking.Panel1.SuspendLayout();
            this.splitTanking.Panel2.SuspendLayout();
            this.splitTanking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitHealing)).BeginInit();
            this.splitHealing.Panel1.SuspendLayout();
            this.splitHealing.Panel2.SuspendLayout();
            this.splitHealing.SuspendLayout();
            this.tabTanking.SuspendLayout();
            this.tabHealing.SuspendLayout();
            this.tabActivity.SuspendLayout();
            this.summaryPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // openLogDialog
            //
            this.openLogDialog.DefaultExt = "txt";
            this.openLogDialog.Filter = "EQ Log File|eqlog*.txt;eqlog*.txt.gz";
            this.openLogDialog.Title = "Select a log file";
            //
            // fightsMenu
            //
            this.fightsMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.fightsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmdCombine,
            this.cmdUpload,
            this.cmdRename,
            this.cmdSep1,
            this.cmdCopySummary,
            this.cmdCopyJson,
            this.cmdSep2,
            this.cmdSelectAll,
            this.cmdSelectSameDate,
            this.cmdSelectSameZone});
            this.fightsMenu.Name = "fightsMenu";
            this.fightsMenu.Size = new System.Drawing.Size(320, 232);
            this.fightsMenu.Opening += new System.ComponentModel.CancelEventHandler(this.fightsMenu_Opening);
            //
            // cmdUpload
            //
            this.cmdUpload.Name = "cmdUpload";
            this.cmdUpload.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.cmdUpload.Size = new System.Drawing.Size(319, 24);
            this.cmdUpload.Text = "&Upload to raidloot.com";
            this.cmdUpload.Click += new System.EventHandler(this.Upload_Click);
            //
            // cmdCombine
            //
            this.cmdCombine.Name = "cmdCombine";
            this.cmdCombine.Size = new System.Drawing.Size(319, 24);
            this.cmdCombine.Text = "&Combine into One Fight…";
            this.cmdCombine.Click += new System.EventHandler(this.Combine_Click);
            //
            // cmdRename
            //
            this.cmdRename.Name = "cmdRename";
            this.cmdRename.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.cmdRename.Size = new System.Drawing.Size(319, 24);
            this.cmdRename.Text = "&Rename…";
            this.cmdRename.Click += new System.EventHandler(this.Rename_Click);
            //
            // cmdSep1
            //
            this.cmdSep1.Name = "cmdSep1";
            this.cmdSep1.Size = new System.Drawing.Size(316, 6);
            //
            // cmdCopySummary
            //
            this.cmdCopySummary.Name = "cmdCopySummary";
            this.cmdCopySummary.ShortcutKeyDisplayString = "Ctrl+C";
            this.cmdCopySummary.Size = new System.Drawing.Size(319, 24);
            this.cmdCopySummary.Text = "&Copy Summary";
            this.cmdCopySummary.Click += new System.EventHandler(this.CopySummary_Click);
            //
            // cmdCopyJson
            //
            this.cmdCopyJson.Name = "cmdCopyJson";
            this.cmdCopyJson.ShortcutKeyDisplayString = "Ctrl+Shift+C";
            this.cmdCopyJson.Size = new System.Drawing.Size(319, 24);
            this.cmdCopyJson.Text = "Copy as &JSON";
            this.cmdCopyJson.Click += new System.EventHandler(this.CopyJson_Click);
            //
            // cmdSep2
            //
            this.cmdSep2.Name = "cmdSep2";
            this.cmdSep2.Size = new System.Drawing.Size(316, 6);
            //
            // cmdSelectAll
            //
            this.cmdSelectAll.Name = "cmdSelectAll";
            this.cmdSelectAll.ShortcutKeyDisplayString = "Ctrl+A";
            this.cmdSelectAll.Size = new System.Drawing.Size(319, 24);
            this.cmdSelectAll.Text = "Select &All";
            this.cmdSelectAll.Click += new System.EventHandler(this.SelectAll_Click);
            //
            // cmdSelectSameDate
            //
            this.cmdSelectSameDate.Name = "cmdSelectSameDate";
            this.cmdSelectSameDate.Size = new System.Drawing.Size(319, 24);
            this.cmdSelectSameDate.Text = "Select All from Same &Day";
            this.cmdSelectSameDate.Click += new System.EventHandler(this.SelectSameDate_Click);
            //
            // cmdSelectSameZone
            //
            this.cmdSelectSameZone.Name = "cmdSelectSameZone";
            this.cmdSelectSameZone.Size = new System.Drawing.Size(319, 24);
            this.cmdSelectSameZone.Text = "Select All from Same Day and &Zone";
            this.cmdSelectSameZone.Click += new System.EventHandler(this.SelectSameZone_Click);
            //
            // toolStrip
            //
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsOpen,
            this.tsSep1,
            this.tsCombine,
            this.tsUpload,
            this.tsAutoUpload,
            this.tsSep2,
            this.tsWebsite,
            this.tsSearch,
            this.tsHideTrash});
            this.toolStrip.Location = new System.Drawing.Point(0, 28);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.toolStrip.Size = new System.Drawing.Size(1100, 34);
            this.toolStrip.TabIndex = 1;
            //
            // tsOpen
            //
            this.tsOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsOpen.Name = "tsOpen";
            this.tsOpen.Size = new System.Drawing.Size(55, 27);
            this.tsOpen.Text = "Open…";
            this.tsOpen.ToolTipText = "Open an EverQuest log file (Ctrl+O). Click the arrow for recent logs.";
            this.tsOpen.ButtonClick += new System.EventHandler(this.Open_Click);
            //
            // tsSep1
            //
            this.tsSep1.Name = "tsSep1";
            this.tsSep1.Size = new System.Drawing.Size(6, 30);
            //
            // tsUpload
            //
            this.tsUpload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsUpload.Name = "tsUpload";
            this.tsUpload.Size = new System.Drawing.Size(60, 27);
            this.tsUpload.Text = "Upload";
            this.tsUpload.ToolTipText = "Upload the selected fights and any collected loot to raidloot.com (Ctrl+U)";
            this.tsUpload.Click += new System.EventHandler(this.Upload_Click);
            //
            // tsCombine
            //
            this.tsCombine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsCombine.Enabled = false;
            this.tsCombine.Name = "tsCombine";
            this.tsCombine.Size = new System.Drawing.Size(72, 27);
            this.tsCombine.Text = "Combine";
            this.tsCombine.ToolTipText = "Combine the selected fights into a single fight (e.g. a multi-mob encounter)";
            this.tsCombine.Click += new System.EventHandler(this.Combine_Click);
            //
            // tsAutoUpload
            //
            this.tsAutoUpload.CheckOnClick = true;
            this.tsAutoUpload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsAutoUpload.Enabled = false;
            this.tsAutoUpload.Name = "tsAutoUpload";
            this.tsAutoUpload.Size = new System.Drawing.Size(95, 27);
            this.tsAutoUpload.Text = "Auto-upload";
            this.tsAutoUpload.CheckedChanged += new System.EventHandler(this.tsAutoUpload_CheckedChanged);
            //
            // tsSep2
            //
            this.tsSep2.Name = "tsSep2";
            this.tsSep2.Size = new System.Drawing.Size(6, 30);
            //
            // tsWebsite
            //
            this.tsWebsite.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsWebsite.Name = "tsWebsite";
            this.tsWebsite.Size = new System.Drawing.Size(105, 27);
            this.tsWebsite.Text = "View Website";
            this.tsWebsite.ToolTipText = "View your uploaded fights on raidloot.com";
            this.tsWebsite.Click += new System.EventHandler(this.Website_Click);
            //
            // tsSearch
            //
            this.tsSearch.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsSearch.Name = "tsSearch";
            this.tsSearch.Size = new System.Drawing.Size(220, 30);
            this.tsSearch.ToolTipText = "Filter by mob, zone or player name (Ctrl+F, Esc to clear)";
            this.tsSearch.TextChanged += new System.EventHandler(this.tsSearch_TextChanged);
            //
            // tsHideTrash
            //
            this.tsHideTrash.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsHideTrash.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsHideTrash.Name = "tsHideTrash";
            this.tsHideTrash.Size = new System.Drawing.Size(83, 27);
            this.tsHideTrash.Text = "Hide Trash";
            this.tsHideTrash.ToolTipText = "Hide short or low-HP fights";
            this.tsHideTrash.Click += new System.EventHandler(this.HideTrash_Click);
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 62);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.lvFights);
            this.splitContainer.Panel1MinSize = 120;
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.tabsDetail);
            this.splitContainer.Panel2.Controls.Add(this.summaryPanel);
            this.splitContainer.Panel2MinSize = 160;
            this.splitContainer.Size = new System.Drawing.Size(1100, 762);
            this.splitContainer.SplitterDistance = 260;
            this.splitContainer.SplitterWidth = 6;
            this.splitContainer.TabIndex = 2;
            //
            // lvFights
            //
            this.lvFights.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMob,
            this.colZone,
            this.colWhen,
            this.colHP,
            this.colTime,
            this.colDPS,
            this.colParty,
            this.colResult,
            this.colUpload});
            this.lvFights.ContextMenuStrip = this.fightsMenu;
            this.lvFights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvFights.FullRowSelect = true;
            this.lvFights.HideSelection = false;
            this.lvFights.Location = new System.Drawing.Point(0, 0);
            this.lvFights.Name = "lvFights";
            this.lvFights.Size = new System.Drawing.Size(1100, 380);
            this.lvFights.TabIndex = 0;
            this.lvFights.UseCompatibleStateImageBehavior = false;
            this.lvFights.View = System.Windows.Forms.View.Details;
            this.lvFights.VirtualMode = true;
            this.lvFights.AfterLabelEdit += new System.Windows.Forms.LabelEditEventHandler(this.lvFights_AfterLabelEdit);
            this.lvFights.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvFights_ColumnClick);
            this.lvFights.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.lvFights_ItemSelectionChanged);
            this.lvFights.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.lvFights_RetrieveVirtualItem);
            this.lvFights.VirtualItemsSelectionRangeChanged += new System.Windows.Forms.ListViewVirtualItemsSelectionRangeChangedEventHandler(this.lvFights_VirtualItemsSelectionRangeChanged);
            this.lvFights.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvFights_KeyDown);
            this.lvFights.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvFights_MouseClick);
            this.lvFights.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lvFights_MouseMove);
            //
            // colMob
            //
            this.colMob.Text = "Mob";
            this.colMob.Width = 250;
            //
            // colZone
            //
            this.colZone.Text = "Zone";
            this.colZone.Width = 170;
            //
            // colWhen
            //
            this.colWhen.Text = "When";
            this.colWhen.Width = 170;
            //
            // colHP
            //
            this.colHP.Text = "HP";
            this.colHP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colHP.Width = 80;
            //
            // colTime
            //
            this.colTime.Text = "Time";
            this.colTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colTime.Width = 70;
            //
            // colDPS
            //
            this.colDPS.Text = "DPS";
            this.colDPS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colDPS.Width = 80;
            //
            // colParty
            //
            this.colParty.Text = "Party";
            this.colParty.Width = 90;
            //
            // colResult
            //
            this.colResult.Text = "Result";
            this.colResult.Width = 90;
            //
            // colUpload
            //
            this.colUpload.Text = "Upload";
            this.colUpload.Width = 100;
            //
            // tabsDetail
            //
            this.tabsDetail.Controls.Add(this.tabDamage);
            this.tabsDetail.Controls.Add(this.tabTanking);
            this.tabsDetail.Controls.Add(this.tabHealing);
            this.tabsDetail.Controls.Add(this.tabActivity);
            this.tabsDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabsDetail.Location = new System.Drawing.Point(0, 56);
            this.tabsDetail.Name = "tabsDetail";
            this.tabsDetail.SelectedIndex = 0;
            this.tabsDetail.Size = new System.Drawing.Size(1100, 440);
            this.tabsDetail.TabIndex = 1;
            this.tabsDetail.SelectedIndexChanged += new System.EventHandler(this.tabsDetail_SelectedIndexChanged);
            //
            // tabDamage
            //
            this.tabDamage.Controls.Add(this.splitDamage);
            this.tabDamage.Location = new System.Drawing.Point(4, 29);
            this.tabDamage.Name = "tabDamage";
            this.tabDamage.Size = new System.Drawing.Size(1092, 407);
            this.tabDamage.TabIndex = 0;
            this.tabDamage.Text = "Damage";
            this.tabDamage.UseVisualStyleBackColor = true;
            //
            // lvPlayers
            //
            this.lvPlayers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvPlayers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPlayer,
            this.colClass,
            this.colDamage,
            this.colShare,
            this.colActive,
            this.colPlayerDPS,
            this.colAttacks});
            this.lvPlayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPlayers.FullRowSelect = true;
            this.lvPlayers.HideSelection = false;
            this.lvPlayers.Location = new System.Drawing.Point(0, 0);
            this.lvPlayers.Name = "lvPlayers";
            this.lvPlayers.OwnerDraw = true;
            this.lvPlayers.Size = new System.Drawing.Size(1092, 220);
            this.lvPlayers.TabIndex = 0;
            this.lvPlayers.UseCompatibleStateImageBehavior = false;
            this.lvPlayers.View = System.Windows.Forms.View.Details;
            this.lvPlayers.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.DetailList_DrawColumnHeader);
            this.lvPlayers.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.DetailList_DrawItem);
            this.lvPlayers.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.DetailList_DrawSubItem);
            //
            // colPlayer
            //
            this.colPlayer.Text = "Player";
            this.colPlayer.Width = 140;
            //
            // colClass
            //
            this.colClass.Text = "Class";
            this.colClass.Width = 70;
            //
            // colDamage
            //
            this.colDamage.Text = "Damage";
            this.colDamage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colDamage.Width = 90;
            //
            // colShare
            //
            this.colShare.Text = "vs. Top";
            this.colShare.Width = 150;
            //
            // colActive
            //
            this.colActive.Text = "Active";
            this.colActive.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colActive.Width = 70;
            //
            // colPlayerDPS
            //
            this.colPlayerDPS.Text = "DPS";
            this.colPlayerDPS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colPlayerDPS.Width = 80;
            //
            // colAttacks
            //
            this.colAttacks.Text = "Top Damage Sources (DPS)";
            this.colAttacks.Width = 400;
            //
            // splitDamage
            //
            this.splitDamage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDamage.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitDamage.Location = new System.Drawing.Point(0, 0);
            this.splitDamage.Name = "splitDamage";
            this.splitDamage.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitDamage.Panel1
            //
            this.splitDamage.Panel1.Controls.Add(this.lvPlayers);
            this.splitDamage.Panel1MinSize = 80;
            //
            // splitDamage.Panel2
            //
            this.splitDamage.Panel2.Controls.Add(this.damageChart);
            this.splitDamage.Panel2MinSize = 100;
            this.splitDamage.Size = new System.Drawing.Size(1092, 407);
            this.splitDamage.SplitterDistance = 220;
            this.splitDamage.SplitterWidth = 6;
            this.splitDamage.TabIndex = 0;
            this.splitDamage.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.DetailSplit_SplitterMoved);
            //
            // damageChart
            //
            this.damageChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.damageChart.Location = new System.Drawing.Point(0, 0);
            this.damageChart.Name = "damageChart";
            this.damageChart.Size = new System.Drawing.Size(1092, 181);
            this.damageChart.TabIndex = 0;
            //
            // tabTanking
            //
            this.tabTanking.Controls.Add(this.splitTanking);
            this.tabTanking.Location = new System.Drawing.Point(4, 29);
            this.tabTanking.Name = "tabTanking";
            this.tabTanking.Size = new System.Drawing.Size(1092, 407);
            this.tabTanking.Text = "Tanking";
            this.tabTanking.UseVisualStyleBackColor = true;
            //
            // splitTanking
            //
            this.splitTanking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitTanking.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitTanking.Location = new System.Drawing.Point(0, 0);
            this.splitTanking.Name = "splitTanking";
            this.splitTanking.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitTanking.Panel1
            //
            this.splitTanking.Panel1.Controls.Add(this.lvTanking);
            this.splitTanking.Panel1MinSize = 80;
            //
            // splitTanking.Panel2
            //
            this.splitTanking.Panel2.Controls.Add(this.tankingChart);
            this.splitTanking.Panel2MinSize = 100;
            this.splitTanking.Size = new System.Drawing.Size(1092, 407);
            this.splitTanking.SplitterDistance = 220;
            this.splitTanking.SplitterWidth = 6;
            this.splitTanking.TabIndex = 0;
            this.splitTanking.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.DetailSplit_SplitterMoved);
            //
            // tankingChart
            //
            this.tankingChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tankingChart.Location = new System.Drawing.Point(0, 0);
            this.tankingChart.Metric = LogSync.TimelineMetric.DamageTaken;
            this.tankingChart.Name = "tankingChart";
            this.tankingChart.Size = new System.Drawing.Size(1092, 181);
            this.tankingChart.TabIndex = 0;
            //
            // lvTanking
            //
            this.lvTanking.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvTanking.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTankPlayer,
            this.colTankClass,
            this.colTaken,
            this.colTakenShare,
            this.colHitsTaken,
            this.colAvoided,
            this.colHealed,
            this.colDeaths,
            this.colDefenses});
            this.lvTanking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvTanking.FullRowSelect = true;
            this.lvTanking.HideSelection = false;
            this.lvTanking.Location = new System.Drawing.Point(0, 0);
            this.lvTanking.Name = "lvTanking";
            this.lvTanking.OwnerDraw = true;
            this.lvTanking.Size = new System.Drawing.Size(1092, 220);
            this.lvTanking.TabIndex = 0;
            this.lvTanking.UseCompatibleStateImageBehavior = false;
            this.lvTanking.View = System.Windows.Forms.View.Details;
            this.lvTanking.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.DetailList_DrawColumnHeader);
            this.lvTanking.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.DetailList_DrawItem);
            this.lvTanking.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.DetailList_DrawSubItem);
            //
            // colTankPlayer
            //
            this.colTankPlayer.Text = "Player";
            this.colTankPlayer.Width = 160;
            //
            // colTankClass
            //
            this.colTankClass.Text = "Class";
            this.colTankClass.Width = 130;
            //
            // colTaken
            //
            this.colTaken.Text = "Taken";
            this.colTaken.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colTaken.Width = 90;
            //
            // colTakenShare
            //
            this.colTakenShare.Text = "vs. Top";
            this.colTakenShare.Width = 150;
            //
            // colHitsTaken
            //
            this.colHitsTaken.Text = "Hits";
            this.colHitsTaken.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colHitsTaken.Width = 60;
            //
            // colAvoided
            //
            this.colAvoided.Text = "Avoided";
            this.colAvoided.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colAvoided.Width = 70;
            //
            // colHealed
            //
            this.colHealed.Text = "Healed";
            this.colHealed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colHealed.Width = 90;
            //
            // colDeaths
            //
            this.colDeaths.Text = "Deaths";
            this.colDeaths.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colDeaths.Width = 60;
            //
            // colDefenses
            //
            this.colDefenses.Text = "Defenses";
            this.colDefenses.Width = 300;
            //
            // tabHealing
            //
            this.tabHealing.Controls.Add(this.splitHealing);
            this.tabHealing.Location = new System.Drawing.Point(4, 29);
            this.tabHealing.Name = "tabHealing";
            this.tabHealing.Size = new System.Drawing.Size(1092, 407);
            this.tabHealing.Text = "Healing";
            this.tabHealing.UseVisualStyleBackColor = true;
            //
            // splitHealing
            //
            this.splitHealing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitHealing.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitHealing.Location = new System.Drawing.Point(0, 0);
            this.splitHealing.Name = "splitHealing";
            this.splitHealing.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitHealing.Panel1
            //
            this.splitHealing.Panel1.Controls.Add(this.lvHealing);
            this.splitHealing.Panel1MinSize = 80;
            //
            // splitHealing.Panel2
            //
            this.splitHealing.Panel2.Controls.Add(this.healingChart);
            this.splitHealing.Panel2MinSize = 100;
            this.splitHealing.Size = new System.Drawing.Size(1092, 407);
            this.splitHealing.SplitterDistance = 220;
            this.splitHealing.SplitterWidth = 6;
            this.splitHealing.TabIndex = 0;
            this.splitHealing.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.DetailSplit_SplitterMoved);
            //
            // healingChart
            //
            this.healingChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.healingChart.Location = new System.Drawing.Point(0, 0);
            this.healingChart.Metric = LogSync.TimelineMetric.Healing;
            this.healingChart.Name = "healingChart";
            this.healingChart.Size = new System.Drawing.Size(1092, 181);
            this.healingChart.TabIndex = 0;
            //
            // lvHealing
            //
            this.lvHealing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvHealing.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colHealPlayer,
            this.colHealClass,
            this.colHealing,
            this.colHealShare,
            this.colHPS,
            this.colOverheal,
            this.colHealTargets,
            this.colHealSpells});
            this.lvHealing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvHealing.FullRowSelect = true;
            this.lvHealing.HideSelection = false;
            this.lvHealing.Location = new System.Drawing.Point(0, 0);
            this.lvHealing.Name = "lvHealing";
            this.lvHealing.OwnerDraw = true;
            this.lvHealing.Size = new System.Drawing.Size(1092, 220);
            this.lvHealing.TabIndex = 0;
            this.lvHealing.UseCompatibleStateImageBehavior = false;
            this.lvHealing.View = System.Windows.Forms.View.Details;
            this.lvHealing.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.DetailList_DrawColumnHeader);
            this.lvHealing.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.DetailList_DrawItem);
            this.lvHealing.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.DetailList_DrawSubItem);
            //
            // colHealPlayer
            //
            this.colHealPlayer.Text = "Healer";
            this.colHealPlayer.Width = 160;
            //
            // colHealClass
            //
            this.colHealClass.Text = "Class";
            this.colHealClass.Width = 130;
            //
            // colHealing
            //
            this.colHealing.Text = "Healing";
            this.colHealing.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colHealing.Width = 90;
            //
            // colHealShare
            //
            this.colHealShare.Text = "vs. Top";
            this.colHealShare.Width = 150;
            //
            // colHPS
            //
            this.colHPS.Text = "HPS";
            this.colHPS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colHPS.Width = 80;
            //
            // colOverheal
            //
            this.colOverheal.Text = "Overheal";
            this.colOverheal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colOverheal.Width = 75;
            //
            // colHealTargets
            //
            this.colHealTargets.Text = "Top Targets";
            this.colHealTargets.Width = 280;
            //
            // colHealSpells
            //
            this.colHealSpells.Text = "Top Spells";
            this.colHealSpells.Width = 280;
            //
            // tabActivity
            //
            this.tabActivity.Controls.Add(this.textLog);
            this.tabActivity.Location = new System.Drawing.Point(4, 29);
            this.tabActivity.Name = "tabActivity";
            this.tabActivity.Size = new System.Drawing.Size(1092, 407);
            this.tabActivity.TabIndex = 2;
            this.tabActivity.Text = "Activity Log";
            this.tabActivity.UseVisualStyleBackColor = true;
            //
            // textLog
            //
            this.textLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLog.Location = new System.Drawing.Point(0, 0);
            this.textLog.Multiline = true;
            this.textLog.Name = "textLog";
            this.textLog.ReadOnly = true;
            this.textLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textLog.Size = new System.Drawing.Size(1092, 407);
            this.textLog.TabIndex = 0;
            //
            // summaryPanel
            //
            this.summaryPanel.Controls.Add(this.lblFightInfo);
            this.summaryPanel.Controls.Add(this.lblFightName);
            this.summaryPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.summaryPanel.Location = new System.Drawing.Point(0, 0);
            this.summaryPanel.Name = "summaryPanel";
            this.summaryPanel.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.summaryPanel.Size = new System.Drawing.Size(1100, 56);
            this.summaryPanel.TabIndex = 0;
            //
            // lblFightInfo
            //
            this.lblFightInfo.AutoEllipsis = true;
            this.lblFightInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFightInfo.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblFightInfo.Location = new System.Drawing.Point(6, 30);
            this.lblFightInfo.Name = "lblFightInfo";
            this.lblFightInfo.Size = new System.Drawing.Size(1088, 22);
            this.lblFightInfo.TabIndex = 1;
            //
            // lblFightName
            //
            this.lblFightName.AutoEllipsis = true;
            this.lblFightName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFightName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFightName.Location = new System.Drawing.Point(6, 4);
            this.lblFightName.Name = "lblFightName";
            this.lblFightName.Size = new System.Drawing.Size(1088, 26);
            this.lblFightName.TabIndex = 0;
            this.lblFightName.Text = "No fight selected";
            //
            // statusStrip
            //
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblFightCount,
            this.lblMessage,
            this.lblStatus,
            this.progressBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 824);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.ShowItemToolTips = true;
            this.statusStrip.Size = new System.Drawing.Size(1100, 26);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Layout += new System.Windows.Forms.LayoutEventHandler(this.statusStrip_Layout);
            //
            // lblStatus
            //
            this.lblStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(98, 20);
            this.lblStatus.Text = "No log open";
            this.lblStatus.Visible = false;
            //
            // progressBar
            //
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(120, 18);
            this.progressBar.Visible = false;
            //
            // lblFightCount
            //
            this.lblFightCount.Name = "lblFightCount";
            this.lblFightCount.Size = new System.Drawing.Size(4, 20);
            //
            // lblMessage
            //
            this.lblMessage.AutoSize = false;
            this.lblMessage.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblMessage.IsLink = true;
            this.lblMessage.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblMessage.LinkColor = System.Drawing.SystemColors.ControlText;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(100, 20);
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMessage.ToolTipText = "Click to view the activity log";
            this.lblMessage.Click += new System.EventHandler(this.lblMessage_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 850);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.Text = "raidloot.com log parser";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.fightsMenu.ResumeLayout(false);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.tabsDetail.ResumeLayout(false);
            this.tabDamage.ResumeLayout(false);
            this.splitDamage.Panel1.ResumeLayout(false);
            this.splitDamage.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDamage)).EndInit();
            this.splitDamage.ResumeLayout(false);
            this.splitTanking.Panel1.ResumeLayout(false);
            this.splitTanking.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitTanking)).EndInit();
            this.splitTanking.ResumeLayout(false);
            this.splitHealing.Panel1.ResumeLayout(false);
            this.splitHealing.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitHealing)).EndInit();
            this.splitHealing.ResumeLayout(false);
            this.tabTanking.ResumeLayout(false);
            this.tabHealing.ResumeLayout(false);
            this.tabActivity.ResumeLayout(false);
            this.tabActivity.PerformLayout();
            this.summaryPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openLogDialog;
        private System.Windows.Forms.ContextMenuStrip fightsMenu;
        private System.Windows.Forms.ToolStripMenuItem cmdUpload;
        private System.Windows.Forms.ToolStripMenuItem cmdCombine;
        private System.Windows.Forms.ToolStripMenuItem cmdRename;
        private System.Windows.Forms.ToolStripSeparator cmdSep1;
        private System.Windows.Forms.ToolStripMenuItem cmdCopySummary;
        private System.Windows.Forms.ToolStripMenuItem cmdCopyJson;
        private System.Windows.Forms.ToolStripSeparator cmdSep2;
        private System.Windows.Forms.ToolStripMenuItem cmdSelectAll;
        private System.Windows.Forms.ToolStripMenuItem cmdSelectSameDate;
        private System.Windows.Forms.ToolStripMenuItem cmdSelectSameZone;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripSplitButton tsOpen;
        private System.Windows.Forms.ToolStripSeparator tsSep1;
        private System.Windows.Forms.ToolStripButton tsUpload;
        private System.Windows.Forms.ToolStripButton tsCombine;
        private System.Windows.Forms.ToolStripButton tsAutoUpload;
        private System.Windows.Forms.ToolStripSeparator tsSep2;
        private System.Windows.Forms.ToolStripButton tsWebsite;
        private System.Windows.Forms.ToolStripTextBox tsSearch;
        private System.Windows.Forms.ToolStripButton tsHideTrash;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListView lvFights;
        private System.Windows.Forms.ColumnHeader colMob;
        private System.Windows.Forms.ColumnHeader colZone;
        private System.Windows.Forms.ColumnHeader colWhen;
        private System.Windows.Forms.ColumnHeader colHP;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colDPS;
        private System.Windows.Forms.ColumnHeader colParty;
        private System.Windows.Forms.ColumnHeader colResult;
        private System.Windows.Forms.ColumnHeader colUpload;
        private System.Windows.Forms.TabControl tabsDetail;
        private System.Windows.Forms.TabPage tabDamage;
        private System.Windows.Forms.ListView lvPlayers;
        private System.Windows.Forms.ColumnHeader colPlayer;
        private System.Windows.Forms.ColumnHeader colClass;
        private System.Windows.Forms.ColumnHeader colDamage;
        private System.Windows.Forms.ColumnHeader colShare;
        private System.Windows.Forms.ColumnHeader colActive;
        private System.Windows.Forms.ColumnHeader colPlayerDPS;
        private System.Windows.Forms.ColumnHeader colAttacks;
        private System.Windows.Forms.SplitContainer splitDamage;
        private LogSync.TimelineChart damageChart;
        private System.Windows.Forms.TabPage tabTanking;
        private System.Windows.Forms.SplitContainer splitTanking;
        private LogSync.TimelineChart tankingChart;
        private System.Windows.Forms.ListView lvTanking;
        private System.Windows.Forms.ColumnHeader colTankPlayer;
        private System.Windows.Forms.ColumnHeader colTankClass;
        private System.Windows.Forms.ColumnHeader colTaken;
        private System.Windows.Forms.ColumnHeader colTakenShare;
        private System.Windows.Forms.ColumnHeader colHitsTaken;
        private System.Windows.Forms.ColumnHeader colAvoided;
        private System.Windows.Forms.ColumnHeader colHealed;
        private System.Windows.Forms.ColumnHeader colDeaths;
        private System.Windows.Forms.ColumnHeader colDefenses;
        private System.Windows.Forms.TabPage tabHealing;
        private System.Windows.Forms.SplitContainer splitHealing;
        private LogSync.TimelineChart healingChart;
        private System.Windows.Forms.ListView lvHealing;
        private System.Windows.Forms.ColumnHeader colHealPlayer;
        private System.Windows.Forms.ColumnHeader colHealClass;
        private System.Windows.Forms.ColumnHeader colHealing;
        private System.Windows.Forms.ColumnHeader colHealShare;
        private System.Windows.Forms.ColumnHeader colHPS;
        private System.Windows.Forms.ColumnHeader colOverheal;
        private System.Windows.Forms.ColumnHeader colHealTargets;
        private System.Windows.Forms.ColumnHeader colHealSpells;
        private System.Windows.Forms.TabPage tabActivity;
        private System.Windows.Forms.TextBox textLog;
        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Label lblFightInfo;
        private System.Windows.Forms.Label lblFightName;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
        private System.Windows.Forms.ToolStripStatusLabel lblFightCount;
        private System.Windows.Forms.ToolStripStatusLabel lblMessage;
    }
}
