using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoMelFoodWars
{
    public class Stage
    {
        private int bestIncome;
        private int bestStage;
        private int bestTime;

        public Stage(int bestIncome = 0, int bestStage = 1, int bestTime = 0)
        {
            BestIncome = bestIncome;
            BestStage = bestStage;
            BestTime = bestTime;
        }

        public int BestIncome { get => bestIncome; set => bestIncome = value; }
        public int BestStage { get => bestStage; set => bestStage = value; }
        public int BestTime { get => bestTime; set => bestTime = value; }
    }
}