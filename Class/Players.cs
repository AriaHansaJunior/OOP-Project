using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    [Serializable]
    public class Players
    {
        #region FIELDS
        private string name;
        private int income;
        private Image picture;
        private Time time; //aggregation
        //private List<Stage> listStage; //composition
        #endregion
        #region CONSTRUCTORS
        public Players(string name, int income, Image picture, Time time)
        {
            Name = name;
            Income = income;
            Picture = picture;
            Time = time;
            //ListStage = new List<Stage>();
        }
        #endregion
        #region PROPERTIES
        public string Name { get => name; set => name = value; }
        public int Income { get => income; set => income = value; }
        public Image Picture { get => picture; set => picture = value; }
        public Time Time { get => time; set => time = value; }
        //public List<Stage> ListStage { get => listStage; private set => listStage = value; }

        #endregion
        #region METHODS
        public string Display()
        {
            string output = "Player: " + Name +
                            "\nPrevious Income: " + Income +
                            "\nPrevious Time: " + Time.Display();
            return output;
        }
        #endregion
    }
}