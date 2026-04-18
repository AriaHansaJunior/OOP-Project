using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoMelFoodWars
{
    public partial class FormListMode : Form
    {
        FormLoadPlayer form;
        private string name;
        Sound sound = new Sound();
        public FormListMode(string name)
        {
            InitializeComponent();
            this.name = name;
        }
        private void FormListMode_Load(object sender, EventArgs e)
        {
            sound.PlaySound("play");
            form = (FormLoadPlayer)this.Owner;
        }
        private void buttonCareer_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            FormStageTest form = new FormStageTest(name);
            form.Owner = this;
            form.ShowDialog();
        }

        private void buttonCredit_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            FormCredit form = new FormCredit();
            form.Owner = this;
            form.ShowDialog();
        }
        private void buttonSettings_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            FormSettings form = new FormSettings();
            form.Owner = this;
            form.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            this.Close();
        }
    }
}
