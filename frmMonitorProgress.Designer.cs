
namespace _1001312_Marjan_FitnessTracker
{
    partial class frmMonitorProgress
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
            this.pnlMonitorProgress = new System.Windows.Forms.Panel();
            this.pnlInside = new System.Windows.Forms.Panel();
            this.btnMonitor = new System.Windows.Forms.Button();
            this.txtSetGoal = new System.Windows.Forms.TextBox();
            this.lblBurn = new System.Windows.Forms.Label();
            this.txtBurn = new System.Windows.Forms.TextBox();
            this.lblSetGoal = new System.Windows.Forms.Label();
            this.lblMonitorProgress = new System.Windows.Forms.Label();
            this.pnlMonitorProgress.SuspendLayout();
            this.pnlInside.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMonitorProgress
            // 
            this.pnlMonitorProgress.BackgroundImage = global::_1001312_Marjan_FitnessTracker.Properties.Resources.Doodles;
            this.pnlMonitorProgress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMonitorProgress.Controls.Add(this.pnlInside);
            this.pnlMonitorProgress.Controls.Add(this.lblMonitorProgress);
            this.pnlMonitorProgress.Location = new System.Drawing.Point(0, 1);
            this.pnlMonitorProgress.Name = "pnlMonitorProgress";
            this.pnlMonitorProgress.Size = new System.Drawing.Size(387, 450);
            this.pnlMonitorProgress.TabIndex = 0;
            // 
            // pnlInside
            // 
            this.pnlInside.BackColor = System.Drawing.Color.White;
            this.pnlInside.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInside.Controls.Add(this.btnMonitor);
            this.pnlInside.Controls.Add(this.txtSetGoal);
            this.pnlInside.Controls.Add(this.lblBurn);
            this.pnlInside.Controls.Add(this.txtBurn);
            this.pnlInside.Controls.Add(this.lblSetGoal);
            this.pnlInside.Location = new System.Drawing.Point(24, 67);
            this.pnlInside.Name = "pnlInside";
            this.pnlInside.Size = new System.Drawing.Size(335, 361);
            this.pnlInside.TabIndex = 9;
            // 
            // btnMonitor
            // 
            this.btnMonitor.AutoSize = true;
            this.btnMonitor.BackColor = System.Drawing.SystemColors.Control;
            this.btnMonitor.Location = new System.Drawing.Point(116, 187);
            this.btnMonitor.Name = "btnMonitor";
            this.btnMonitor.Size = new System.Drawing.Size(85, 36);
            this.btnMonitor.TabIndex = 12;
            this.btnMonitor.Text = "Monitor";
            this.btnMonitor.UseVisualStyleBackColor = false;
            this.btnMonitor.Click += new System.EventHandler(this.btnMonitor_Click);
            // 
            // txtSetGoal
            // 
            this.txtSetGoal.Location = new System.Drawing.Point(151, 93);
            this.txtSetGoal.Name = "txtSetGoal";
            this.txtSetGoal.Size = new System.Drawing.Size(100, 20);
            this.txtSetGoal.TabIndex = 11;
            // 
            // lblBurn
            // 
            this.lblBurn.AutoSize = true;
            this.lblBurn.BackColor = System.Drawing.Color.White;
            this.lblBurn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBurn.Location = new System.Drawing.Point(96, 130);
            this.lblBurn.Name = "lblBurn";
            this.lblBurn.Size = new System.Drawing.Size(33, 15);
            this.lblBurn.TabIndex = 10;
            this.lblBurn.Text = "Burn";
            // 
            // txtBurn
            // 
            this.txtBurn.Location = new System.Drawing.Point(151, 126);
            this.txtBurn.Name = "txtBurn";
            this.txtBurn.Size = new System.Drawing.Size(100, 20);
            this.txtBurn.TabIndex = 11;
            // 
            // lblSetGoal
            // 
            this.lblSetGoal.AutoSize = true;
            this.lblSetGoal.BackColor = System.Drawing.Color.White;
            this.lblSetGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSetGoal.ForeColor = System.Drawing.Color.Black;
            this.lblSetGoal.Location = new System.Drawing.Point(71, 97);
            this.lblSetGoal.Name = "lblSetGoal";
            this.lblSetGoal.Size = new System.Drawing.Size(54, 15);
            this.lblSetGoal.TabIndex = 9;
            this.lblSetGoal.Text = "Set Goal";
            // 
            // lblMonitorProgress
            // 
            this.lblMonitorProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(19)))), ((int)(((byte)(64)))));
            this.lblMonitorProgress.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMonitorProgress.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonitorProgress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblMonitorProgress.Location = new System.Drawing.Point(0, 0);
            this.lblMonitorProgress.Name = "lblMonitorProgress";
            this.lblMonitorProgress.Size = new System.Drawing.Size(385, 47);
            this.lblMonitorProgress.TabIndex = 8;
            this.lblMonitorProgress.Text = "Monitor Progress";
            this.lblMonitorProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMonitorProgress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(388, 451);
            this.Controls.Add(this.pnlMonitorProgress);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMonitorProgress";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMonitorProgress.cs";
            this.Load += new System.EventHandler(this.frmMonitorProgresscs_Load);
            this.pnlMonitorProgress.ResumeLayout(false);
            this.pnlInside.ResumeLayout(false);
            this.pnlInside.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMonitorProgress;
        private System.Windows.Forms.Button btnMonitor;
        private System.Windows.Forms.TextBox txtBurn;
        private System.Windows.Forms.TextBox txtSetGoal;
        private System.Windows.Forms.Label lblBurn;
        private System.Windows.Forms.Label lblSetGoal;
        private System.Windows.Forms.Label lblMonitorProgress;
        private System.Windows.Forms.Panel pnlInside;
    }
}