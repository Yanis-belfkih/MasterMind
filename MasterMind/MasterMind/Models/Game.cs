using System;
using System.Collections.Generic;
using System.Text;

namespace MasterMind
{
    class Game
    {
        private ColorsSlot Solution;
        private Boolean IsFinished = true;
        private int NbFoundWellPlaced;
        private int NbFoundBadlyPlaced;

        public int NbColors { get; }
        public int NbColorsInSolution { get; }
        public int NbTries { get; private set; }
        private ColorsSlot[] History;

        public Game(int nbColors, int nbColorsInSolution)
        {
            this.NbColors = nbColors;
            this.NbColorsInSolution = nbColorsInSolution;
            this.NbTries = 8;
            this.History = new ColorsSlot[this.NbTries];
        }

        public void Initialize()
        {
            this.IsFinished = false;
            this.Solution = new ColorsSlot(NbColors, NbColorsInSolution);
            this.Solution.SetRandomColors();
        }

        public ColorsSlot GetSolution()
        {
            return this.Solution;
        }

        public int GetNbFoundWellPlaced()
        {
            return this.NbFoundWellPlaced;
        }

        public int GetNbFoundBadlyPlaced()
        {
            return this.NbFoundBadlyPlaced;
        }

        public bool GetIsFinished()
        {
            return this.IsFinished;
        }

        public void Play(ColorsSlot played)
        {
            History[NbTries - 1] = played;
            Solution.CompareWith(played, out this.NbFoundWellPlaced, out this.NbFoundBadlyPlaced);
            if (this.NbFoundWellPlaced == played.NbColorsInSolution)
            {
                this.IsFinished = true;
            }
            NbTries--;
            if (NbTries == 0)
            {
                this.IsFinished = true;
            }
        }

        public ColorsSlot[] GetHistory()
        {
            return (ColorsSlot[]) this.History.Clone();
        }

        public bool ConsumeJokerAttempt()
        {
            if (this.NbTries > 0 && !this.IsFinished)
            {
                this.NbTries--;
                if (this.NbTries == 0)
                {
                    this.IsFinished = true;
                }
                return true;
            }
            return false;
        }
    }
}
