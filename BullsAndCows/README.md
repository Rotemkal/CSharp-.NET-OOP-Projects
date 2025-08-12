# Bulls and Cows – Windows Forms Game

## Authors
- **Rotem Kalir**  
- **Adi Gol**

## Overview
This project is a **Windows Forms implementation** of the classic logic game "Bulls and Cows".  
The game provides an interactive, graphical interface for guessing a secret sequence of colors, with feedback after each attempt.

---

## Objectives
- Develop a fully functional **Windows Forms** game application.
- Practice using **controls, events, and form design**.
- Apply **event-driven programming** concepts in C#.
- Deliver a polished and user-friendly game interface.

---

## Game Description
- At the start of the game, a secret sequence of **4 unique colors** is randomly generated from a pool of 8 colors.
- The player sets the **maximum number of guesses** before starting the game (between 4 and 10).
- Each guess is made by selecting colors for 4 buttons in the current row.
- After submitting a guess, the game provides feedback:
  - **Black peg** – correct color in the correct position.
  - **Yellow peg** – correct color in the wrong position.

---

## UI Flow
1. **Start Window** – Allows the player to choose the maximum number of guesses.
2. **Game Board**:
   - Rows of guess buttons initialized in black.
   - An arrow button at the end of each row to submit the guess.
   - Feedback panel to the right showing black and yellow pegs based on accuracy.
3. **Color Picker Window**:
   - Opens when a guess button is clicked.
   - Displays 8 selectable color buttons.
   - Selecting a color closes the picker and applies it to the chosen guess button.

---

## Rules
- No duplicate colors are allowed in a single guess.
- Players may change selected colors before submitting a guess.
- The submit (arrow) button is only enabled once all colors in the row are chosen.
- Only the active guess row is enabled for input.
- The game ends when:
  - The player guesses the exact sequence, or
  - The player runs out of guesses.
- At the end of the game, the correct sequence is revealed.

---

## Implementation Details
- **Logic Layer** – Generates the secret sequence, validates guesses, and calculates feedback.
- **UI Layer** – Handles:
  - Display and enabling/disabling of controls.
  - Opening and closing of the color picker window.
  - Feedback presentation to the player.

---

## How to Run
1. Open the solution in Visual Studio.
2. Set the project as the startup project.
3. Build (`Ctrl+Shift+B`) and run (`F5`).
4. Choose the maximum number of guesses and start playing.

---

## Features
- Clean and intuitive graphical interface.
- Interactive color selection.
- Real-time feedback after each guess.
- Configurable difficulty through adjustable guess limits.
