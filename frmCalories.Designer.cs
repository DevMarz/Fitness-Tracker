
namespace _1001312_Marjan_FitnessTracker
{
    partial class frmCalories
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
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.cboActivity = new System.Windows.Forms.ComboBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblMetric1 = new System.Windows.Forms.Label();
            this.lblAcitivity = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.grpCalories = new System.Windows.Forms.GroupBox();
            this.lblCalories = new System.Windows.Forms.Label();
            this.txtKg = new System.Windows.Forms.TextBox();
            this.txtmin = new System.Windows.Forms.TextBox();
            this.txthr = new System.Windows.Forms.TextBox();
            this.txtMinute = new System.Windows.Forms.TextBox();
            this.txtHour = new System.Windows.Forms.TextBox();
            this.lblRecord = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.grpCalories.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(35, 184);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(79, 29);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtWeight
            // 
            this.txtWeight.BackColor = System.Drawing.Color.White;
            this.txtWeight.Location = new System.Drawing.Point(127, 39);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(100, 20);
            this.txtWeight.TabIndex = 5;
            // 
            // cboActivity
            // 
            this.cboActivity.BackColor = System.Drawing.Color.White;
            this.cboActivity.FormattingEnabled = true;
            this.cboActivity.Location = new System.Drawing.Point(127, 81);
            this.cboActivity.Name = "cboActivity";
            this.cboActivity.Size = new System.Drawing.Size(121, 21);
            this.cboActivity.TabIndex = 4;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(84, 127);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(30, 13);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "Time";
            // 
            // lblMetric1
            // 
            this.lblMetric1.AutoSize = true;
            this.lblMetric1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric1.Location = new System.Drawing.Point(23, 46);
            this.lblMetric1.Name = "lblMetric1";
            this.lblMetric1.Size = new System.Drawing.Size(91, 13);
            this.lblMetric1.TabIndex = 1;
            this.lblMetric1.Text = "Enter Weight (Kg)";
            // 
            // lblAcitivity
            // 
            this.lblAcitivity.AutoSize = true;
            this.lblAcitivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcitivity.Location = new System.Drawing.Point(18, 84);
            this.lblAcitivity.Name = "lblAcitivity";
            this.lblAcitivity.Size = new System.Drawing.Size(96, 13);
            this.lblAcitivity.TabIndex = 0;
            this.lblAcitivity.Text = "Enter Acitvity Type";
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = global::_1001312_Marjan_FitnessTracker.Properties.Resources.Doodles;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.grpCalories);
            this.panel2.Controls.Add(this.lblRecord);
            this.panel2.Location = new System.Drawing.Point(0, -5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(418, 328);
            this.panel2.TabIndex = 1;
            // 
            // grpCalories
            // 
            this.grpCalories.BackColor = System.Drawing.Color.White;
            this.grpCalories.Controls.Add(this.lblCalories);
            this.grpCalories.Controls.Add(this.txtKg);
            this.grpCalories.Controls.Add(this.txtmin);
            this.grpCalories.Controls.Add(this.txthr);
            this.grpCalories.Controls.Add(this.txtMinute);
            this.grpCalories.Controls.Add(this.btnCalculate);
            this.grpCalories.Controls.Add(this.txtHour);
            this.grpCalories.Controls.Add(this.txtWeight);
            this.grpCalories.Controls.Add(this.lblAcitivity);
            this.grpCalories.Controls.Add(this.lblMetric1);
            this.grpCalories.Controls.Add(this.cboActivity);
            this.grpCalories.Controls.Add(this.lblTime);
            this.grpCalories.Location = new System.Drawing.Point(11, 62);
            this.grpCalories.Name = "grpCalories";
            this.grpCalories.Size = new System.Drawing.Size(395, 247);
            this.grpCalories.TabIndex = 2;
            this.grpCalories.TabStop = false;
            this.grpCalories.Text = "Calories Calculation";
            // 
            // lblCalories
            // 
            this.lblCalories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCalories.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalories.Location = new System.Drawing.Point(292, 16);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(97, 21);
            this.lblCalories.TabIndex = 13;
            this.lblCalories.Text = "Calories: NaN";
            this.lblCalories.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtKg
            // 
            this.txtKg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtKg.Location = new System.Drawing.Point(233, 42);
            this.txtKg.Name = "txtKg";
            this.txtKg.Size = new System.Drawing.Size(26, 13);
            this.txtKg.TabIndex = 12;
            this.txtKg.Text = "kg.";
            // 
            // txtmin
            // 
            this.txtmin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtmin.Location = new System.Drawing.Point(330, 125);
            this.txtmin.Name = "txtmin";
            this.txtmin.Size = new System.Drawing.Size(26, 13);
            this.txtmin.TabIndex = 11;
            this.txtmin.Text = "min.";
            // 
            // txthr
            // 
            this.txthr.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txthr.Location = new System.Drawing.Point(212, 125);
            this.txthr.Name = "txthr";
            this.txthr.Size = new System.Drawing.Size(26, 13);
            this.txthr.TabIndex = 10;
            this.txthr.Text = "hr.";
            // 
            // txtMinute
            // 
            this.txtMinute.BackColor = System.Drawing.Color.White;
            this.txtMinute.Location = new System.Drawing.Point(245, 120);
            this.txtMinute.Name = "txtMinute";
            this.txtMinute.Size = new System.Drawing.Size(79, 20);
            this.txtMinute.TabIndex = 9;
            // 
            // txtHour
            // 
            this.txtHour.BackColor = System.Drawing.Color.White;
            this.txtHour.Location = new System.Drawing.Point(127, 120);
            this.txtHour.Name = "txtHour";
            this.txtHour.Size = new System.Drawing.Size(79, 20);
            this.txtHour.TabIndex = 6;
            // 
            // lblRecord
            // 
            this.lblRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(19)))), ((int)(((byte)(64)))));
            this.lblRecord.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecord.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblRecord.Location = new System.Drawing.Point(0, 0);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(416, 47);
            this.lblRecord.TabIndex = 16;
            this.lblRecord.Text = "Calories";
            this.lblRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(418, 324);
            this.Controls.Add(this.panel2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRecord";
            this.Text = "frmCalories";
            this.Load += new System.EventHandler(this.frmCalories_Load);
            this.panel2.ResumeLayout(false);
            this.grpCalories.ResumeLayout(false);
            this.grpCalories.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblMetric1;
        private System.Windows.Forms.Label lblAcitivity;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.ComboBox cboActivity;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.GroupBox grpCalories;
        private System.Windows.Forms.TextBox txtKg;
        private System.Windows.Forms.TextBox txtmin;
        private System.Windows.Forms.TextBox txthr;
        private System.Windows.Forms.TextBox txtMinute;
        private System.Windows.Forms.TextBox txtHour;
        private System.Windows.Forms.Label lblCalories;
    }
}