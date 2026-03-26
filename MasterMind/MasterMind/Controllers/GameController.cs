using System;

namespace MasterMind
{
    public class GameController
    {
        private Game _game;
        public string PlayerName { get; private set; }

        public int NbTries => _game.NbTries;
        public int NbColors => _game.NbColors;
        public int NbColorsInSolution => _game.NbColorsInSolution;

        public GameController(string playerName)
        {
            PlayerName = string.IsNullOrEmpty(playerName) ? "Anonyme" : playerName;
            _game = new Game(8, 4);
            _game.Initialize();
        }

        // Retourne: (BienPlacés, MalPlacés, EstFini, EstVictoire)
        public Tuple<int, int, bool, bool> PlayTurn(int[] currentColors)
        {
            ColorsSlot played = new ColorsSlot(_game.NbColors, _game.NbColorsInSolution);
            for (int i = 0; i < 4; i++)
            {
                played.AtPut(i, currentColors[i]);
            }

            _game.Play(played);
            
            int well = _game.GetNbFoundWellPlaced();
            int badly = _game.GetNbFoundBadlyPlaced();
            bool finished = _game.GetIsFinished();
            bool win = well == _game.NbColorsInSolution;

            return Tuple.Create(well, badly, finished, win);
        }

        public bool ConsumeJokerAttempt()
        {
            return _game.ConsumeJokerAttempt();
        }

        public int GetSolutionColorAt(int index)
        {
            return _game.GetSolution().GetColors()[index];
        }

        public bool IsFinished()
        {
            return _game.GetIsFinished();
        }

        public void SaveScore(int timeElapsed)
        {
            int attemptsUsed = 8 - _game.NbTries;
            ScoreManager.SaveScore(PlayerName, timeElapsed, attemptsUsed);
        }
        
        public int GetAttemptsUsed()
        {
            return 8 - _game.NbTries;
        }
    }
}
