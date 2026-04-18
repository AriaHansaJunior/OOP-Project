namespace CoMelFoodWars
{
    partial class FormSettings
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
            this.labelBGM = new System.Windows.Forms.Label();
            this.panelSound = new System.Windows.Forms.Panel();
            this.numericUpDownSFX = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownBGM = new System.Windows.Forms.NumericUpDown();
            this.progressBarSFX = new System.Windows.Forms.ProgressBar();
            this.labelSFX = new System.Windows.Forms.Label();
            this.progressBarBGM = new System.Windows.Forms.ProgressBar();
            this.panelSound.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSFX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBGM)).BeginInit();
            this.SuspendLayout();
            // 
            // labelBGM
            // 
            this.labelBGM.BackColor = System.Drawing.Color.White;
            this.labelBGM.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBGM.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelBGM.Location = new System.Drawing.Point(79, 15);
            this.labelBGM.Name = "labelBGM";
            this.labelBGM.Size = new System.Drawing.Size(563, 62);
            this.labelBGM.TabIndex = 1;
            this.labelBGM.Text = "BGM";
            this.labelBGM.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSound
            // 
            this.panelSound.BackColor = System.Drawing.Color.Transparent;
            this.panelSound.Controls.Add(this.numericUpDownSFX);
            this.panelSound.Controls.Add(this.numericUpDownBGM);
            this.panelSound.Controls.Add(this.progressBarSFX);
            this.panelSound.Controls.Add(this.labelSFX);
            this.panelSound.Controls.Add(this.progressBarBGM);
            this.panelSound.Controls.Add(this.labelBGM);
            this.panelSound.Location = new System.Drawing.Point(28, 103);
            this.panelSound.Name = "panelSound";
            this.panelSound.Size = new System.Drawing.Size(721, 215);
            this.panelSound.TabIndex = 2;
            // 
            // numericUpDownSFX
            // 
            this.numericUpDownSFX.Location = new System.Drawing.Point(576, 159);
            this.numericUpDownSFX.Name = "numericUpDownSFX";
            this.numericUpDownSFX.Size = new System.Drawing.Size(58, 20);
            this.numericUpDownSFX.TabIndex = 3;
            this.numericUpDownSFX.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDownSFX.ValueChanged += new System.EventHandler(this.numericUpDownSFX_ValueChanged);
            // 
            // numericUpDownBGM
            // 
            this.numericUpDownBGM.Location = new System.Drawing.Point(576, 36);
            this.numericUpDownBGM.Name = "numericUpDownBGM";
            this.numericUpDownBGM.Size = new System.Drawing.Size(58, 20);
            this.numericUpDownBGM.TabIndex = 3;
            this.numericUpDownBGM.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDownBGM.ValueChanged += new System.EventHandler(this.numericUpDownBGM_ValueChanged);
            // 
            // progressBarSFX
            // 
            this.progressBarSFX.ForeColor = System.Drawing.Color.Black;
            this.progressBarSFX.Location = new System.Drawing.Point(155, 158);
            this.progressBarSFX.Name = "progressBarSFX";
            this.progressBarSFX.Size = new System.Drawing.Size(411, 23);
            this.progressBarSFX.TabIndex = 2;
            // 
            // labelSFX
            // 
            this.labelSFX.BackColor = System.Drawing.Color.White;
            this.labelSFX.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSFX.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelSFX.Location = new System.Drawing.Point(79, 138);
            this.labelSFX.Name = "labelSFX";
            this.labelSFX.Size = new System.Drawing.Size(563, 62);
            this.labelSFX.TabIndex = 1;
            this.labelSFX.Text = "SFX";
            this.labelSFX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBarBGM
            // 
            this.progressBarBGM.ForeColor = System.Drawing.Color.Black;
            this.progressBarBGM.Location = new System.Drawing.Point(155, 35);
            this.progressBarBGM.Name = "progressBarBGM";
            this.progressBarBGM.Size = new System.Drawing.Size(411, 23);
            this.progressBarBGM.TabIndex = 2;
            // 
            // FormSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(776, 421);
            this.Controls.Add(this.panelSound);
            this.Name = "FormSettings";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.FormSettings_Load);
            this.panelSound.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSFX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBGM)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelBGM;
        private System.Windows.Forms.Panel panelSound;
        private System.Windows.Forms.NumericUpDown numericUpDownSFX;
        private System.Windows.Forms.NumericUpDown numericUpDownBGM;
        private System.Windows.Forms.ProgressBar progressBarSFX;
        private System.Windows.Forms.Label labelSFX;
        private System.Windows.Forms.ProgressBar progressBarBGM;
    }
}