using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Foods : Items
    {
        #region FIELDS
        private List<Ingredients> listIngredients; //composition
        #endregion
        #region CONSTRUCTORS
        public Foods(string name, Image picture, int price)
                    :base(name, picture, price)
        {
            listIngredients = new List<Ingredients>();
        }
        #endregion
        #region PROPERTIES
        public List<Ingredients> ListIngredients { get => listIngredients; private set => listIngredients = value; }
        #endregion
        #region METHODS
        public override string Display()
        {
            string output = base.DisplayItems() +
                            "\nIngredients: \n";
            foreach(Ingredients ingredient in ListIngredients)
            {
                output += ingredient.Display() + "\n";
            }
            return output;
        }
        public void AddIngredients(string name, Image picture)
        {
            Ingredients newIngredient = new Ingredients(name, picture);
            ListIngredients.Add(newIngredient);
        }
        #endregion
    }
}