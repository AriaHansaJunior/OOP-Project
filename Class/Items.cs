using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public abstract class Items //inheritance
    {
        #region FIELDS
        private string name;
        private Image picture;
        private int price;
        #endregion
        #region CONSTRUCTORS
        public Items(string name, Image picture, int price)
        {
            Name = name;
            Picture = picture;
            Price = price;
        }
        #endregion
        #region PROPERTIES
        public string Name { get => name; set => name = value; }
        public Image Picture { get => picture; set => picture = value; }
        public int Price { get => price; set => price = value; }
        #endregion
        #region METHODS
        public abstract string Display();
        protected string DisplayItems()
        {
            string output = "Name: " + Name +
                            "\nPrice: " + Price;
            return output;
        }
        #endregion
    }
}