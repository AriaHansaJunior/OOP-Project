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
using WMPLib; //agar bisa play mp3

namespace CoMelFoodWars
{
    public partial class FormStageTest : Form
    {
        FormListMode form;

        Players player1;
        Time time;
        Customers customer1;
        //dialog customer
        int lamaDialog = 0;
        //check urutan food
        int selectedFoodIng = 0;
        //delay antar customer
        int detikOrderDone = 0;
        int jumCust;
        //previous data declare
        int previousIncome = 0;
        Time previousTime = new Time(0, 0, 0);

        //simpan item di stall
        List<Items> listItems = new List<Items>();
        Items item;

        Sound sound = new Sound();

        #region SAVE DATA  
        string name;
        string fileName;
        private void SaveToFile(string fileName)
        {
            FileStream file = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(file, player1);
            file.Close();
        }
        private void ReadFromFile(string fileName)
        {
            if (File.Exists(fileName))
            {
                FileStream file = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                BinaryFormatter formatter = new BinaryFormatter();
                player1 = (Players)formatter.Deserialize(file);
                file.Close();
            }
        }
        #endregion
        public FormStageTest(string name)
        {
            InitializeComponent();
            this.fileName = name + ".dat";
            this.name = name;
        }

        private void FormStage1_Load(object sender, EventArgs e)
        {
            ReadFromFile(fileName);

            //first load
            BackgroundImage = Properties.Resources.background;
            BackgroundImageLayout = ImageLayout.Stretch;
            panelFoodStall.Visible = false;
            panelOrder.Visible = false;
            panelPlayer.Visible = false;
            panelTime.Visible = false;
            pictureBoxCust.Visible = false;

            //set time
            timerGame.Interval = 1000;
            //delay customer
            timerDone.Interval = 1000;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sound.StopBGM();
            sound.StopSFX();
            this.Close();
            sound.PlaySound("play");
        }

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //jumlah customer
            jumCust = 5;

            //remove load
            BackgroundImage = null;

            //load ui new game
            panelFoodStall.Visible = true;
            panelOrder.Visible = true;
            panelPlayer.Visible = true;
            panelTime.Visible = true;
            pictureBoxCust.Visible = true;

            pictureBoxOrder.Image = null;
            pictureBoxTray.Image = null;
            pictureBoxServe.Image = null;

            //ciptakan time
            time = new Time(0, 1, 0);

            //start game
            timerGame.Start();

            //display time
            labelTime.Text = time.Display();

            CreatePlayer();

            SetStall();
            CreateCustomer();
            CreateOrder();

            //display remaining cust
            labelCust.Text = "Remaining Customer: " + jumCust.ToString();

            sound.PlaySound("play");
        }

        #region PLAYER
        private void CreatePlayer()
        {
            player1 = new Players(name, previousIncome, Properties.Resources.player, previousTime);
            ReadFromFile(fileName);

            //display data
            labelPlayer.Text = player1.Display();
            //display pict player
            pictureBoxPlayer.Image = player1.Picture;

            //reset income and time
            player1.Income = 0;
        }
        #endregion

        #region CUSTOMER
        private void CreateCustomer()
        {
            Random bilRandom = new Random();
            //0-male; 1-female; 2-boy
            int hasilBilRandom;
            //cek stok merch
            if (((Merchandise)listItems[9]).Stock > 0 && ((Merchandise)listItems[10]).Stock > 0)
            {
                hasilBilRandom = bilRandom.Next(0, 3);
            }
            else
            {
                hasilBilRandom = bilRandom.Next(0, 2);
            }

            if (hasilBilRandom == 0)
            {
                customer1 = new Customers("David", Properties.Resources.david, "male", null);
            }
            else if (hasilBilRandom == 1)
            {
                customer1 = new Customers("Anna", Properties.Resources.anna, "female", null);
            }
            else if (hasilBilRandom == 2)
            {
                customer1 = new Customers("Bryan", Properties.Resources.bryan, "boy", null);
            }

            //display gambar
            pictureBoxCust.Image = customer1.Picture;

            //display dialog
            labelDialog.Visible = true;
            labelDialog.Text = customer1.Display();

            //hide pict box order
            pictureBoxOrder.Visible = false;

            timerCust.Interval = 1000;
            lamaDialog = 0;

            timerCust.Start();

            //reset urutan food
            selectedFoodIng = 0;
        }
        private void timerCust_Tick(object sender, EventArgs e)
        {
            lamaDialog++;

            if (lamaDialog == 1)
            {
                //display item after 3 sec
                labelDialog.Visible = false;
                pictureBoxOrder.Visible = true;
                //stop timer dialog
                timerCust.Stop();
            }
        }

