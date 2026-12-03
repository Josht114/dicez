using System.Collections.Generic;
using UnityEngine;
using DiceGames.DicePoker;

namespace DiceGames.AI
{
    /// <summary>
    /// AI for Witcher-style Dice Poker. Decides which dice to hold and when to stand.
    /// </summary>
    public class DicePokerAI : MonoBehaviour
    {
        [Range(0, 2)] [SerializeField] private int difficulty = 1;

        public List<int> DecideWhichToKeep(List<int> values)
        {
            var counts = new Dictionary<int, List<int>>();
            for (int i = 0; i < values.Count; i++)
            {
                int v = values[i];
                if (!counts.ContainsKey(v)) counts[v] = new List<int>();
                counts[v].Add(i);
            }

            var keep = new List<int>();
            foreach (var kv in counts)
                if (kv.Value.Count >= 2) keep.AddRange(kv.Value);

            // Easy AI randomly keeps some extra dice (simulates mistakes)
            if (difficulty == 0)
                for (int i = 0; i < values.Count; i++)
                    if (!keep.Contains(i) && Random.value < 0.35f) keep.Add(i);

            return keep;
        }

        public bool ShouldStand(List<int> values)
        {
            var hand = DicePokerScorer.Evaluate(values);
            if (difficulty == 2) return hand.Rank >= DicePokerScorer.HandRank.FullHouse;
            if (difficulty == 1) return hand.Rank >= DicePokerScorer.HandRank.ThreeOfAKind;
            return hand.Rank >= DicePokerScorer.HandRank.OnePair;
        }
    }
}
