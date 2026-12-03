# Dice Games — Unity Project

A 2D Unity game featuring **Farkle** and **Witcher-style Dice Poker** with a single-player-vs-AI mode.

---

## Unity Setup

### Requirements
- Unity 2022.3 LTS (free Personal edition)
- TextMeshPro package (install via Package Manager)
- Universal Render Pipeline 2D (optional but recommended)

### Project Structure

```
Assets/
  Scripts/
    Core/
      Die.cs              ← Single die: rolls, holds, sprite display
      DiceRoller.cs       ← Manages a set of dice, roll animation
    Farkle/
      FarkleScorer.cs     ← Pure scoring logic (no Unity deps)
      FarkleGameManager.cs← Turn loop, hot dice, banking
    DicePoker/
      DicePokerScorer.cs  ← Poker hand evaluator (Witcher rules)
      DicePokerGameManager.cs ← Round loop, rerolls, match wins
    AI/
      FarkleAI.cs         ← Greedy keeper + bank threshold logic
      DicePokerAI.cs      ← Hold strategy + stand threshold logic
    UI/
      MainMenuManager.cs  ← Scene navigation
      FarkleUIManager.cs  ← Farkle HUD wiring
      DicePokerUIManager.cs ← Dice Poker HUD wiring
```

---

## How to Wire Up Scenes

### Scene list (add to Build Settings in this order)
1. `MainMenuScene`
2. `FarkleScene`
3. `DicePokerScene`

---

### Farkle Scene setup

**GameObjects needed:**

| GameObject | Component(s) |
|---|---|
| `GameManager` | `FarkleGameManager` |
| `DiceRoller` | `DiceRoller` |
| `AI` | `FarkleAI` |
| `UIManager` | `FarkleUIManager` |
| `Die` (prefab) | `Die`, `SpriteRenderer`, `BoxCollider2D` |

**Inspector wiring for FarkleGameManager:**
- Dice Roller → DiceRoller object
- AI → AI object  
- UI → UIManager object

**Die prefab:**
- Add a `BoxCollider2D` for click detection
- Create a `DieClickHandler.cs` script (see below) to forward clicks

**DiceRoller prefab:**
- Drag Die prefab into the `Die Prefab` slot
- Set `Dice Container` to a child transform

---

### Dice Poker Scene setup

Same pattern, using `DicePokerGameManager`, two `DiceRoller` objects (player + AI), `DicePokerAI`, and `DicePokerUIManager`.

**Two rollers:**
- `PlayerDiceRoller` — positioned in bottom half of screen
- `AIDiceRoller` — positioned in top half of screen

---

### UI Canvas layout (both scenes)

```
Canvas
  ├── HUD
  │   ├── PlayerScoreText   (TMP)
  │   ├── AIScoreText       (TMP)
  │   ├── TurnScoreText     (TMP)
  │   ├── PhaseText         (TMP)
  │   └── MessageText       (TMP)
  ├── Buttons
  │   ├── RollButton        (Button + TMP label "Roll")
  │   └── BankButton        (Button + TMP label "Bank")
  └── GameOverPanel
      ├── GameOverText      (TMP)
      └── PlayAgainButton   (Button)
```

---

## Click-to-Hold (Die Interaction)

Add this small script to your Die prefab to let players click dice to hold/unhold them:

```csharp
using UnityEngine;
using DiceGames.Farkle;

public class DieClickHandler : MonoBehaviour
{
    public int DieIndex; // set this in the DiceRoller when instantiating

    private void OnMouseDown()
    {
        FarkleGameManager.Instance?.ToggleDieHeld(DieIndex);
        // Or for Dice Poker:
        // DicePokerGameManager.Instance?.ToggleDieHeld(DieIndex);
    }
}
```

In `DiceRoller.InitDice()`, after instantiating each die, set its index:
```csharp
var handler = obj.AddComponent<DieClickHandler>();
handler.DieIndex = i;
```

---

## Farkle Rules (implemented)

| Combination | Score |
|---|---|
| Single 1 | 100 |
| Single 5 | 50 |
| Three 1s | 1,000 |
| Three of any (N) | N × 100 |
| Four of a kind | 2× three-of-a-kind |
| Five of a kind | 4× three-of-a-kind |
| Six of a kind | 8× three-of-a-kind |
| Straight (1-2-3-4-5-6) | 3,000 |
| Three pairs | 1,500 |
| Farkle (no score) | Lose turn points |
| Hot dice (all 6 score) | Reset and roll again |

**Win condition:** First to 10,000 points.

---

## Dice Poker Rules (Witcher-style)

Both players roll 5 dice. Each may reroll any dice up to **2 times**.  
Best poker hand wins the round. First to **3 round wins** wins the match.

| Hand | Example |
|---|---|
| High Die | 2, 3, 4, 6, 6 — high is 6 |
| One Pair | two 4s |
| Two Pair | two 3s and two 5s |
| Three of a Kind | three 2s |
| Full House | three 6s + pair of 1s |
| Four of a Kind | four 5s |
| Five of a Kind | all five dice the same |

No straights — they're replaced by Five of a Kind at the top.

---

## AI Difficulty

Both AIs expose a `difficulty` slider (0=Easy, 1=Normal, 2=Hard) in the Inspector.

**Farkle AI:**
- Always keeps all scoring dice greedily
- Banks at turn score thresholds: Easy=350, Normal=650, Hard=950
- Hard AI banks aggressively when player is close to winning

**Dice Poker AI:**
- Keeps any group of 2+ matching dice
- Stands when hand reaches: Easy=One Pair, Normal=Three of a Kind, Hard=Full House

---

## Recommended Art Assets (free)

- **Kenney Dice Pack** — free SVG/PNG dice faces: https://kenney.nl/assets/dice-kit
- **DOTween** (free tier) — smoother roll animations: http://dotween.demigiant.com

