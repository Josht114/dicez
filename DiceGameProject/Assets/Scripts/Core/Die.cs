using UnityEngine;

namespace DiceGames.Core
{
    /// <summary>
    /// Represents a single physical die with a value and state.
    /// </summary>
    public class Die : MonoBehaviour
    {
        public int Value { get; private set; }
        public bool IsHeld { get; private set; }
        public bool IsRolling { get; private set; }

        [SerializeField] private Sprite[] faceSpritesFarkle; // 1-6 faces for Farkle
        [SerializeField] private Sprite[] faceSpritesPoker;  // 1-6 faces for Dice Poker
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Rolls the die, producing a random value 1-6.</summary>
        public int Roll()
        {
            Value = Random.Range(1, 7);
            IsRolling = false;
            return Value;
        }

        public void SetHeld(bool held)
        {
            IsHeld = held;
            // Visual feedback: shift die up when held
            Vector3 pos = transform.localPosition;
            pos.y = held ? 0.5f : 0f;
            transform.localPosition = pos;
        }

        public void UpdateSprite(bool usePokerStyle = false)
        {
            Sprite[] faces = usePokerStyle ? faceSpritesPoker : faceSpritesFarkle;
            if (faces != null && faces.Length >= 6 && Value >= 1 && Value <= 6)
                spriteRenderer.sprite = faces[Value - 1];
        }
    }
}
