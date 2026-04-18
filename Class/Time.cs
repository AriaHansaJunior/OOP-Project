using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    [Serializable]
    public class Time
    {
        #region FIELDS
        private int hour;
        private int minute;
        private int second;
        #endregion
        #region CONSTRUCTORS
        public Time(int hour, int minute, int second)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
        }
        #endregion
        #region PROPERTIES
        public int Hour { get => hour; set => hour = value; }
        public int Minute { get => minute; set => minute = value; }
        public int Second { get => second; set => second = value; }
        #endregion
        #region METHODS
        public int Convert()
        {
            int totalSeconds = 3600 * Hour + 60 * Minute + Second;
            return totalSeconds;
        }
        public void Add(int secondsAdded)
        {
            int totalSeconds = Convert();
            int total = totalSeconds + secondsAdded;

            Hour = total / 3600;
            Minute = total % 3600 / 60;
            Second = total % 3600 % 60;
        }
        public string Display()
        {
            return Hour.ToString().PadLeft(2, '0') + ":" +
                   Minute.ToString().PadLeft(2, '0') + ":" +
                   Second.ToString().PadLeft(2, '0');
        }
        #endregion
    }
}