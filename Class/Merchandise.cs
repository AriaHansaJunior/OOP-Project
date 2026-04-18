using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Merchandise : Items
    {
        #region FIELDS
        private int stock;
        #endregion
        #region CONSTRUCTORS
        public Merchandise(string name, Image picture, int price, int stock)
                          :base(name, picture, price)
        {
            Stock = stock;
        }
        #endregion
        #region PROPERTIES
        public int Stock
        {
            get => stock;
            set
            {
                if (value > 0)
                {
                    stock = value;
                }
                else
                {
                    stock = 0;
                }
            }
        }
        #endregion
        #region METHODS
        public override string Display()
        {
            string output = Stock + "x";
            return output;
        }
        public void Sell()
        {
            Stock--;
        }
        #endregion
    }
}