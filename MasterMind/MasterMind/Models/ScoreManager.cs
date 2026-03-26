using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MasterMind
{
    public class ScoreManager
    {
        private static string FilePath = "scores.txt";

        public static void SaveScore(string pseudo, int timeElapsed, int attempts)
        {
            try
            {
                string line = $"{pseudo}|{timeElapsed}|{attempts}";
                File.AppendAllLines(FilePath, new[] { line });
            }
            catch (Exception)
            {
                // Ignorer les erreurs d'écriture
            }
        }

        public static List<string> LoadScores()
        {
            List<string> results = new List<string>();
            if (!File.Exists(FilePath)) return results;

            try
            {
                var lines = File.ReadAllLines(FilePath);
                var scores = new List<Tuple<string, int, int>>();
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 3 && int.TryParse(parts[1], out int time) && int.TryParse(parts[2], out int attempts))
                    {
                        scores.Add(Tuple.Create(parts[0], time, attempts));
                    }
                }

                var sortedScores = scores.OrderBy(s => s.Item3).ThenBy(s => s.Item2).ToList();
                for (int i = 0; i < sortedScores.Count; i++)
                {
                    var s = sortedScores[i];
                    results.Add($"{i + 1}. {s.Item1} - {s.Item3} essais ({s.Item2} s)");
                }
            }
            catch (Exception)
            {
            }

            return results;
        }
    }
}
