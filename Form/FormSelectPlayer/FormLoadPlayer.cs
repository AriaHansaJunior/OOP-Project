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

namespace CoMelFoodWars
{
    public partial class FormLoadPlayer : Form
    {
        FormStart formMain;
        Players player;
        Sound sound = new Sound();
        public FormLoadPlayer()
        {
            InitializeComponent();
        }

        private void FormLoadPlayer_Load(object sender, EventArgs e)
        {
            sound.PlaySound("play");
            formMain = (FormStart)this.Owner;
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string fileName = name + ".dat";

            if (File.Exists(fileName))
            {
                ReadFromFile(fileName);
                MessageBox.Show("Load the game file for Player with the username " + textBoxName.Text);
            }
            else
            {
                Time time = new Time(0, 0, 0);
                player = new Players(textBoxName.Text, 0, Properties.Resources.player, time);
                SaveToFile(fileName);
                MessageBox.Show("Create a new Player with the username " + textBoxName.Text);
            }
            sound.StopBGM();
            FormListMode form = new FormListMode(name);
            form.Owner = this;
            form.ShowDialog();
        }

        #region LOAD DATA
        private void SaveToFile(string fileName)
        {
            FileStream file = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(file, player);
            file.Close();
        }
        private void ReadFromFile(string fileName)
        {
            FileStream file = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            BinaryFormatter formatter = new BinaryFormatter();
            player = (Players)formatter.Deserialize(file);
            file.Close();
        }
        #endregion
    }
}
