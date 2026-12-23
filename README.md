# Unity Slot Machine Game

## Game Overview
A classic 3-reel 2D slot machine built in Unity (`6000.4.7f1`). Players can adjust their bet (`10`, `50`, `100`), pull the machine lever or press Spin, watch staggered reel spin animations, and win payouts when all 3 reels stop on the same symbol.

## Instructions to Run WebGL Build
1. Clone or download this repository.
2. Navigate to the `Build/WebGL` folder.
3. Start a local web server (browsers block opening `index.html` directly via `file://`):
   - Using Python: `python3 -m http.server 8000`
   - Then open `http://localhost:8000` in your browser.
## Play Online (WebGL)
Play directly in your browser:
👉 **[Play Slot Machine](https://harshhariyad.github.io/SlotMachine_Project/Build/WebGL/)**

## Bonus Features
- **2x Cherry Mini-Win:** Landing 2 Cherries refunds `1x` the current bet.
- **2x Lucky 7 Free Spin:** Landing 2 Sevens awards a free spin on the next turn.
- **Paytable & Out-of-Credits Refill Popups:** Interactive paytable modal and automatic credit refill prompt when balance drops below the minimum bet.
- **Interactive Lever:** Players can either click the red slot lever or the Spin button.

## Thought Process / Approach
- **OOP Structure:** Split into `SlotSymbol` (symbol data & weights), `Reel` (smooth vertical masking & coroutine animation), and `SlotMachine` (RNG, bet management, win evaluation, and UI updates).
- **Fair RNG Before Animation:** Outcomes are picked first using weighted random selection (`Random.Range`), then each reel smoothly animates and eases onto its target symbol from left to right.
- **Clean Pixel Art & Layering:** Used `RectMask2D` inside the cabinet frame cutouts so symbols scroll behind the front cabinet border cleanly.
