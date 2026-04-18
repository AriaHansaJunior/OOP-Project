namespace CoMelFoodWars
{
    partial class FormListMode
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
            this.panelButtonMenu = new System.Windows.Forms.Panel();
            this.buttonCredit = new System.Windows.Forms.Button();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonCareer = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.panelButtonMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelButtonMenu
            // 
            this.panelButtonMenu.BackColor = System.Drawing.Color.Transparent;
            this.panelButtonMenu.Controls.Add(this.buttonCredit);
            this.panelButtonMenu.Controls.Add(this.buttonSettings);
            this.panelButtonMenu.Controls.Add(this.buttonCareer);
            this.panelButtonMenu.Controls.Add(this.buttonExit);
            this.panelButtonMenu.Location = new System.Drawing.Point(33, 12);
            this.panelButtonMenu.Name = "panelButtonMenu";
            this.panelButtonMenu.Size = new System.Drawing.Size(710, 397);
            this.panelButtonMenu.TabIndex = 4;
            // 
            // buttonCredit
            // 
            this.buttonCredit.BackColor = System.Drawing.Color.Transparent;
            this.buttonCredit.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonCredit.Location = new System.Drawing.Point(200, 209);
            this.buttonCredit.Name = "buttonCredit";
            this.buttonCredit.Size = new System.Drawing.Size(310, 62);
            this.buttonCredit.TabIndex = 0;
            this.buttonCredit.Text = "Credit";
            this.buttonCredit.UseVisualStyleBackColor = false;
            this.buttonCredit.Click += new System.EventHandler(this.buttonCredit_Click);
            // 
            // buttonSettings
            // 
            this.buttonSettings.BackColor = System.Drawing.Color.Transparent;
            this.buttonSettings.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonSettings.Location = new System.Drawing.Point(200, 118);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new System.Drawing.Size(310, 62);
            this.buttonSettings.TabIndex = 0;
            this.buttonSettings.Text = "Settings";
            this.buttonSettings.UseVisualStyleBackColor = false;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            // 
            // buttonCareer
            // 
            this.buttonCareer.BackColor = System.Drawing.Color.Transparent;
            this.buttonCareer.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonCareer.Location = new System.Drawing.Point(200, 27);
            this.buttonCareer.Name = "buttonCareer";
            this.buttonCareer.Size = new System.Drawing.Size(310, 62);
            this.buttonCareer.TabIndex = 0;
            this.buttonCareer.Text = "Career";
            this.buttonCareer.UseVisualStyleBackColor = false;
            this.buttonCareer.Click += new System.EventHandler(this.buttonCareer_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.Transparent;
            this.buttonExit.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonExit.Location = new System.Drawing.Point(200, 295);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(310, 62);
            this.buttonExit.TabIndex = 0;
            this.buttonExit.Text = "Exit to Main Menu";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // FormListMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(776, 421);
            this.Controls.Add(this.panelButtonMenu);
            this.Name = "FormListMode";
            this.Text = "List Menu";
            this.Load += new System.EventHandler(this.FormListMode_Load);
            this.panelButtonMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelButtonMenu;
        private System.Windows.Forms.Button buttonCredit;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonCareer;
    }
}