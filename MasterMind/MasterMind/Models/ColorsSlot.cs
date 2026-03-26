using System;
using System.Collections.Generic;
using System.Text;

namespace MasterMind
{
    class ColorsSlot
    {
        public int NbColorsInSolution = 4;
        public int NbColors = 8;
        private int[] Colors;

        public ColorsSlot(int nbColors, int nbColorsInSolution)
        {
            this.NbColors = nbColors;
            this.NbColorsInSolution = nbColorsInSolution;
            this.Colors = new int[NbColorsInSolution];
        }

        public void SetRandomColors()
        {
            Random random = new Random();
            for(int i = 0; i < NbColorsInSolution; i++)
            {
                this.Colors[i] = random.Next(NbColors);
            }
        }

        public int[] GetColors()
        {
            return (int[]) this.Colors.Clone();
        }

        public void AtPut(int i, int color)
        {
            if (color < 0 || color >= NbColors)
                return;
            this.Colors[i] = color;
        }

        public void CompareWith(ColorsSlot played, out int nbFoundWellPlaced, out int nbFoundBadlyPlaced)
        {
            int[] solutionCopy = (int[])this.Colors.Clone();
            int[] playedCopy = (int[])played.Colors.Clone();
            nbFoundWellPlaced = 0;
            nbFoundBadlyPlaced = 0;
            for (int i = 0; i < NbColorsInSolution; i++)
            {
                if (this.Colors[i] == played.Colors[i])
                {
                    nbFoundWellPlaced++;
                    solutionCopy[i] = -1;
                    playedCopy[i] = -2;
                }
            }

            for (int i = 0; i < NbColorsInSolution; i++)
            {
                for (int j = 0; j < NbColorsInSolution; j++)
                    if (solutionCopy[j] == playedCopy[i])
                    {
                        nbFoundBadlyPlaced++;
                        solutionCopy[j] = -1;
                        playedCopy[i] = -2;
                    }
            }
        }
    }
}
