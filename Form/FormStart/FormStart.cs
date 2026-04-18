using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace CoMelFoodWars
{
    public partial class FormStart : Form
    {
        Sound sound = new Sound();
        public FormStart()
        {
            InitializeComponent();
        }

        private void FormStart_Load(object sender, EventArgs e)
        {
            sound.PlaySound("play");
            //default for welcome
            BackgroundImage = Properties.Resources.background;
            labelMessage.Text = "CLICK ANYWHERE TO CONTINUE";

            //disable panel button
            panelButtonMenu.Visible = false;
        }

        private void FormStart_Click(object sender, EventArgs e)
        {
            //after user click the screen
            //disable welcome
            labelMessage.Visible = false;
            BackgroundImage = null;

            //enable panel button
            panelButtonMenu.Visible = true;
        }

        private void buttonLoadGame_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            FormLoadPlayer form = new FormLoadPlayer();
            form.Owner = this;
            form.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
