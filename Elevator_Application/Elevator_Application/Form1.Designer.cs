namespace Elevator_Application
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelShaft = new System.Windows.Forms.Panel();
            this.panelCabin = new System.Windows.Forms.Panel();
            this.labelFloor2 = new System.Windows.Forms.Label();
            this.labelFloor1 = new System.Windows.Forms.Label();
            this.panelDoorF2Left = new System.Windows.Forms.Panel();
            this.panelDoorF2Right = new System.Windows.Forms.Panel();
            this.panelDoorF1Left = new System.Windows.Forms.Panel();
            this.panelDoorF1Right = new System.Windows.Forms.Panel();
            this.panelF2Interior = new System.Windows.Forms.Panel();
            this.panelF1Interior = new System.Windows.Forms.Panel();
            this.innerF2Left = new System.Windows.Forms.Panel();
            this.innerF2Right = new System.Windows.Forms.Panel();
            this.innerF1Left = new System.Windows.Forms.Panel();
            this.innerF1Right = new System.Windows.Forms.Panel();
            this.groupStatus = new System.Windows.Forms.GroupBox();
            this.labelStateValue = new System.Windows.Forms.Label();
            this.labelStateTitle = new System.Windows.Forms.Label();
            this.labelCurrentFloorValue = new System.Windows.Forms.Label();
            this.labelCurrentFloorTitle = new System.Windows.Forms.Label();
            this.labelDoorsValue = new System.Windows.Forms.Label();
            this.labelDoorsTitle = new System.Windows.Forms.Label();
            this.listLog = new System.Windows.Forms.ListBox();
            this.groupActions = new System.Windows.Forms.GroupBox();
            this.btnAlarm = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.labelTopIndicator = new System.Windows.Forms.Label();
            this.handleF2Left = new System.Windows.Forms.Panel();
            this.handleF2Right = new System.Windows.Forms.Panel();
            this.handleF1Left = new System.Windows.Forms.Panel();
            this.handleF1Right = new System.Windows.Forms.Panel();
            this.groupStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelShaft
            // 
            this.panelShaft.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.panelShaft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.panelShaft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelShaft.Location = new System.Drawing.Point(40, 40);
            this.panelShaft.Name = "panelShaft";
            this.panelShaft.Size = new System.Drawing.Size(300, 600);
            this.panelShaft.TabIndex = 0;
            // 
            // panelCabin
            // 
            this.panelCabin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(64)))), ((int)(((byte)(78)))));
            this.panelCabin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCabin.Location = new System.Drawing.Point(65, 360);
            this.panelCabin.Name = "panelCabin";
            this.panelCabin.Size = new System.Drawing.Size(250, 180);
            this.panelCabin.TabIndex = 1;
            // 
            // Doors - Floor 2
            // 
            this.panelDoorF2Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(88)))), ((int)(((byte)(100)))));
            this.panelDoorF2Left.Location = new System.Drawing.Point(65, 85);
            this.panelDoorF2Left.Name = "panelDoorF2Left";
            this.panelDoorF2Left.Size = new System.Drawing.Size(120, 180);
            this.panelDoorF2Left.TabIndex = 2;
            // child inner panel fills exactly the door size
            this.innerF2Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(114)))));
            this.innerF2Left.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDoorF2Left.Controls.Add(this.innerF2Left);
            this.panelDoorF2Right.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(88)))), ((int)(((byte)(100)))));
            this.panelDoorF2Right.Location = new System.Drawing.Point(195, 85);
            this.panelDoorF2Right.Name = "panelDoorF2Right";
            this.panelDoorF2Right.Size = new System.Drawing.Size(120, 180);
            this.panelDoorF2Right.TabIndex = 3;
            this.innerF2Right.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(114)))));
            this.innerF2Right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDoorF2Right.Controls.Add(this.innerF2Right);
            // 
            // Doors - Floor 1
            // 
            this.panelDoorF1Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.panelDoorF1Left.Location = new System.Drawing.Point(65, 420);
            this.panelDoorF1Left.Name = "panelDoorF1Left";
            this.panelDoorF1Left.Size = new System.Drawing.Size(120, 180);
            this.panelDoorF1Left.TabIndex = 4;
            this.innerF1Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(62)))), ((int)(((byte)(74)))));
            this.innerF1Left.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDoorF1Left.Controls.Add(this.innerF1Left);
            this.panelDoorF1Right.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(64)))));
            this.panelDoorF1Right.Location = new System.Drawing.Point(195, 420);
            this.panelDoorF1Right.Name = "panelDoorF1Right";
            this.panelDoorF1Right.Size = new System.Drawing.Size(120, 180);
            this.panelDoorF1Right.TabIndex = 5;
            this.innerF1Right.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(62)))), ((int)(((byte)(74)))));
            this.innerF1Right.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDoorF1Right.Controls.Add(this.innerF1Right);
            // 
            // panelF2Interior
            // 
            this.panelF2Interior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));
            this.panelF2Interior.Location = new System.Drawing.Point(65, 85);
            this.panelF2Interior.Name = "panelF2Interior";
            this.panelF2Interior.Size = new System.Drawing.Size(250, 180);
            this.panelF2Interior.TabIndex = 2;
            this.panelF2Interior.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelInterior_Paint);
            // 
            // panelF1Interior
            // 
            this.panelF1Interior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(44)))));
            this.panelF1Interior.Location = new System.Drawing.Point(65, 420);
            this.panelF1Interior.Name = "panelF1Interior";
            this.panelF1Interior.Size = new System.Drawing.Size(250, 180);
            this.panelF1Interior.TabIndex = 3;
            this.panelF1Interior.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelInterior_Paint);
            // 
            // labelFloor2
            // 
            this.labelFloor2.AutoSize = true;
            this.labelFloor2.ForeColor = System.Drawing.Color.Gainsboro;
            this.labelFloor2.Location = new System.Drawing.Point(10, 160);
            this.labelFloor2.Name = "labelFloor2";
            this.labelFloor2.Size = new System.Drawing.Size(49, 15);
            this.labelFloor2.TabIndex = 6;
            this.labelFloor2.Text = "Floor 2";
            // 
            // labelFloor1
            // 
            this.labelFloor1.AutoSize = true;
            this.labelFloor1.ForeColor = System.Drawing.Color.Gainsboro;
            this.labelFloor1.Location = new System.Drawing.Point(10, 500);
            this.labelFloor1.Name = "labelFloor1";
            this.labelFloor1.Size = new System.Drawing.Size(49, 15);
            this.labelFloor1.TabIndex = 7;
            this.labelFloor1.Text = "Floor 1";
            // 
            // 
            // groupStatus
            // 
            this.groupStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupStatus.Controls.Add(this.labelDoorsValue);
            this.groupStatus.Controls.Add(this.labelDoorsTitle);
            this.groupStatus.Controls.Add(this.labelCurrentFloorValue);
            this.groupStatus.Controls.Add(this.labelCurrentFloorTitle);
            this.groupStatus.Controls.Add(this.labelStateValue);
            this.groupStatus.Controls.Add(this.labelStateTitle);
            this.groupStatus.Controls.Add(this.listLog);
            this.groupStatus.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupStatus.Location = new System.Drawing.Point(400, 40);
            this.groupStatus.Name = "groupStatus";
            this.groupStatus.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.groupStatus.Size = new System.Drawing.Size(320, 180);
            this.groupStatus.TabIndex = 10;
            this.groupStatus.TabStop = false;
            this.groupStatus.Text = "System Status";
            // 
            // labelStateTitle
            // 
            this.labelStateTitle.AutoSize = true;
            this.labelStateTitle.Location = new System.Drawing.Point(16, 34);
            this.labelStateTitle.Name = "labelStateTitle";
            this.labelStateTitle.Size = new System.Drawing.Size(35, 15);
            this.labelStateTitle.TabIndex = 0;
            this.labelStateTitle.Text = "State:";
            // 
            // labelStateValue
            // 
            this.labelStateValue.AutoSize = true;
            this.labelStateValue.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.labelStateValue.Location = new System.Drawing.Point(130, 34);
            this.labelStateValue.Name = "labelStateValue";
            this.labelStateValue.Size = new System.Drawing.Size(27, 15);
            this.labelStateValue.TabIndex = 1;
            this.labelStateValue.Text = "Idle";
            // 
            // labelCurrentFloorTitle
            // 
            this.labelCurrentFloorTitle.AutoSize = true;
            this.labelCurrentFloorTitle.Location = new System.Drawing.Point(16, 70);
            this.labelCurrentFloorTitle.Name = "labelCurrentFloorTitle";
            this.labelCurrentFloorTitle.Size = new System.Drawing.Size(78, 15);
            this.labelCurrentFloorTitle.TabIndex = 2;
            this.labelCurrentFloorTitle.Text = "Current Floor:";
            // 
            // labelCurrentFloorValue
            // 
            this.labelCurrentFloorValue.AutoSize = true;
            this.labelCurrentFloorValue.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.labelCurrentFloorValue.Location = new System.Drawing.Point(130, 70);
            this.labelCurrentFloorValue.Name = "labelCurrentFloorValue";
            this.labelCurrentFloorValue.Size = new System.Drawing.Size(13, 15);
            this.labelCurrentFloorValue.TabIndex = 3;
            this.labelCurrentFloorValue.Text = "1";
            // 
            // labelDoorsTitle
            // 
            this.labelDoorsTitle.AutoSize = true;
            this.labelDoorsTitle.Location = new System.Drawing.Point(16, 106);
            this.labelDoorsTitle.Name = "labelDoorsTitle";
            this.labelDoorsTitle.Size = new System.Drawing.Size(40, 15);
            this.labelDoorsTitle.TabIndex = 4;
            this.labelDoorsTitle.Text = "Doors:";
            // 
            // labelDoorsValue
            // 
            this.labelDoorsValue.AutoSize = true;
            this.labelDoorsValue.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.labelDoorsValue.Location = new System.Drawing.Point(130, 106);
            this.labelDoorsValue.Name = "labelDoorsValue";
            this.labelDoorsValue.Size = new System.Drawing.Size(41, 15);
            this.labelDoorsValue.TabIndex = 5;
            this.labelDoorsValue.Text = "Closed";
            // 
            // listLog
            // 
            this.listLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(46)))));
            this.listLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listLog.ForeColor = System.Drawing.Color.Gainsboro;
            this.listLog.FormattingEnabled = true;
            this.listLog.ItemHeight = 15;
            this.listLog.Location = new System.Drawing.Point(19, 126);
            this.listLog.Name = "listLog";
            this.listLog.Size = new System.Drawing.Size(282, 32);
            this.listLog.TabIndex = 6;
            // 
            // groupActions
            // 
            this.groupActions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupActions.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupActions.Location = new System.Drawing.Point(400, 630);
            this.groupActions.Name = "groupActions";
            this.groupActions.Size = new System.Drawing.Size(320, 60);
            this.groupActions.TabIndex = 14;
            this.groupActions.TabStop = false;
            this.groupActions.Text = "Actions";
            // 
            // btnAlarm
            // 
            this.btnAlarm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.btnAlarm.FlatAppearance.BorderSize = 0;
            this.btnAlarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlarm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlarm.ForeColor = System.Drawing.Color.White;
            this.btnAlarm.Location = new System.Drawing.Point(20, 22);
            this.btnAlarm.Name = "btnAlarm";
            this.btnAlarm.Size = new System.Drawing.Size(90, 28);
            this.btnAlarm.TabIndex = 0;
            this.btnAlarm.Text = "Alarm";
            this.btnAlarm.UseVisualStyleBackColor = false;
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Location = new System.Drawing.Point(120, 22);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(90, 28);
            this.btnHelp.TabIndex = 1;
            this.btnHelp.Text = "Help";
            this.btnHelp.UseVisualStyleBackColor = false;
            this.groupActions.Controls.Add(this.btnAlarm);
            this.groupActions.Controls.Add(this.btnHelp);
            // 
            // labelTopIndicator
            // 
            this.labelTopIndicator.BackColor = System.Drawing.Color.Black;
            this.labelTopIndicator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTopIndicator.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.labelTopIndicator.ForeColor = System.Drawing.Color.Orange;
            this.labelTopIndicator.Location = new System.Drawing.Point(330, 8);
            this.labelTopIndicator.Name = "labelTopIndicator";
            this.labelTopIndicator.Size = new System.Drawing.Size(100, 60);
            this.labelTopIndicator.TabIndex = 15;
            this.labelTopIndicator.Text = "1";
            this.labelTopIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Door handles visual (floor 2)
            // 
            this.handleF2Left.BackColor = System.Drawing.Color.Orange;
            this.handleF2Left.Size = new System.Drawing.Size(6, 80);
            this.handleF2Left.Location = new System.Drawing.Point(0, 0);
            this.handleF2Right.BackColor = System.Drawing.Color.Orange;
            this.handleF2Right.Size = new System.Drawing.Size(6, 80);
            this.handleF2Right.Location = new System.Drawing.Point(0, 0);
            // 
            // Door handles visual (floor 1)
            // 
            this.handleF1Left.BackColor = System.Drawing.Color.Orange;
            this.handleF1Left.Size = new System.Drawing.Size(6, 80);
            this.handleF1Left.Location = new System.Drawing.Point(0, 0);
            this.handleF1Right.BackColor = System.Drawing.Color.Orange;
            this.handleF1Right.Size = new System.Drawing.Size(6, 80);
            this.handleF1Right.Location = new System.Drawing.Point(0, 0);
            // 
            // Inside Controls (Panel)
            // 
            this.groupInside = new System.Windows.Forms.GroupBox();
            this.groupInside.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupInside.Location = new System.Drawing.Point(400, 240);
            this.groupInside.Name = "groupInside";
            this.groupInside.Size = new System.Drawing.Size(320, 180);
            this.groupInside.TabIndex = 11;
            this.groupInside.TabStop = false;
            this.groupInside.Text = "Inside Elevator";
            this.btnInsideF1 = new System.Windows.Forms.Button();
            this.btnInsideF2 = new System.Windows.Forms.Button();
            this.btnInsideOpen = new System.Windows.Forms.Button();
            this.btnInsideClose = new System.Windows.Forms.Button();
            this.btnInsideF1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnInsideF1.FlatAppearance.BorderSize = 0;
            this.btnInsideF1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsideF1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsideF1.ForeColor = System.Drawing.Color.White;
            this.btnInsideF1.Location = new System.Drawing.Point(20, 40);
            this.btnInsideF1.Name = "btnInsideF1";
            this.btnInsideF1.Size = new System.Drawing.Size(60, 30);
            this.btnInsideF1.Text = "1";
            this.btnInsideF1.UseVisualStyleBackColor = false;
            this.btnInsideF2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnInsideF2.FlatAppearance.BorderSize = 0;
            this.btnInsideF2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsideF2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsideF2.ForeColor = System.Drawing.Color.White;
            this.btnInsideF2.Location = new System.Drawing.Point(90, 40);
            this.btnInsideF2.Name = "btnInsideF2";
            this.btnInsideF2.Size = new System.Drawing.Size(60, 30);
            this.btnInsideF2.Text = "2";
            this.btnInsideF2.UseVisualStyleBackColor = false;
            this.btnInsideOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnInsideOpen.FlatAppearance.BorderSize = 0;
            this.btnInsideOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsideOpen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInsideOpen.ForeColor = System.Drawing.Color.White;
            this.btnInsideOpen.Location = new System.Drawing.Point(20, 90);
            this.btnInsideOpen.Name = "btnInsideOpen";
            this.btnInsideOpen.Size = new System.Drawing.Size(60, 30);
            this.btnInsideOpen.Text = "Open";
            this.btnInsideOpen.UseVisualStyleBackColor = false;
            this.btnInsideClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnInsideClose.FlatAppearance.BorderSize = 0;
            this.btnInsideClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsideClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInsideClose.ForeColor = System.Drawing.Color.White;
            this.btnInsideClose.Location = new System.Drawing.Point(90, 90);
            this.btnInsideClose.Name = "btnInsideClose";
            this.btnInsideClose.Size = new System.Drawing.Size(60, 30);
            this.btnInsideClose.Text = "Close";
            this.btnInsideClose.UseVisualStyleBackColor = false;
            this.groupInside.Controls.Add(this.btnInsideF1);
            this.groupInside.Controls.Add(this.btnInsideF2);
            this.groupInside.Controls.Add(this.btnInsideOpen);
            this.groupInside.Controls.Add(this.btnInsideClose);
            // 
            // Outside Controls (Panel)
            // 
            this.groupOutside = new System.Windows.Forms.GroupBox();
            this.groupOutside.ForeColor = System.Drawing.Color.Gainsboro;
            this.groupOutside.Location = new System.Drawing.Point(400, 440);
            this.groupOutside.Name = "groupOutside";
            this.groupOutside.Size = new System.Drawing.Size(320, 180);
            this.groupOutside.TabIndex = 12;
            this.groupOutside.TabStop = false;
            this.groupOutside.Text = "Outside Elevator";
            this.btnOutsideF1Up = new System.Windows.Forms.Button();
            this.btnOutsideF2Down = new System.Windows.Forms.Button();
            this.btnOutsideF1Up.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnOutsideF1Up.FlatAppearance.BorderSize = 0;
            this.btnOutsideF1Up.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutsideF1Up.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOutsideF1Up.ForeColor = System.Drawing.Color.White;
            this.btnOutsideF1Up.Location = new System.Drawing.Point(20, 40);
            this.btnOutsideF1Up.Name = "btnOutsideF1Up";
            this.btnOutsideF1Up.Size = new System.Drawing.Size(130, 30);
            this.btnOutsideF1Up.Text = "Floor 1 - Call Down";
            this.btnOutsideF1Up.UseVisualStyleBackColor = false;
            this.btnOutsideF2Down.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnOutsideF2Down.FlatAppearance.BorderSize = 0;
            this.btnOutsideF2Down.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutsideF2Down.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOutsideF2Down.ForeColor = System.Drawing.Color.White;
            this.btnOutsideF2Down.Location = new System.Drawing.Point(20, 90);
            this.btnOutsideF2Down.Name = "btnOutsideF2Down";
            this.btnOutsideF2Down.Size = new System.Drawing.Size(130, 30);
            this.btnOutsideF2Down.Text = "Floor 2 - Call Up";
            this.btnOutsideF2Down.UseVisualStyleBackColor = false;
            this.groupOutside.Controls.Add(this.btnOutsideF1Up);
            this.groupOutside.Controls.Add(this.btnOutsideF2Down);
            // 
            // btnExit
            // 
            this.btnExit = new System.Windows.Forms.Button();
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(635, 660);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 28);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.ClientSize = new System.Drawing.Size(760, 700);
            this.Controls.Add(this.groupActions);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.groupOutside);
            this.Controls.Add(this.groupInside);
            this.Controls.Add(this.groupStatus);
            this.Controls.Add(this.handleF1Right);
            this.Controls.Add(this.handleF1Left);
            this.Controls.Add(this.handleF2Right);
            this.Controls.Add(this.handleF2Left);
            this.Controls.Add(this.labelTopIndicator);
            this.Controls.Add(this.labelFloor1);
            this.Controls.Add(this.labelFloor2);
            this.Controls.Add(this.panelDoorF1Right);
            this.Controls.Add(this.panelDoorF1Left);
            this.Controls.Add(this.panelDoorF2Right);
            this.Controls.Add(this.panelDoorF2Left);
            this.Controls.Add(this.panelF1Interior);
            this.Controls.Add(this.panelF2Interior);
            this.Controls.Add(this.panelCabin);
            this.Controls.Add(this.panelShaft);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Elevator System (UI Prototype)";
            this.groupStatus.ResumeLayout(false);
            this.groupStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelShaft;
        private System.Windows.Forms.Panel panelCabin;
        private System.Windows.Forms.Panel panelDoorF2Left;
        private System.Windows.Forms.Panel panelDoorF2Right;
        private System.Windows.Forms.Panel panelDoorF1Left;
        private System.Windows.Forms.Panel panelDoorF1Right;
        private System.Windows.Forms.Label labelFloor2;
        private System.Windows.Forms.Label labelFloor1;
        private System.Windows.Forms.GroupBox groupStatus;
        private System.Windows.Forms.Label labelStateValue;
        private System.Windows.Forms.Label labelStateTitle;
        private System.Windows.Forms.Label labelCurrentFloorValue;
        private System.Windows.Forms.Label labelCurrentFloorTitle;
        private System.Windows.Forms.Label labelDoorsValue;
        private System.Windows.Forms.Label labelDoorsTitle;
        private System.Windows.Forms.GroupBox groupInside;
        private System.Windows.Forms.GroupBox groupOutside;
        private System.Windows.Forms.Button btnInsideF1;
        private System.Windows.Forms.Button btnInsideF2;
        private System.Windows.Forms.Button btnInsideOpen;
        private System.Windows.Forms.Button btnInsideClose;
        private System.Windows.Forms.Button btnOutsideF1Up;
        private System.Windows.Forms.Button btnOutsideF2Down;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ListBox listLog;
        private System.Windows.Forms.GroupBox groupActions;
        private System.Windows.Forms.Button btnAlarm;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Label labelTopIndicator;
        private System.Windows.Forms.Panel handleF2Left;
        private System.Windows.Forms.Panel handleF2Right;
        private System.Windows.Forms.Panel handleF1Left;
        private System.Windows.Forms.Panel handleF1Right;
        private System.Windows.Forms.Panel panelF2Interior;
        private System.Windows.Forms.Panel panelF1Interior;
        private System.Windows.Forms.Panel innerF2Left;
        private System.Windows.Forms.Panel innerF2Right;
        private System.Windows.Forms.Panel innerF1Left;
        private System.Windows.Forms.Panel innerF1Right;
    }
}

