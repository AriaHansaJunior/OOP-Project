using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Beverages : Items
    {
        #region FIELDS
        private bool isCold;
        private string size;
        #endregion
        #region CONSTRUCTORS
        public Beverages(string name, Image picture, int price, bool isCold, string size)
                        :base(name, picture, price)
        {
            IsCold = isCold;
            Size = size;
        }
        #endregion
        #region PROPERTIES
        public bool IsCold { get => isCold; set => isCold = value; }
        public string Size {
            get => size;
            set
            {
                if (value == "S" || value == "M" || value == "L")
                {
                    size = value;
                }
                else
                {
                    throw new Exception("BEVERAGE SIZE NOT IDENTIFIED");
                }
            }
        }
        #endregion
        #region METHODS
        public override string Display()
        {
            string temperature;
            if (isCold == true)
            {
                temperature = "Cold";
            }
            else
            {
                temperature = "Hot";
            }
            string output = base.DisplayItems() +
                            "\nSize: " + Size +
                            "\nTemperature: " + temperature;
            return output;
        }
        #endregion
    }
}