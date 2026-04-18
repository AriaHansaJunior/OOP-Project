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
    public partial class FormCredit : Form
    {
        FormListMode form;
        Sound sound = new Sound();

        public FormCredit()
        {
            InitializeComponent();
        }

        private void FormCredit_Load(object sender, EventArgs e)
        {
            sound.PlaySound("play");
            form = (FormListMode)this.Owner;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            this.Close();
        }
    }
}
