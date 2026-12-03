using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DiceGames.Core
{
    /// <summary>
    /// Manages a set of dice and handles rolling logic.
    /// </summary>
    public class DiceRoller : MonoBehaviour
    {
        [SerializeField] private GameObject diePrefab;
        [SerializeField] private Transform diceContainer;
        [SerializeField] private float rollAnimDuration = 0.6f;

        private List<Die> dice = new List<Die>();
        private bool usePokerStyle = false;

        public List<Die> Dice => dice;

        public void InitDice(int count, bool pokerStyle = false)
        {
            usePokerStyle = pokerStyle;
            ClearDice();
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = new Vector3((i - count / 2f) * 1.4f, 0, 0);
                GameObject obj = Instantiate(diePrefab, diceContainer);
                obj.transform.localPosition = pos;
                Die die = obj.GetComponent<Die>();
                dice.Add(die);
            }
        }

        public void ClearDice()
        {
            foreach (Die d in dice)
                if (d != null) Destroy(d.gameObject);
            dice.Clear();
        }

        /// <summary>Rolls all dice that are not held. Returns rolled values.</summary>
        public List<int> RollUnheld()
        {
            List<int> results = new List<int>();
            foreach (Die die in dice)
            {
                if (!die.IsHeld)
                {
                    int val = die.Roll();
                    die.UpdateSprite(usePokerStyle);
                    results.Add(val);
                }
            }
            return results;
        }

        /// <summary>Returns all current die values (held and unheld).</summary>
        public List<int> GetAllValues()
        {
            List<int> vals = new List<int>();
            foreach (Die d in dice) vals.Add(d.Value);
            return vals;
        }

        /// <summary>Returns only unheld die values.</summary>
        public List<int> GetUnheldValues()
        {
            List<int> vals = new List<int>();
            foreach (Die d in dice) if (!d.IsHeld) vals.Add(d.Value);
            return vals;
        }

        public void ReleaseAllHeld()
        {
            foreach (Die d in dice) d.SetHeld(false);
        }

        public IEnumerator AnimateRoll()
        {
            float elapsed = 0f;
            while (elapsed < rollAnimDuration)
            {
                foreach (Die d in dice)
                {
                    if (!d.IsHeld)
                    {
                        d.Roll();
                        d.UpdateSprite(usePokerStyle);
                    }
                }
                elapsed += 0.1f;
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
}