        #region ORDER
        #region CLICK ITEMS
        #region FOOD
        private void pictureBoxIngredient1_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient1);
        }
        private void pictureBoxIngredient2_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient2);
        }
        private void pictureBoxIngredient3_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient3);
        }
        private void pictureBoxIngredient4_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient4);
        }
        private void pictureBoxIngredient5_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient5);
        }
        private void pictureBoxIngredient6_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient6);
        }
        private void pictureBoxIngredient7_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient7);
        }
        private void pictureBoxIngredient8_Click(object sender, EventArgs e)
        {
            ServeOrder("foods", pictureBoxIngredient8);
        }
        #endregion
        #region BEVERAGES
        private void pictureBoxBev1_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev1);
        }
        private void pictureBoxBev2_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev2);
        }
        private void pictureBoxBev3_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev3);
        }
        private void pictureBoxBev4_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev4);
        }
        private void pictureBoxBev5_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev5);
        }
        private void pictureBoxBev6_Click(object sender, EventArgs e)
        {
            ServeOrder("beverages", pictureBoxBev6);
        }
        #endregion
        #region MERCH
        private void pictureBoxMerch1_Click(object sender, EventArgs e)
        {
            ServeOrder("merchandise", pictureBoxMerch1);
        }
        private void pictureBoxMerch2_Click(object sender, EventArgs e)
        {
            ServeOrder("merchandise", pictureBoxMerch2);
        }
        #endregion
        #endregion
        #region CHECK ORDER
        private bool CheckOrder(string type, PictureBox picture)
        {
            if (type == "foods")
            {
                if (picture.Tag.ToString() == ((Foods)customer1.OrderItem).ListIngredients[selectedFoodIng].Name)
                {
                    selectedFoodIng++;
                    return true;
                }
                else
                {
                    //susun ulang food
                    selectedFoodIng = 0;
                    return false;
                }
            }
            else if (type == "beverages")
            {
                if (picture.Tag.ToString() == "coffee_L_hot" && ((Beverages)customer1.OrderItem).IsCold == false && ((Beverages)customer1.OrderItem).Size == "L" ||
                    picture.Tag.ToString() == "coffee_M_hot" && ((Beverages)customer1.OrderItem).IsCold == false && ((Beverages)customer1.OrderItem).Size == "M" ||
                    picture.Tag.ToString() == "coffee_S_hot" && ((Beverages)customer1.OrderItem).IsCold == false && ((Beverages)customer1.OrderItem).Size == "S" ||
                    picture.Tag.ToString() == "coffee_L_cold" && ((Beverages)customer1.OrderItem).IsCold == true && ((Beverages)customer1.OrderItem).Size == "L" ||
                    picture.Tag.ToString() == "coffee_M_cold" && ((Beverages)customer1.OrderItem).IsCold == true && ((Beverages)customer1.OrderItem).Size == "M" ||
                    picture.Tag.ToString() == "coffee_S_cold" && ((Beverages)customer1.OrderItem).IsCold == true && ((Beverages)customer1.OrderItem).Size == "S")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else //merchandise
            {
                if (picture.Tag.ToString() == customer1.OrderItem.Name)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        private void CorrectOrder()
        {
            sound.PlaySound("correct");

            //ganti tray & serve
            pictureBoxTray.Image = customer1.OrderItem.Picture;
            pictureBoxServe.Image = customer1.OrderItem.Picture;
            //tampilkan gambar uang
            pictureBoxOrder.Image = Properties.Resources.money;
            //tambah income player
            player1.Income += customer1.OrderItem.Price;

            //customer delay
            timerDone.Start();

            jumCust--;
            labelCust.Text = "Remaining Customer: " + jumCust.ToString();
            if(jumCust == 0) //win
            {
                sound.PlaySound("win");

                timerCust.Stop();
                timerGame.Stop();
                timerDone.Stop();
              
                //save time
                player1.Time = time;
                //set previous time & income
                previousTime = player1.Time;
                previousIncome = player1.Income;

                labelPlayer.Text = player1.Display();
                MessageBox.Show("YOU WIN");

                SaveToFile(fileName);
            }
        }
        private void WrongOrder()
        {
            sound.PlaySound("wrong");

            pictureBoxTray.Image = Properties.Resources.wrong;
        }
        #endregion
        private void ServeOrder(string type, PictureBox picture)
        {
            if (type == "foods" && customer1.OrderItem is Foods)
            {
                if (CheckOrder(type, picture) == true)
                {
                    //display ingredients di tray
                    pictureBoxTray.Image = picture.Image;
                    //cek ingredients lengkap
                    if (selectedFoodIng == ((Foods)customer1.OrderItem).ListIngredients.Count)
                    {
                        CorrectOrder();
                    }
                }
                else
                {
                    WrongOrder();
                }
            }
            else if (type == "beverages" && customer1.OrderItem is Beverages)
            {
                if (CheckOrder(type, picture) == true)
                {
                    CorrectOrder();
                }
                else
                {
                    WrongOrder();
                }
            }
            else if (type == "merchandise" && customer1.OrderItem is Merchandise)
            {
                if (CheckOrder(type, picture) == true)
                {
                    ((Merchandise)customer1.OrderItem).Sell();
                    
                    if (customer1.OrderItem.Name == "tumbler")
                    {
                        labelMerch1.Text = customer1.OrderItem.Display();
                    }
                    else
                    {
                        labelMerch2.Text = customer1.OrderItem.Display();
                    }
                    CorrectOrder();
                }
                else
                {
                    WrongOrder();
                }
            }
            else
            {
                WrongOrder();
            }
        }
        private void CreateOrder()
        {
            //random order
            Random bilRandom = new Random();
            //0-food; 1-bev; 2-merch
            int hasilBilRandom = bilRandom.Next(0, 3);

            if (hasilBilRandom == 0)
            {
                if (customer1.Type == "male")
                {
                    customer1.OrderItem = listItems[0]; //burger
                }
                else if (customer1.Type == "female")
                {
                    customer1.OrderItem = listItems[1]; //salad
                }
                else
                {
                    customer1.OrderItem = listItems[2]; //ice cream
                }
            }
            else if (hasilBilRandom == 1)
            {
                Random bilRandomBev = new Random();
                int randomBev = bilRandomBev.Next(0, 6);

                if (randomBev == 0)
                {
                    customer1.OrderItem = listItems[3]; //l hot
                }
                else if (randomBev == 1)
                {
                    customer1.OrderItem = listItems[4]; //m hot
                }
                else if (randomBev == 2)
                {
                    customer1.OrderItem = listItems[5]; //s hot
                }
                else if (randomBev == 3)
                {
                    customer1.OrderItem = listItems[6]; //l cold
                }
                else if (randomBev == 4)
                {
                    customer1.OrderItem = listItems[7]; //m cold
                }
                else
                {
                    customer1.OrderItem = listItems[8]; //s cold
                }
            }
            else
            {
                Random bilRandomMerch = new Random();
                int randomMerch;
                //cek stok merch
                if (((Merchandise)listItems[9]).Stock > 0 && (((Merchandise)listItems[10]).Stock) > 0)
                {
                    randomMerch = bilRandomMerch.Next(0, 2);
                }
                else if (((Merchandise)listItems[9]).Stock > 0) //cek tumbler
                {
                    randomMerch = 0;
                }
                else //cek plushie
                {
                    randomMerch = 1;
                }
                if (randomMerch == 0)
                {
                    customer1.OrderItem = listItems[9]; //tumbler
                }
                else
                {
                    customer1.OrderItem = listItems[10]; //plushie
                }
            }

            pictureBoxOrder.Image = customer1.OrderItem.Picture;
        }
        #endregion

        #endregion

        #region GAME SETTING
        private void timerGame_Tick(object sender, EventArgs e)
        {
            time.Add(-1);

            //display game time
            labelTime.Text = time.Display();

            //jika waktu habis
            if (time.Hour == 0 && time.Minute == 0 && time.Second == 0)
            {
                sound.PlaySound("lose");

                timerGame.Stop();
                MessageBox.Show("GAME OVER, TIME UP");
            }
        }
        private void timerDone_Tick(object sender, EventArgs e)
        {
            detikOrderDone++;
            if (detikOrderDone == 2)
            {
                CreateCustomer();
                CreateOrder();
                pictureBoxServe.Image = null;
                pictureBoxTray.Image = null;
                detikOrderDone = 0;
                timerDone.Stop();
            }
        }
        #endregion

        #region SET STALL
        private void SetStall()
        {
            SetFood();
            SetBev();
            SetMerch();
        }
        private void SetFood()
        {
            //burger
            item = new Foods("burger", Properties.Resources.burger, 50000);
            //burger ingredients
            ((Foods)item).AddIngredients("plate", Properties.Resources.plate);
            ((Foods)item).AddIngredients("bottompan", Properties.Resources.bottompan);
            ((Foods)item).AddIngredients("patty", Properties.Resources.patty);
            ((Foods)item).AddIngredients("lettuce", Properties.Resources.lettuce);
            ((Foods)item).AddIngredients("toppan", Properties.Resources.toppan);
            listItems.Add(item);
            //set image on stall & add tag
            pictureBoxIngredient1.Image = Properties.Resources.plate;
            pictureBoxIngredient1.Tag = "plate";
            pictureBoxIngredient2.Image = Properties.Resources.bottompan;
            pictureBoxIngredient2.Tag = "bottompan";
            pictureBoxIngredient3.Image = Properties.Resources.patty;
            pictureBoxIngredient3.Tag = "patty";
            pictureBoxIngredient4.Image = Properties.Resources.lettuce;
            pictureBoxIngredient4.Tag = "lettuce";
            pictureBoxIngredient5.Image = Properties.Resources.toppan;
            pictureBoxIngredient5.Tag = "toppan";

            //salad
            item = new Foods("salad", Properties.Resources.salad, 25000);
            //salad ingredients
            ((Foods)item).AddIngredients("plate", Properties.Resources.plate);
            ((Foods)item).AddIngredients("lettuce", Properties.Resources.lettuce);
            ((Foods)item).AddIngredients("mayo", Properties.Resources.mayo);
            listItems.Add(item);
            //set image on stall & add tag
            pictureBoxIngredient6.Image = Properties.Resources.mayo;
            pictureBoxIngredient6.Tag = "mayo";

            //ice cream
            item = new Foods("icecream", Properties.Resources.icecream, 10000);
            //ice cream ingredients
            ((Foods)item).AddIngredients("cone", Properties.Resources.cone);
            ((Foods)item).AddIngredients("ice", Properties.Resources.ice);
            listItems.Add(item);
            //set image on stall & add tag
            pictureBoxIngredient7.Image = Properties.Resources.cone;
            pictureBoxIngredient7.Tag = "cone";
            pictureBoxIngredient8.Image = Properties.Resources.ice;
            pictureBoxIngredient8.Tag = "ice";
        }
        private void SetBev()
        {
            //coffee
            //hot
            //L
            item = new Beverages("coffee", Properties.Resources.coffee_L_hot, 25000, false, "L");
            listItems.Add(item);
            //M
            item = new Beverages("coffee", Properties.Resources.coffee_M_hot, 20000, false, "M");
            listItems.Add(item);
            //S
            item = new Beverages("coffee", Properties.Resources.coffee_S_hot, 15000, false, "S");
            listItems.Add(item);
            //cold
            //L
            item = new Beverages("coffee", Properties.Resources.coffee_L_cold, 25000, true, "L");
            listItems.Add(item);
            //M
            item = new Beverages("coffee", Properties.Resources.coffee_M_cold, 20000, true, "M");
            listItems.Add(item);
            //S
            item = new Beverages("coffee", Properties.Resources.coffee_S_cold, 15000, true, "S");
            listItems.Add(item);
            //set image on stall & add tag
            pictureBoxBev1.Image = Properties.Resources.coffee_L_hot;
            pictureBoxBev1.Tag = "coffee_L_hot";
            pictureBoxBev2.Image = Properties.Resources.coffee_M_hot;
            pictureBoxBev2.Tag = "coffee_M_hot";
            pictureBoxBev3.Image = Properties.Resources.coffee_S_hot;
            pictureBoxBev3.Tag = "coffee_S_hot";
            pictureBoxBev4.Image = Properties.Resources.coffee_L_cold;
            pictureBoxBev4.Tag = "coffee_L_cold";
            pictureBoxBev5.Image = Properties.Resources.coffee_M_cold;
            pictureBoxBev5.Tag = "coffee_M_cold";
            pictureBoxBev6.Image = Properties.Resources.coffee_S_cold;
            pictureBoxBev6.Tag = "coffee_S_cold";
        }
        private void SetMerch()
        {
            //tumbler
            item = new Merchandise("tumbler", Properties.Resources.tumbler, 50000, 5);
            listItems.Add(item);
            labelMerch1.Text = item.Display();
            //plushie
            item = new Merchandise("plushie", Properties.Resources.plushie, 100000, 2);
            listItems.Add(item);
            labelMerch2.Text = item.Display();
            //set image on stall & add tag
            pictureBoxMerch1.Image = Properties.Resources.tumbler;
            pictureBoxMerch1.Tag = "tumbler";
            pictureBoxMerch2.Image = Properties.Resources.plushie;
            pictureBoxMerch2.Tag = "plushie";
        }
        #endregion
    }
}
