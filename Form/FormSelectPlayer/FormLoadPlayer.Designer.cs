namespace CoMelFoodWars
{
    partial class FormLoadPlayer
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
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelInsert = new System.Windows.Forms.Label();
            this.buttonSubmit = new System.Windows.Forms.Button();
            this.panelInput = new System.Windows.Forms.Panel();
            this.panelInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxName
            // 
            this.textBoxName.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.textBoxName.Location = new System.Drawing.Point(85, 151);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(467, 33);
            this.textBoxName.TabIndex = 0;
            // 
            // labelInsert
            // 
            this.labelInsert.AutoSize = true;
            this.labelInsert.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.labelInsert.Location = new System.Drawing.Point(175, 99);
            this.labelInsert.Name = "labelInsert";
            this.labelInsert.Size = new System.Drawing.Size(286, 29);
            this.labelInsert.TabIndex = 1;
            this.labelInsert.Text = "Input your Player Name";
            // 
            // buttonSubmit
            // 
            this.buttonSubmit.Font = new System.Drawing.Font("Montserrat Black", 15.75F, System.Drawing.FontStyle.Bold);
            this.buttonSubmit.Location = new System.Drawing.Point(231, 204);
            this.buttonSubmit.Name = "buttonSubmit";
            this.buttonSubmit.Size = new System.Drawing.Size(174, 58);
            this.buttonSubmit.TabIndex = 2;
            this.buttonSubmit.Text = "Enter";
            this.buttonSubmit.UseVisualStyleBackColor = true;
            this.buttonSubmit.Click += new System.EventHandler(this.buttonSubmit_Click);
            // 
            // panelInput
            // 
            this.panelInput.Controls.Add(this.labelInsert);
            this.panelInput.Controls.Add(this.buttonSubmit);
            this.panelInput.Controls.Add(this.textBoxName);
            this.panelInput.Location = new System.Drawing.Point(70, 43);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(637, 335);
            this.panelInput.TabIndex = 3;
            // 
            // FormLoadPlayer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(776, 421);
            this.Controls.Add(this.panelInput);
            this.Name = "FormLoadPlayer";
            this.Text = "Player Data";
            this.Load += new System.EventHandler(this.FormLoadPlayer_Load);
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelInsert;
        private System.Windows.Forms.Button buttonSubmit;
        private System.Windows.Forms.Panel panelInput;
    }
}