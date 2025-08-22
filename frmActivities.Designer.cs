namespace _1001312_Marjan_FitnessTracker
{
    partial class frmActivities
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gv = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDistance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCalories = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSets = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRepetitions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPosesCompleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colElevationGain = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcitivityDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlData = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.cboActivity = new System.Windows.Forms.ComboBox();
            this.ddActivityDate = new System.Windows.Forms.DateTimePicker();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.txtElevationGain = new System.Windows.Forms.TextBox();
            this.txtPosesCompletion = new System.Windows.Forms.TextBox();
            this.txtRepetitions = new System.Windows.Forms.TextBox();
            this.txtSets = new System.Windows.Forms.TextBox();
            this.txtCalories = new System.Windows.Forms.TextBox();
            this.lblCalories = new System.Windows.Forms.Label();
            this.lblActivityDate = new System.Windows.Forms.Label();
            this.lblElevationGain = new System.Windows.Forms.Label();
            this.lblPosesCompletion = new System.Windows.Forms.Label();
            this.lblRepetitions = new System.Windows.Forms.Label();
            this.lblSets = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblActivity = new System.Windows.Forms.Label();
            this.Label100 = new System.Windows.Forms.Label();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlActivities = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gv)).BeginInit();
            this.pnlData.SuspendLayout();
            this.pnlActivities.SuspendLayout();
            this.SuspendLayout();
            // 
            // gv
            // 
            this.gv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colUser,
            this.colActivity,
            this.colDuration,
            this.colDistance,
            this.colCalories,
            this.colSets,
            this.colRepetitions,
            this.colPosesCompleted,
            this.colElevationGain,
            this.colAcitivityDate,
            this.btnEdit,
            this.btnDelete});
            this.gv.Location = new System.Drawing.Point(-1, 95);
            this.gv.Name = "gv";
            this.gv.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.gv.Size = new System.Drawing.Size(1224, 327);
            this.gv.TabIndex = 1;
            this.gv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gv_CellContentClick);
            // 
            // colId
            // 
            this.colId.Frozen = true;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            // 
            // colUser
            // 
            this.colUser.Frozen = true;
            this.colUser.HeaderText = "User";
            this.colUser.Name = "colUser";
            // 
            // colActivity
            // 
            this.colActivity.Frozen = true;
            this.colActivity.HeaderText = "Activity Type";
            this.colActivity.Name = "colActivity";
            // 
            // colDuration
            // 
            this.colDuration.HeaderText = "Duration";
            this.colDuration.Name = "colDuration";
            // 
            // colDistance
            // 
            this.colDistance.HeaderText = "DIstance";
            this.colDistance.Name = "colDistance";
            // 
            // colCalories
            // 
            this.colCalories.HeaderText = "Calories";
            this.colCalories.Name = "colCalories";
            // 
            // colSets
            // 
            this.colSets.HeaderText = "Sets";
            this.colSets.Name = "colSets";
            // 
            // colRepetitions
            // 
            this.colRepetitions.HeaderText = "Repetitions";
            this.colRepetitions.Name = "colRepetitions";
            // 
            // colPosesCompleted
            // 
            this.colPosesCompleted.HeaderText = "PosesCompleted";
            this.colPosesCompleted.Name = "colPosesCompleted";
            // 
            // colElevationGain
            // 
            this.colElevationGain.HeaderText = "ElevationGain";
            this.colElevationGain.Name = "colElevationGain";
            // 
            // colAcitivityDate
            // 
            this.colAcitivityDate.HeaderText = "Activity Date";
            this.colAcitivityDate.Name = "colAcitivityDate";
            // 
            // btnEdit
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.Green;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            this.btnEdit.DefaultCellStyle = dataGridViewCellStyle7;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.HeaderText = "Edit";
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Text = "Edit ";
            this.btnEdit.ToolTipText = "Edit";
            this.btnEdit.UseColumnTextForButtonValue = true;
            // 
            // btnDelete
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            this.btnDelete.DefaultCellStyle = dataGridViewCellStyle8;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.HeaderText = "Delete";
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Text = "Delete";
            this.btnDelete.ToolTipText = "Delete";
            this.btnDelete.UseColumnTextForButtonValue = true;
            // 
            // pnlData
            // 
            this.pnlData.BackColor = System.Drawing.Color.White;
            this.pnlData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlData.Controls.Add(this.btnClose);
            this.pnlData.Controls.Add(this.btnInsert);
            this.pnlData.Controls.Add(this.cboActivity);
            this.pnlData.Controls.Add(this.ddActivityDate);
            this.pnlData.Controls.Add(this.txtID);
            this.pnlData.Controls.Add(this.txtDuration);
            this.pnlData.Controls.Add(this.txtDistance);
            this.pnlData.Controls.Add(this.txtElevationGain);
            this.pnlData.Controls.Add(this.txtPosesCompletion);
            this.pnlData.Controls.Add(this.txtRepetitions);
            this.pnlData.Controls.Add(this.txtSets);
            this.pnlData.Controls.Add(this.txtCalories);
            this.pnlData.Controls.Add(this.lblCalories);
            this.pnlData.Controls.Add(this.lblActivityDate);
            this.pnlData.Controls.Add(this.lblElevationGain);
            this.pnlData.Controls.Add(this.lblPosesCompletion);
            this.pnlData.Controls.Add(this.lblRepetitions);
            this.pnlData.Controls.Add(this.lblSets);
            this.pnlData.Controls.Add(this.lblDuration);
            this.pnlData.Controls.Add(this.lblDistance);
            this.pnlData.Controls.Add(this.lblActivity);
            this.pnlData.Controls.Add(this.Label100);
            this.pnlData.Location = new System.Drawing.Point(360, 161);
            this.pnlData.Name = "pnlData";
            this.pnlData.Size = new System.Drawing.Size(581, 215);
            this.pnlData.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(298, 175);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnInsert
            // 
            this.btnInsert.Location = new System.Drawing.Point(203, 175);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(75, 23);
            this.btnInsert.TabIndex = 11;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // cboActivity
            // 
            this.cboActivity.FormattingEnabled = true;
            this.cboActivity.Items.AddRange(new object[] {
            "---Select---"});
            this.cboActivity.Location = new System.Drawing.Point(122, 59);
            this.cboActivity.Name = "cboActivity";
            this.cboActivity.Size = new System.Drawing.Size(121, 21);
            this.cboActivity.TabIndex = 10;
            this.cboActivity.SelectedIndexChanged += new System.EventHandler(this.cboActivity_SelectedIndexChanged);
            // 
            // ddActivityDate
            // 
            this.ddActivityDate.CustomFormat = "yyyy/MM/dd";
            this.ddActivityDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ddActivityDate.Location = new System.Drawing.Point(422, 134);
            this.ddActivityDate.Name = "ddActivityDate";
            this.ddActivityDate.Size = new System.Drawing.Size(100, 20);
            this.ddActivityDate.TabIndex = 8;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(122, 29);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(52, 20);
            this.txtID.TabIndex = 7;
            // 
            // txtDuration
            // 
            this.txtDuration.Location = new System.Drawing.Point(122, 83);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(100, 20);
            this.txtDuration.TabIndex = 4;
            // 
            // txtDistance
            // 
            this.txtDistance.Location = new System.Drawing.Point(122, 105);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(100, 20);
            this.txtDistance.TabIndex = 3;
            // 
            // txtElevationGain
            // 
            this.txtElevationGain.Location = new System.Drawing.Point(422, 112);
            this.txtElevationGain.Name = "txtElevationGain";
            this.txtElevationGain.Size = new System.Drawing.Size(100, 20);
            this.txtElevationGain.TabIndex = 2;
            // 
            // txtPosesCompletion
            // 
            this.txtPosesCompletion.Location = new System.Drawing.Point(422, 89);
            this.txtPosesCompletion.Name = "txtPosesCompletion";
            this.txtPosesCompletion.Size = new System.Drawing.Size(100, 20);
            this.txtPosesCompletion.TabIndex = 2;
            // 
            // txtRepetitions
            // 
            this.txtRepetitions.Location = new System.Drawing.Point(422, 69);
            this.txtRepetitions.Name = "txtRepetitions";
            this.txtRepetitions.Size = new System.Drawing.Size(100, 20);
            this.txtRepetitions.TabIndex = 2;
            // 
            // txtSets
            // 
            this.txtSets.Location = new System.Drawing.Point(422, 43);
            this.txtSets.Name = "txtSets";
            this.txtSets.Size = new System.Drawing.Size(100, 20);
            this.txtSets.TabIndex = 2;
            // 
            // txtCalories
            // 
            this.txtCalories.Location = new System.Drawing.Point(122, 128);
            this.txtCalories.Name = "txtCalories";
            this.txtCalories.Size = new System.Drawing.Size(100, 20);
            this.txtCalories.TabIndex = 2;
            // 
            // lblCalories
            // 
            this.lblCalories.Location = new System.Drawing.Point(16, 126);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(100, 23);
            this.lblCalories.TabIndex = 0;
            this.lblCalories.Text = "Calories";
            this.lblCalories.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActivityDate
            // 
            this.lblActivityDate.Location = new System.Drawing.Point(316, 132);
            this.lblActivityDate.Name = "lblActivityDate";
            this.lblActivityDate.Size = new System.Drawing.Size(100, 23);
            this.lblActivityDate.TabIndex = 0;
            this.lblActivityDate.Text = "Activity Date";
            this.lblActivityDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblElevationGain
            // 
            this.lblElevationGain.Location = new System.Drawing.Point(316, 109);
            this.lblElevationGain.Name = "lblElevationGain";
            this.lblElevationGain.Size = new System.Drawing.Size(100, 23);
            this.lblElevationGain.TabIndex = 0;
            this.lblElevationGain.Text = "Elevation Gain";
            this.lblElevationGain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPosesCompletion
            // 
            this.lblPosesCompletion.Location = new System.Drawing.Point(316, 86);
            this.lblPosesCompletion.Name = "lblPosesCompletion";
            this.lblPosesCompletion.Size = new System.Drawing.Size(100, 23);
            this.lblPosesCompletion.TabIndex = 0;
            this.lblPosesCompletion.Text = "Poses Completion";
            this.lblPosesCompletion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRepetitions
            // 
            this.lblRepetitions.Location = new System.Drawing.Point(316, 63);
            this.lblRepetitions.Name = "lblRepetitions";
            this.lblRepetitions.Size = new System.Drawing.Size(100, 23);
            this.lblRepetitions.TabIndex = 0;
            this.lblRepetitions.Text = "Repetitions";
            this.lblRepetitions.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSets
            // 
            this.lblSets.Location = new System.Drawing.Point(316, 40);
            this.lblSets.Name = "lblSets";
            this.lblSets.Size = new System.Drawing.Size(100, 23);
            this.lblSets.TabIndex = 0;
            this.lblSets.Text = "Sets";
            this.lblSets.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDuration
            // 
            this.lblDuration.Location = new System.Drawing.Point(16, 80);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(100, 23);
            this.lblDuration.TabIndex = 0;
            this.lblDuration.Text = "Duration";
            this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDistance
            // 
            this.lblDistance.Location = new System.Drawing.Point(16, 103);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(100, 23);
            this.lblDistance.TabIndex = 0;
            this.lblDistance.Text = "Distance";
            this.lblDistance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActivity
            // 
            this.lblActivity.Location = new System.Drawing.Point(16, 57);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(100, 23);
            this.lblActivity.TabIndex = 0;
            this.lblActivity.Text = "Activity Type";
            this.lblActivity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label100
            // 
            this.Label100.Location = new System.Drawing.Point(16, 29);
            this.Label100.Name = "Label100";
            this.Label100.Size = new System.Drawing.Size(100, 23);
            this.Label100.TabIndex = 0;
            this.Label100.Text = "ID";
            this.Label100.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnAddNew
            // 
            this.btnAddNew.BackColor = System.Drawing.Color.White;
            this.btnAddNew.Location = new System.Drawing.Point(49, 66);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(75, 23);
            this.btnAddNew.TabIndex = 4;
            this.btnAddNew.Text = "Add New";
            this.btnAddNew.UseVisualStyleBackColor = false;
            this.btnAddNew.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(130, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(177, 69);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(624, 20);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.textSearch_TextChanged);
            // 
            // pnlActivities
            // 
            this.pnlActivities.BackgroundImage = global::_1001312_Marjan_FitnessTracker.Properties.Resources.Doodles;
            this.pnlActivities.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActivities.Controls.Add(this.lblTitle);
            this.pnlActivities.Controls.Add(this.txtSearch);
            this.pnlActivities.Controls.Add(this.label1);
            this.pnlActivities.Controls.Add(this.pnlData);
            this.pnlActivities.Controls.Add(this.btnAddNew);
            this.pnlActivities.Controls.Add(this.gv);
            this.pnlActivities.Location = new System.Drawing.Point(0, -1);
            this.pnlActivities.Name = "pnlActivities";
            this.pnlActivities.Size = new System.Drawing.Size(1224, 424);
            this.pnlActivities.TabIndex = 7;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(19)))), ((int)(((byte)(64)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1222, 47);
            this.lblTitle.TabIndex = 7;
            this.lblTitle.Text = "Activities Information";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmActivities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1225, 490);
            this.Controls.Add(this.pnlActivities);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmActivities";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmActivities";
            this.Load += new System.EventHandler(this.frmActivities_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gv)).EndInit();
            this.pnlData.ResumeLayout(false);
            this.pnlData.PerformLayout();
            this.pnlActivities.ResumeLayout(false);
            this.pnlActivities.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView gv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDistance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCalories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRepetitions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPosesCompleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colElevationGain;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcitivityDate;
        private System.Windows.Forms.DataGridViewButtonColumn btnEdit;
        private System.Windows.Forms.DataGridViewButtonColumn btnDelete;
        private System.Windows.Forms.Panel pnlData;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.TextBox txtRepetitions;
        private System.Windows.Forms.TextBox txtSets;
        private System.Windows.Forms.TextBox txtCalories;
        private System.Windows.Forms.Label lblCalories;
        private System.Windows.Forms.Label lblActivityDate;
        private System.Windows.Forms.Label lblElevationGain;
        private System.Windows.Forms.Label lblPosesCompletion;
        private System.Windows.Forms.Label lblRepetitions;
        private System.Windows.Forms.Label lblSets;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.Label Label100;
        private System.Windows.Forms.ComboBox cboActivity;
        private System.Windows.Forms.DateTimePicker ddActivityDate;
        private System.Windows.Forms.TextBox txtPosesCompletion;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.TextBox txtElevationGain;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel pnlActivities;
        private System.Windows.Forms.Label lblTitle;
    }
}