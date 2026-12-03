using System.Collections.Generic;
using System.Linq;

namespace DiceGames.Farkle
{
    public static class FarkleScorer
    {
        public struct ScoreResult
        {
            public int Score;
            public string Description;
            public bool IsFarkle => Score == 0;
        }

        public static ScoreResult Calculate(List<int> dice)
        {
            if (dice == null || dice.Count == 0)
                return new ScoreResult { Score = 0, Description = "No dice" };

            var counts = new Dictionary<int, int>();
            foreach (int d in dice) counts[d] = counts.ContainsKey(d) ? counts[d] + 1 : 1;

            if (dice.Count == 6 && counts.Count == 6)
                return new ScoreResult { Score = 3000, Description = "Straight! (3000)" };

            if (dice.Count == 6 && counts.Values.All(v => v == 2))
                return new ScoreResult { Score = 1500, Description = "Three Pairs! (1500)" };

            int score = 0;
            var descriptions = new List<string>();
            var remaining = new Dictionary<int, int>(counts);

            foreach (var kv in counts)
            {
                if (kv.Value >= 6) { int s = kv.Key == 1 ? 8000 : kv.Key * 800; score += s; descriptions.Add($"Six {kv.Key}s ({s})"); remaining[kv.Key] -= 6; }
            }
            foreach (var kv in new Dictionary<int, int>(remaining))
            {
                if (kv.Value >= 5) { int s = kv.Key == 1 ? 4000 : kv.Key * 400; score += s; descriptions.Add($"Five {kv.Key}s ({s})"); remaining[kv.Key] -= 5; }
            }
            foreach (var kv in new Dictionary<int, int>(remaining))
            {
                if (kv.Value >= 4) { int s = kv.Key == 1 ? 2000 : kv.Key * 200; score += s; descriptions.Add($"Four {kv.Key}s ({s})"); remaining[kv.Key] -= 4; }
            }
            foreach (var kv in new Dictionary<int, int>(remaining))
            {
                if (kv.Value >= 3) { int s = kv.Key == 1 ? 1000 : kv.Key * 100; score += s; descriptions.Add($"Three {kv.Key}s ({s})"); remaining[kv.Key] -= 3; }
            }
            if (remaining.ContainsKey(1) && remaining[1] > 0) { int s = remaining[1] * 100; score += s; descriptions.Add($"{remaining[1]}x One ({s})"); }
            if (remaining.ContainsKey(5) && remaining[5] > 0) { int s = remaining[5] * 50; score += s; descriptions.Add($"{remaining[5]}x Five ({s})"); }

            string desc = score == 0 ? "Farkle!" : string.Join(", ", descriptions);
            return new ScoreResult { Score = score, Description = desc };
        }

        public static bool CanScore(List<int> dice) => Calculate(dice).Score > 0;
    }
}
