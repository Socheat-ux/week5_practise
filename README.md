# ✊ Rock – Paper – Scissors

A simple **2D Rock – Paper – Scissors game** developed using **Unity 6.3 LTS** as part of the Game Development course at the Cambodia Academy of Digital Technology (CADT).

Players choose Rock, Paper, or Scissors and compete against the computer. The game automatically determines the winner and keeps track of the scores.

## 🎮 Game Demo

**Watch the gameplay video:**

[▶ Watch Rock – Paper – Scissors Game Demo](https://drive.google.com/file/d/1QUQn3g1yRwrRSE1Qhk9YSeykHjzR_twM/view?usp=sharing)

## 🖼️ Game Screenshots

| Start Screen | Game Result |
|:---:|:---:|
| ![Game Start](Docs/expected/game_start.png) | ![Game Result](Docs/expected/game_result.png) |

## ✨ Features

- **Three Choices:** Rock, Paper, and Scissors.
- **Player vs Computer:** Play against a randomly generated computer choice.
- **Automatic Result Detection:** Determines whether the player wins, loses, or draws.
- **Score Tracking:** Keeps track of both player and computer scores.
- **Interactive UI:** Buttons allow players to select their choices.
- **Visual Feedback:** Displays both player and computer selections after each round.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| Unity 6.3 LTS | Game development engine |
| C# | Game logic and scripting |
| Unity UI (uGUI) | User interface |
| 2D Sprites | Game images and visual elements |
| Unity Event System | Button interactions |

## 📂 Project Structure

```text
Rock-Paper-Scissors/
├── Assets/
│   ├── Resources/
│   │   ├── Image/
│   │   ├── img_1.png
│   │   ├── img_2.png
│   │   ├── img_3.png
│   │   └── img_4.png
│   ├── Scenes/
│   │   └── GameScene.unity
│   └── Scripts/
│       ├── ButtonController.cs
│       └── GameController.cs
├── Docs/
│   └── expected/
│       ├── game_start.png
│       └── game_result.png
└── README.md
```

## 🎯 Game Rules

The game follows the traditional Rock – Paper – Scissors rules:

| Player Choice | Beats |
|---|---|
| 🪨 Rock | Scissors |
| 📄 Paper | Rock |
| ✂️ Scissors | Paper |

**Game outcomes:**
- If both players choose the same option → Draw.
- If the player's choice beats the computer → You Win!
- Otherwise → Computer Wins!

## 🚀 Getting Started

### Prerequisites

- Unity Hub
- Unity Editor 6000.3.8f1 (Unity 6.3 LTS)
- Git (optional, for cloning the repository)

### Installation

1. Clone this repository:

   ```bash
   git clone <YOUR_GITHUB_REPOSITORY_URL>
   ```

2. Open Unity Hub.
3. Select **Add → Add project from disk**.
4. Choose the cloned project folder.
5. Open the project using Unity 6000.3.8f1.
6. Open the scene:

   `Assets/Scenes/GameScene.unity`

7. Press **Play** to start playing.

## 🧠 What I Learned

Through this project, I practiced:

- Building 2D game interfaces using Unity UI.
- Working with GameObjects and Components.
- Handling button click events using Unity's Event System.
- Implementing conditional statements and random number generation in C#.
- Managing game states and player scores.
- Connecting UI elements with C# scripts.

## 👨‍💻 Author

**Lov Kimtech**

Computer Science Student  
Cambodia Academy of Digital Technology (CADT)

---

*Developed as part of the Game Development – Building a Basic 2D Game course.*
