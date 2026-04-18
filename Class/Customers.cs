using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Customers
    {
        #region FIELDS
        private string name;
        private Image picture;
        private string type;
        private Items orderItem; //aggregation
        #endregion
        #region CONSTRUCTORS
        public Customers(string name, Image picture, string type, Items orderItem)
        {
            Name = name;
            Picture = picture;
            Type = type;
            OrderItem = orderItem;
        }
        #endregion
        #region PROPERTIES
        public string Name
        {
            get => name;
            set
            {
                if (value != "")
                {
                    name = value;
                }
                else
                {
                    throw new Exception("CUSTOMER NAME can not be EMPTY");
                }
            }
        }
        public Image Picture { get => picture; set => picture = value; }
        public string Type
        {
            get => type;
            set
            {
                if (value == "male" || value == "female" ||
                    value == "boy" || value == "girl" ||
                    value == "grandpa" || value == "grandma")
                {
                    type = value;
                }
                else
                {
                    throw new Exception("CUSTOMER TYPE NOT IDENTIFIED");
                }
            }
        }
        public Items OrderItem { get => orderItem; set => orderItem = value; }
        #endregion
        #region METHODS
        public string Display()
        {
            string output = "";
            if (Type == "male")
            {
                output = "Hi! I am " + Name + ". I am really hungry, make me something special.";
            }
            else if (Type == "female")
            {
                output = "Hi there! I am " + Name + ". I am in the mood for something tasty.";
            }
            else if (Type == "boy")
            {
                output = "Hey! I am " + Name + ". Can I have something really yummy?";
            }
            else if (Type == "girl")
            {
                output = "Hey! I am " + Name + ". I am exicited to see what you can cook for me!";
            }
            else if (Type == "grandpa")
            {
                output = "Hello! I am " + Name + ". I used to cook a lot myself, let's see what you got.";
            }
            else //grandma
            {
                output = "Hello, I am " + Name + ". I would love to taste your cooking.";
            }
            return output;
        }
        #endregion
    }
}