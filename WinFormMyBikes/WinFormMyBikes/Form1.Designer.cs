namespace WinFormMyBikes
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
            this.components = new System.ComponentModel.Container();
            this.labelGroundHeight = new System.Windows.Forms.Label();
            this.errorProviderApp = new System.Windows.Forms.ErrorProvider(this.components);
            this.textBoxGroundHeight = new System.Windows.Forms.TextBox();
            this.buttonPrintRoadBike = new System.Windows.Forms.Button();
            this.buttonPrintMountainBike = new System.Windows.Forms.Button();
            this.labelYear = new System.Windows.Forms.Label();
            this.labelDay = new System.Windows.Forms.Label();
            this.labelMonth = new System.Windows.Forms.Label();
            this.textBoxYear = new System.Windows.Forms.TextBox();
            this.textBoxDay = new System.Windows.Forms.TextBox();
            this.textBoxMonth = new System.Windows.Forms.TextBox();
            this.labelMadeDate = new System.Windows.Forms.Label();
            this.textBoxKey = new System.Windows.Forms.TextBox();
            this.labelKey = new System.Windows.Forms.Label();
            this.buttonRemove = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.textBoxSeatHeight = new System.Windows.Forms.TextBox();
            this.labelSeatHeight = new System.Windows.Forms.Label();
            this.comboBoxSuspensionType = new System.Windows.Forms.ComboBox();
            this.labelSuspension = new System.Windows.Forms.Label();
            this.labelBikeType = new System.Windows.Forms.Label();
            this.comboBoxBikeType = new System.Windows.Forms.ComboBox();
            this.labelColor = new System.Windows.Forms.Label();
            this.textBoxSpeed = new System.Windows.Forms.TextBox();
            this.labelSpeed = new System.Windows.Forms.Label();
            this.textBoxMake = new System.Windows.Forms.TextBox();
            this.labelMake = new System.Windows.Forms.Label();
            this.comboBoxColor = new System.Windows.Forms.ComboBox();
            this.listBoxBikes = new System.Windows.Forms.ListBox();
            this.textBoxNumber = new System.Windows.Forms.TextBox();
            this.labelNumber = new System.Windows.Forms.Label();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.labelGroupName = new System.Windows.Forms.Label();
            this.comboBoxTransmission = new System.Windows.Forms.ComboBox();
            this.labelTranmission = new System.Windows.Forms.Label();
            this.comboBoxTheftAlarm = new System.Windows.Forms.ComboBox();
            this.labelTheftAlarm = new System.Windows.Forms.Label();
            this.buttonPrintElectricBike = new System.Windows.Forms.Button();
            this.listViewBikes = new System.Windows.Forms.ListView();
            this.columnHeaderNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderMake = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSpeed = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderColor = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderMonth = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDay = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderYear = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.buttonReadFromBinaryFile = new System.Windows.Forms.Button();
            this.buttonWriteToBinaryFile = new System.Windows.Forms.Button();
            this.buttonShowListView = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderApp)).BeginInit();
            this.SuspendLayout();
            // 
            // labelGroundHeight
            // 
            this.labelGroundHeight.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelGroundHeight.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelGroundHeight.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGroundHeight.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelGroundHeight.Location = new System.Drawing.Point(14, 410);
            this.labelGroundHeight.Name = "labelGroundHeight";
            this.labelGroundHeight.Size = new System.Drawing.Size(197, 35);
            this.labelGroundHeight.TabIndex = 99;
            this.labelGroundHeight.Text = "Height From Ground:";
            this.labelGroundHeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorProviderApp
            // 
            this.errorProviderApp.ContainerControl = this;
            // 
            // textBoxGroundHeight
            // 
            this.textBoxGroundHeight.Location = new System.Drawing.Point(243, 425);
            this.textBoxGroundHeight.Name = "textBoxGroundHeight";
            this.textBoxGroundHeight.Size = new System.Drawing.Size(157, 20);
            this.textBoxGroundHeight.TabIndex = 100;
            // 
            // buttonPrintRoadBike
            // 
            this.buttonPrintRoadBike.Location = new System.Drawing.Point(448, 682);
            this.buttonPrintRoadBike.Name = "buttonPrintRoadBike";
            this.buttonPrintRoadBike.Size = new System.Drawing.Size(191, 29);
            this.buttonPrintRoadBike.TabIndex = 98;
            this.buttonPrintRoadBike.Text = "PRINT RoadBike";
            this.buttonPrintRoadBike.UseVisualStyleBackColor = true;
            this.buttonPrintRoadBike.Click += new System.EventHandler(this.buttonPrintRoadBike_Click);
            // 
            // buttonPrintMountainBike
            // 
            this.buttonPrintMountainBike.Location = new System.Drawing.Point(251, 682);
            this.buttonPrintMountainBike.Name = "buttonPrintMountainBike";
            this.buttonPrintMountainBike.Size = new System.Drawing.Size(191, 29);
            this.buttonPrintMountainBike.TabIndex = 97;
            this.buttonPrintMountainBike.Text = "PRINT MountainBIke";
            this.buttonPrintMountainBike.UseVisualStyleBackColor = true;
            this.buttonPrintMountainBike.Click += new System.EventHandler(this.buttonPrintMountainBike_Click);
            // 
            // labelYear
            // 
            this.labelYear.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelYear.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelYear.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelYear.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelYear.Location = new System.Drawing.Point(593, 374);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(48, 23);
            this.labelYear.TabIndex = 96;
            this.labelYear.Text = "Year";
            this.labelYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDay
            // 
            this.labelDay.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelDay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelDay.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDay.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelDay.Location = new System.Drawing.Point(448, 374);
            this.labelDay.Name = "labelDay";
            this.labelDay.Size = new System.Drawing.Size(42, 23);
            this.labelDay.TabIndex = 95;
            this.labelDay.Text = "Day";
            this.labelDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelMonth
            // 
            this.labelMonth.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelMonth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelMonth.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMonth.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelMonth.Location = new System.Drawing.Point(300, 374);
            this.labelMonth.Name = "labelMonth";
            this.labelMonth.Size = new System.Drawing.Size(63, 23);
            this.labelMonth.TabIndex = 94;
            this.labelMonth.Text = "Month";
            this.labelMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxYear
            // 
            this.textBoxYear.Location = new System.Drawing.Point(524, 377);
            this.textBoxYear.Name = "textBoxYear";
            this.textBoxYear.Size = new System.Drawing.Size(63, 20);
            this.textBoxYear.TabIndex = 93;
            // 
            // textBoxDay
            // 
            this.textBoxDay.Location = new System.Drawing.Point(393, 377);
            this.textBoxDay.Name = "textBoxDay";
            this.textBoxDay.Size = new System.Drawing.Size(49, 20);
            this.textBoxDay.TabIndex = 92;
            // 
            // textBoxMonth
            // 
            this.textBoxMonth.Location = new System.Drawing.Point(243, 377);
            this.textBoxMonth.Name = "textBoxMonth";
            this.textBoxMonth.Size = new System.Drawing.Size(51, 20);
            this.textBoxMonth.TabIndex = 91;
            // 
            // labelMadeDate
            // 
            this.labelMadeDate.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelMadeDate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelMadeDate.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMadeDate.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelMadeDate.Location = new System.Drawing.Point(14, 360);
            this.labelMadeDate.Name = "labelMadeDate";
            this.labelMadeDate.Size = new System.Drawing.Size(108, 37);
            this.labelMadeDate.TabIndex = 90;
            this.labelMadeDate.Text = "Made Date:";
            this.labelMadeDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxKey
            // 
            this.textBoxKey.Location = new System.Drawing.Point(1206, 472);
            this.textBoxKey.Name = "textBoxKey";
            this.textBoxKey.Size = new System.Drawing.Size(230, 20);
            this.textBoxKey.TabIndex = 89;
            // 
            // labelKey
            // 
            this.labelKey.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelKey.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelKey.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelKey.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelKey.Location = new System.Drawing.Point(1205, 418);
            this.labelKey.Name = "labelKey";
            this.labelKey.Size = new System.Drawing.Size(231, 42);
            this.labelKey.TabIndex = 88;
            this.labelKey.Text = "Enter the Serial Number:";
            this.labelKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonRemove
            // 
            this.buttonRemove.Location = new System.Drawing.Point(1319, 533);
            this.buttonRemove.Name = "buttonRemove";
            this.buttonRemove.Size = new System.Drawing.Size(118, 29);
            this.buttonRemove.TabIndex = 87;
            this.buttonRemove.Text = "REMOVE";
            this.buttonRemove.UseVisualStyleBackColor = true;
            this.buttonRemove.Click += new System.EventHandler(this.buttonRemove_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(1318, 498);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(118, 29);
            this.buttonSearch.TabIndex = 86;
            this.buttonSearch.Text = "SEARCH";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(1319, 682);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(118, 29);
            this.buttonExit.TabIndex = 85;
            this.buttonExit.Text = "EXIT";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonReset
            // 
            this.buttonReset.Location = new System.Drawing.Point(966, 682);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(118, 29);
            this.buttonReset.TabIndex = 84;
            this.buttonReset.Text = "RESET";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Location = new System.Drawing.Point(842, 682);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(118, 29);
            this.buttonUpdate.TabIndex = 83;
            this.buttonUpdate.Text = "UPDATE";
            this.buttonUpdate.UseVisualStyleBackColor = true;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonPrint
            // 
            this.buttonPrint.Location = new System.Drawing.Point(127, 682);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(118, 29);
            this.buttonPrint.TabIndex = 82;
            this.buttonPrint.Text = "PRINT";
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            // 
            // textBoxSeatHeight
            // 
            this.textBoxSeatHeight.Location = new System.Drawing.Point(243, 513);
            this.textBoxSeatHeight.Name = "textBoxSeatHeight";
            this.textBoxSeatHeight.Size = new System.Drawing.Size(157, 20);
            this.textBoxSeatHeight.TabIndex = 81;
            // 
            // labelSeatHeight
            // 
            this.labelSeatHeight.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelSeatHeight.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelSeatHeight.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSeatHeight.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelSeatHeight.Location = new System.Drawing.Point(14, 500);
            this.labelSeatHeight.Name = "labelSeatHeight";
            this.labelSeatHeight.Size = new System.Drawing.Size(134, 33);
            this.labelSeatHeight.TabIndex = 80;
            this.labelSeatHeight.Text = "Seat Height:";
            this.labelSeatHeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxSuspensionType
            // 
            this.comboBoxSuspensionType.FormattingEnabled = true;
            this.comboBoxSuspensionType.Location = new System.Drawing.Point(243, 472);
            this.comboBoxSuspensionType.Name = "comboBoxSuspensionType";
            this.comboBoxSuspensionType.Size = new System.Drawing.Size(189, 21);
            this.comboBoxSuspensionType.TabIndex = 79;
            // 
            // labelSuspension
            // 
            this.labelSuspension.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelSuspension.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelSuspension.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSuspension.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelSuspension.Location = new System.Drawing.Point(14, 457);
            this.labelSuspension.Name = "labelSuspension";
            this.labelSuspension.Size = new System.Drawing.Size(169, 36);
            this.labelSuspension.TabIndex = 78;
            this.labelSuspension.Text = "Suspension Type:";
            this.labelSuspension.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelBikeType
            // 
            this.labelBikeType.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelBikeType.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelBikeType.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBikeType.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelBikeType.Location = new System.Drawing.Point(14, 83);
            this.labelBikeType.Name = "labelBikeType";
            this.labelBikeType.Size = new System.Drawing.Size(108, 39);
            this.labelBikeType.TabIndex = 77;
            this.labelBikeType.Text = "Bike Type:";
            this.labelBikeType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxBikeType
            // 
            this.comboBoxBikeType.FormattingEnabled = true;
            this.comboBoxBikeType.Location = new System.Drawing.Point(243, 101);
            this.comboBoxBikeType.Name = "comboBoxBikeType";
            this.comboBoxBikeType.Size = new System.Drawing.Size(189, 21);
            this.comboBoxBikeType.TabIndex = 76;
            this.comboBoxBikeType.SelectedIndexChanged += new System.EventHandler(this.comboBoxBikeType_SelectedIndexChanged);
            // 
            // labelColor
            // 
            this.labelColor.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelColor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelColor.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColor.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelColor.Location = new System.Drawing.Point(14, 305);
            this.labelColor.Name = "labelColor";
            this.labelColor.Size = new System.Drawing.Size(85, 41);
            this.labelColor.TabIndex = 75;
            this.labelColor.Text = "Color:";
            this.labelColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxSpeed
            // 
            this.textBoxSpeed.Location = new System.Drawing.Point(243, 265);
            this.textBoxSpeed.Name = "textBoxSpeed";
            this.textBoxSpeed.Size = new System.Drawing.Size(157, 20);
            this.textBoxSpeed.TabIndex = 74;
            // 
            // labelSpeed
            // 
            this.labelSpeed.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelSpeed.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelSpeed.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSpeed.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelSpeed.Location = new System.Drawing.Point(14, 247);
            this.labelSpeed.Name = "labelSpeed";
            this.labelSpeed.Size = new System.Drawing.Size(85, 38);
            this.labelSpeed.TabIndex = 73;
            this.labelSpeed.Text = "Speed:";
            this.labelSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxMake
            // 
            this.textBoxMake.Location = new System.Drawing.Point(243, 209);
            this.textBoxMake.Name = "textBoxMake";
            this.textBoxMake.Size = new System.Drawing.Size(157, 20);
            this.textBoxMake.TabIndex = 72;
            // 
            // labelMake
            // 
            this.labelMake.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelMake.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelMake.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMake.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelMake.Location = new System.Drawing.Point(14, 189);
            this.labelMake.Name = "labelMake";
            this.labelMake.Size = new System.Drawing.Size(85, 40);
            this.labelMake.TabIndex = 71;
            this.labelMake.Text = "Make:";
            this.labelMake.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxColor
            // 
            this.comboBoxColor.FormattingEnabled = true;
            this.comboBoxColor.Location = new System.Drawing.Point(243, 325);
            this.comboBoxColor.Name = "comboBoxColor";
            this.comboBoxColor.Size = new System.Drawing.Size(189, 21);
            this.comboBoxColor.TabIndex = 70;
            // 
            // listBoxBikes
            // 
            this.listBoxBikes.FormattingEnabled = true;
            this.listBoxBikes.Location = new System.Drawing.Point(784, 65);
            this.listBoxBikes.Name = "listBoxBikes";
            this.listBoxBikes.Size = new System.Drawing.Size(653, 147);
            this.listBoxBikes.TabIndex = 69;
            this.listBoxBikes.SelectedIndexChanged += new System.EventHandler(this.listBoxBikes_SelectedIndexChanged);
            // 
            // textBoxNumber
            // 
            this.textBoxNumber.Location = new System.Drawing.Point(243, 157);
            this.textBoxNumber.Name = "textBoxNumber";
            this.textBoxNumber.Size = new System.Drawing.Size(157, 20);
            this.textBoxNumber.TabIndex = 68;
            // 
            // labelNumber
            // 
            this.labelNumber.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelNumber.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelNumber.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNumber.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelNumber.Location = new System.Drawing.Point(14, 141);
            this.labelNumber.Name = "labelNumber";
            this.labelNumber.Size = new System.Drawing.Size(134, 36);
            this.labelNumber.TabIndex = 67;
            this.labelNumber.Text = "Serial Number:";
            this.labelNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(3, 682);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(118, 29);
            this.buttonAdd.TabIndex = 66;
            this.buttonAdd.Text = "ADD";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // labelGroupName
            // 
            this.labelGroupName.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelGroupName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelGroupName.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGroupName.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelGroupName.Location = new System.Drawing.Point(448, 9);
            this.labelGroupName.Name = "labelGroupName";
            this.labelGroupName.Size = new System.Drawing.Size(441, 29);
            this.labelGroupName.TabIndex = 101;
            this.labelGroupName.Text = "Riyaz Badhan and Borui Cui";
            this.labelGroupName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxTransmission
            // 
            this.comboBoxTransmission.FormattingEnabled = true;
            this.comboBoxTransmission.Location = new System.Drawing.Point(243, 555);
            this.comboBoxTransmission.Name = "comboBoxTransmission";
            this.comboBoxTransmission.Size = new System.Drawing.Size(189, 21);
            this.comboBoxTransmission.TabIndex = 103;
            // 
            // labelTranmission
            // 
            this.labelTranmission.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelTranmission.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelTranmission.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTranmission.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelTranmission.Location = new System.Drawing.Point(14, 545);
            this.labelTranmission.Name = "labelTranmission";
            this.labelTranmission.Size = new System.Drawing.Size(169, 31);
            this.labelTranmission.TabIndex = 102;
            this.labelTranmission.Text = "Transmission Type:";
            this.labelTranmission.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxTheftAlarm
            // 
            this.comboBoxTheftAlarm.FormattingEnabled = true;
            this.comboBoxTheftAlarm.Location = new System.Drawing.Point(243, 597);
            this.comboBoxTheftAlarm.Name = "comboBoxTheftAlarm";
            this.comboBoxTheftAlarm.Size = new System.Drawing.Size(189, 21);
            this.comboBoxTheftAlarm.TabIndex = 105;
            // 
            // labelTheftAlarm
            // 
            this.labelTheftAlarm.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.labelTheftAlarm.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelTheftAlarm.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTheftAlarm.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.labelTheftAlarm.Location = new System.Drawing.Point(14, 587);
            this.labelTheftAlarm.Name = "labelTheftAlarm";
            this.labelTheftAlarm.Size = new System.Drawing.Size(169, 36);
            this.labelTheftAlarm.TabIndex = 104;
            this.labelTheftAlarm.Text = "Theft Alarm:";
            this.labelTheftAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonPrintElectricBike
            // 
            this.buttonPrintElectricBike.Location = new System.Drawing.Point(645, 682);
            this.buttonPrintElectricBike.Name = "buttonPrintElectricBike";
            this.buttonPrintElectricBike.Size = new System.Drawing.Size(191, 29);
            this.buttonPrintElectricBike.TabIndex = 106;
            this.buttonPrintElectricBike.Text = "PRINT ElectricBike";
            this.buttonPrintElectricBike.UseVisualStyleBackColor = true;
            this.buttonPrintElectricBike.Click += new System.EventHandler(this.buttonPrintElectricBike_Click);
            // 
            // listViewBikes
            // 
            this.listViewBikes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderNumber,
            this.columnHeaderMake,
            this.columnHeaderSpeed,
            this.columnHeaderColor,
            this.columnHeaderMonth,
            this.columnHeaderDay,
            this.columnHeaderYear});
            this.listViewBikes.FullRowSelect = true;
            this.listViewBikes.GridLines = true;
            this.listViewBikes.HideSelection = false;
            this.listViewBikes.Location = new System.Drawing.Point(959, 279);
            this.listViewBikes.Name = "listViewBikes";
            this.listViewBikes.Size = new System.Drawing.Size(478, 118);
            this.listViewBikes.TabIndex = 107;
            this.listViewBikes.UseCompatibleStateImageBehavior = false;
            this.listViewBikes.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderNumber
            // 
            this.columnHeaderNumber.Text = "Number";
            // 
            // columnHeaderMake
            // 
            this.columnHeaderMake.Text = "Make";
            // 
            // columnHeaderSpeed
            // 
            this.columnHeaderSpeed.Text = "Speed";
            // 
            // columnHeaderColor
            // 
            this.columnHeaderColor.Text = "Color";
            // 
            // columnHeaderMonth
            // 
            this.columnHeaderMonth.Text = "Made Month";
            this.columnHeaderMonth.Width = 92;
            // 
            // columnHeaderDay
            // 
            this.columnHeaderDay.Text = "Day";
            this.columnHeaderDay.Width = 72;
            // 
            // columnHeaderYear
            // 
            this.columnHeaderYear.Text = "Year";
            this.columnHeaderYear.Width = 73;
            // 
            // buttonReadFromBinaryFile
            // 
            this.buttonReadFromBinaryFile.Location = new System.Drawing.Point(1265, 598);
            this.buttonReadFromBinaryFile.Name = "buttonReadFromBinaryFile";
            this.buttonReadFromBinaryFile.Size = new System.Drawing.Size(171, 25);
            this.buttonReadFromBinaryFile.TabIndex = 109;
            this.buttonReadFromBinaryFile.Text = "Read From Binary File";
            this.buttonReadFromBinaryFile.UseVisualStyleBackColor = true;
            this.buttonReadFromBinaryFile.Click += new System.EventHandler(this.buttonReadFromBinaryFile_Click);
            // 
            // buttonWriteToBinaryFile
            // 
            this.buttonWriteToBinaryFile.Location = new System.Drawing.Point(1265, 568);
            this.buttonWriteToBinaryFile.Name = "buttonWriteToBinaryFile";
            this.buttonWriteToBinaryFile.Size = new System.Drawing.Size(171, 24);
            this.buttonWriteToBinaryFile.TabIndex = 108;
            this.buttonWriteToBinaryFile.Text = "Write To Binary File";
            this.buttonWriteToBinaryFile.UseVisualStyleBackColor = true;
            this.buttonWriteToBinaryFile.Click += new System.EventHandler(this.buttonWriteToBinaryFile_Click);
            // 
            // buttonShowListView
            // 
            this.buttonShowListView.Location = new System.Drawing.Point(1243, 240);
            this.buttonShowListView.Name = "buttonShowListView";
            this.buttonShowListView.Size = new System.Drawing.Size(194, 33);
            this.buttonShowListView.TabIndex = 110;
            this.buttonShowListView.Text = "Print Bikes List into listView";
            this.buttonShowListView.UseVisualStyleBackColor = true;
            this.buttonShowListView.Click += new System.EventHandler(this.buttonShowListView_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WinFormMyBikes.Properties.Resources.pexels_pixabay_161407;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1444, 723);
            this.Controls.Add(this.buttonShowListView);
            this.Controls.Add(this.buttonReadFromBinaryFile);
            this.Controls.Add(this.buttonWriteToBinaryFile);
            this.Controls.Add(this.listViewBikes);
            this.Controls.Add(this.buttonPrintElectricBike);
            this.Controls.Add(this.comboBoxTheftAlarm);
            this.Controls.Add(this.labelTheftAlarm);
            this.Controls.Add(this.comboBoxTransmission);
            this.Controls.Add(this.labelTranmission);
            this.Controls.Add(this.labelGroupName);
            this.Controls.Add(this.labelGroundHeight);
            this.Controls.Add(this.textBoxGroundHeight);
            this.Controls.Add(this.buttonPrintRoadBike);
            this.Controls.Add(this.buttonPrintMountainBike);
            this.Controls.Add(this.labelYear);
            this.Controls.Add(this.labelDay);
            this.Controls.Add(this.labelMonth);
            this.Controls.Add(this.textBoxYear);
            this.Controls.Add(this.textBoxDay);
            this.Controls.Add(this.textBoxMonth);
            this.Controls.Add(this.labelMadeDate);
            this.Controls.Add(this.textBoxKey);
            this.Controls.Add(this.labelKey);
            this.Controls.Add(this.buttonRemove);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonPrint);
            this.Controls.Add(this.textBoxSeatHeight);
            this.Controls.Add(this.labelSeatHeight);
            this.Controls.Add(this.comboBoxSuspensionType);
            this.Controls.Add(this.labelSuspension);
            this.Controls.Add(this.labelBikeType);
            this.Controls.Add(this.comboBoxBikeType);
            this.Controls.Add(this.labelColor);
            this.Controls.Add(this.textBoxSpeed);
            this.Controls.Add(this.labelSpeed);
            this.Controls.Add(this.textBoxMake);
            this.Controls.Add(this.labelMake);
            this.Controls.Add(this.comboBoxColor);
            this.Controls.Add(this.listBoxBikes);
            this.Controls.Add(this.textBoxNumber);
            this.Controls.Add(this.labelNumber);
            this.Controls.Add(this.buttonAdd);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.Name = "Form1";
            this.Text = "Bike Factory";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderApp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelGroundHeight;
        private System.Windows.Forms.ErrorProvider errorProviderApp;
        private System.Windows.Forms.TextBox textBoxGroundHeight;
        private System.Windows.Forms.Button buttonPrintRoadBike;
        private System.Windows.Forms.Button buttonPrintMountainBike;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.Label labelDay;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.TextBox textBoxYear;
        private System.Windows.Forms.TextBox textBoxDay;
        private System.Windows.Forms.TextBox textBoxMonth;
        private System.Windows.Forms.Label labelMadeDate;
        private System.Windows.Forms.TextBox textBoxKey;
        private System.Windows.Forms.Label labelKey;
        private System.Windows.Forms.Button buttonRemove;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonPrint;
        private System.Windows.Forms.TextBox textBoxSeatHeight;
        private System.Windows.Forms.Label labelSeatHeight;
        private System.Windows.Forms.ComboBox comboBoxSuspensionType;
        private System.Windows.Forms.Label labelSuspension;
        private System.Windows.Forms.Label labelBikeType;
        private System.Windows.Forms.ComboBox comboBoxBikeType;
        private System.Windows.Forms.Label labelColor;
        private System.Windows.Forms.TextBox textBoxSpeed;
        private System.Windows.Forms.Label labelSpeed;
        private System.Windows.Forms.TextBox textBoxMake;
        private System.Windows.Forms.Label labelMake;
        private System.Windows.Forms.ComboBox comboBoxColor;
        private System.Windows.Forms.ListBox listBoxBikes;
        private System.Windows.Forms.TextBox textBoxNumber;
        private System.Windows.Forms.Label labelNumber;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label labelGroupName;
        private System.Windows.Forms.ComboBox comboBoxTheftAlarm;
        private System.Windows.Forms.Label labelTheftAlarm;
        private System.Windows.Forms.ComboBox comboBoxTransmission;
        private System.Windows.Forms.Label labelTranmission;
        private System.Windows.Forms.Button buttonPrintElectricBike;
        private System.Windows.Forms.ListView listViewBikes;
        private System.Windows.Forms.ColumnHeader columnHeaderNumber;
        private System.Windows.Forms.ColumnHeader columnHeaderMake;
        private System.Windows.Forms.ColumnHeader columnHeaderSpeed;
        private System.Windows.Forms.ColumnHeader columnHeaderColor;
        private System.Windows.Forms.ColumnHeader columnHeaderMonth;
        private System.Windows.Forms.ColumnHeader columnHeaderDay;
        private System.Windows.Forms.ColumnHeader columnHeaderYear;
        private System.Windows.Forms.Button buttonReadFromBinaryFile;
        private System.Windows.Forms.Button buttonWriteToBinaryFile;
        private System.Windows.Forms.Button buttonShowListView;
    }
}

