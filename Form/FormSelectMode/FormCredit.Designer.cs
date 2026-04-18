namespace CoMelFoodWars
{
    partial class FormCredit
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
            this.listBoxCredit = new System.Windows.Forms.ListBox();
            this.buttonBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxCredit
            // 
            this.listBoxCredit.BackColor = System.Drawing.Color.White;
            this.listBoxCredit.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.listBoxCredit.FormattingEnabled = true;
            this.listBoxCredit.ItemHeight = 29;
            this.listBoxCredit.Items.AddRange(new object[] {
            "CoMel - Kelompok 33",
            "",
            "Kevin Margason Winata - 160423014",
            "Aria Hansa Junior - 160423037",
            "Ma Patrick Javier Joelle - 160423063"});
            this.listBoxCredit.Location = new System.Drawing.Point(21, 20);
            this.listBoxCredit.Name = "listBoxCredit";
            this.listBoxCredit.Size = new System.Drawing.Size(734, 294);
            this.listBoxCredit.TabIndex = 0;
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.Transparent;
            this.buttonBack.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonBack.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonBack.Location = new System.Drawing.Point(268, 333);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(240, 62);
            this.buttonBack.TabIndex = 1;
            this.buttonBack.Text = "Back";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // FormCredit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(776, 421);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.listBoxCredit);
            this.Name = "FormCredit";
            this.Text = "Credits";
            this.Load += new System.EventHandler(this.FormCredit_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxCredit;
        private System.Windows.Forms.Button buttonBack;
    }
}