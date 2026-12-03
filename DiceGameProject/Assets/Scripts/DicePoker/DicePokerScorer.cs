using System.Collections.Generic;
using System.Linq;

namespace DiceGames.DicePoker
{
    /// <summary>
    /// Witcher-style Dice Poker hand evaluator (5 dice, poker hands, no straights).
    /// </summary>
    public static class DicePokerScorer
    {
        public enum HandRank
        {
            HighDie = 0,
            OnePair = 1,
            TwoPair = 2,
            ThreeOfAKind = 3,
            FullHouse = 4,
            FourOfAKind = 5,
            FiveOfAKind = 6
        }

        public struct HandResult
        {
            public HandRank Rank;
            public string HandName;
            public int TiebreakValue;
        }

        public static HandResult Evaluate(List<int> dice)
        {
            var counts = new Dictionary<int, int>();
            foreach (int d in dice) counts[d] = counts.ContainsKey(d) ? counts[d] + 1 : 1;
            var groups = counts.OrderByDescending(kv => kv.Value).ThenByDescending(kv => kv.Key).ToList();
            int top = groups[0].Value, topVal = groups[0].Key;

            if (top == 5) return MakeResult(HandRank.FiveOfAKind, "Five of a Kind", topVal);
            if (top == 4) return MakeResult(HandRank.FourOfAKind, "Four of a Kind", topVal);
            if (top == 3 && groups.Count > 1 && groups[1].Value == 2) return MakeResult(HandRank.FullHouse, "Full House", topVal);
            if (top == 3) return MakeResult(HandRank.ThreeOfAKind, "Three of a Kind", topVal);
            if (top == 2 && groups.Count > 1 && groups[1].Value == 2) return MakeResult(HandRank.TwoPair, "Two Pair", topVal);
            if (top == 2) return MakeResult(HandRank.OnePair, "One Pair", topVal);
            return MakeResult(HandRank.HighDie, "High Die", dice.Max());
        }

        private static HandResult MakeResult(HandRank r, string name, int val) =>
            new HandResult { Rank = r, HandName = name, TiebreakValue = val };

        /// <summary>Returns 1 if a wins, -1 if b wins, 0 for draw.</summary>
        public static int Compare(HandResult a, HandResult b)
        {
            if (a.Rank != b.Rank) return a.Rank > b.Rank ? 1 : -1;
            if (a.TiebreakValue != b.TiebreakValue) return a.TiebreakValue > b.TiebreakValue ? 1 : -1;
            return 0;
        }
    }
}
