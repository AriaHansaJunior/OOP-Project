using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Ingredients
    {
        #region FIELDS
        private string name;
        private Image picture;
        #endregion
        #region CONSTRUCTORS
        public Ingredients(string name, Image picture)
        {
            Name = name;
            Picture = picture;
        }
        #endregion
        #region PROPERTIES
        public string Name { get => name; set => name = value; }
        public Image Picture { get => picture; set => picture = value; }
        #endregion
        #region METHODS
        public string Display()
        {
            string output = "Name: " + Name;
            return output;
        }
        #endregion
    }
}