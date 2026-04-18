namespace CoMelFoodWars
{
    partial class FormStart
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
            this.labelMessage = new System.Windows.Forms.Label();
            this.panelButtonMenu = new System.Windows.Forms.Panel();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonLoadGame = new System.Windows.Forms.Button();
            this.panelButtonMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelMessage
            // 
            this.labelMessage.BackColor = System.Drawing.Color.White;
            this.labelMessage.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMessage.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelMessage.Location = new System.Drawing.Point(-8, 364);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(792, 33);
            this.labelMessage.TabIndex = 0;
            this.labelMessage.Text = "labelMessage";
            this.labelMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelButtonMenu
            // 
            this.panelButtonMenu.BackColor = System.Drawing.Color.Transparent;
            this.panelButtonMenu.Controls.Add(this.buttonExit);
            this.panelButtonMenu.Controls.Add(this.buttonLoadGame);
            this.panelButtonMenu.Location = new System.Drawing.Point(188, 46);
            this.panelButtonMenu.Name = "panelButtonMenu";
            this.panelButtonMenu.Size = new System.Drawing.Size(399, 255);
            this.panelButtonMenu.TabIndex = 1;
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.Transparent;
            this.buttonExit.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonExit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonExit.Location = new System.Drawing.Point(20, 136);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(358, 62);
            this.buttonExit.TabIndex = 0;
            this.buttonExit.Text = "Exit Game";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonLoadGame
            // 
            this.buttonLoadGame.BackColor = System.Drawing.Color.Transparent;
            this.buttonLoadGame.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonLoadGame.Location = new System.Drawing.Point(20, 46);
            this.buttonLoadGame.Name = "buttonLoadGame";
            this.buttonLoadGame.Size = new System.Drawing.Size(358, 62);
            this.buttonLoadGame.TabIndex = 0;
            this.buttonLoadGame.Text = "Play Game";
            this.buttonLoadGame.UseVisualStyleBackColor = false;
            this.buttonLoadGame.Click += new System.EventHandler(this.buttonLoadGame_Click);
            // 
            // FormStart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(776, 421);
            this.Controls.Add(this.panelButtonMenu);
            this.Controls.Add(this.labelMessage);
            this.Name = "FormStart";
            this.Text = "Food Wars";
            this.Load += new System.EventHandler(this.FormStart_Load);
            this.Click += new System.EventHandler(this.FormStart_Click);
            this.panelButtonMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Panel panelButtonMenu;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonLoadGame;
    }
}