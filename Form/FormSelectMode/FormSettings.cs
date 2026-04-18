using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib; //so it could use mp3

namespace CoMelFoodWars
{
    public partial class FormSettings : Form
    {
        Sound sound = new Sound();

        public FormSettings()
        {
            InitializeComponent();
        }

        private void FormSettings_Load(object sender, EventArgs e)
        {
            numericUpDownBGM.Value = sound.BGMVolume();
            numericUpDownSFX.Value = sound.SFXVolume();

            //set progress bar when load
            progressBarBGM.Value = (int)numericUpDownBGM.Value;
            progressBarSFX.Value = (int)numericUpDownSFX.Value;

        }

        private void numericUpDownBGM_ValueChanged(object sender, EventArgs e)
        {
            sound.StopBGM();
            sound.AdjustBGM((int)numericUpDownBGM.Value);
            progressBarBGM.Value = (int)numericUpDownBGM.Value;
            sound.PlaySound("play");
        }

        private void numericUpDownSFX_ValueChanged(object sender, EventArgs e)
        {
            sound.StopSFX();
            sound.AdjustSFX((int)numericUpDownSFX.Value);
            progressBarSFX.Value = (int)numericUpDownSFX.Value;
        }
    }
}
