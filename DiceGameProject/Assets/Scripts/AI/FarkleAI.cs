using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceGames.AI
{
    /// <summary>
    /// Heuristic AI for Farkle. Difficulty 0=Easy, 1=Normal, 2=Hard.
    /// </summary>
    public class FarkleAI : MonoBehaviour
    {
        [Range(0, 2)] [SerializeField] private int difficulty = 1;
        private readonly int[] bankThresholds = { 350, 650, 950 };

        public List<int> DecideDiceToKeep(List<int> allValues, int currentTurnScore, int aiTotal, int playerTotal)
        {
            var counts = new Dictionary<int, List<int>>();
            for (int i = 0; i < allValues.Count; i++)
            {
                int v = allValues[i];
                if (!counts.ContainsKey(v)) counts[v] = new List<int>();
                counts[v].Add(i);
            }

            var keepIndices = new List<int>();
            foreach (var kv in counts)
            {
                if (kv.Value.Count >= 3) keepIndices.AddRange(kv.Value);
                else if (kv.Key == 1 || kv.Key == 5) keepIndices.AddRange(kv.Value);
            }
            return keepIndices;
        }

        public bool ShouldBank(int turnScore, int aiTotal, int playerTotal, int winScore)
        {
            if (aiTotal + turnScore >= winScore) return true;
            if (difficulty == 2 && playerTotal >= winScore - 1500 && turnScore >= 300) return true;
            return turnScore >= bankThresholds[difficulty];
        }
    }
}
