# ✊ Rock Paper Scissors

A 2D Rock-Paper-Scissors game developed using **Unity** and **C#**. The game allows players to compete against a computer opponent by choosing Rock, Paper, or Scissors.

The project demonstrates fundamental game development concepts, including game logic, UI management, scene navigation, player interaction, and score tracking.

## 🎮 Game Demo

**Game Title:** Rock Paper Scissors  
**Game Engine:** Unity  
**Programming Language:** C#  
**Platform:** PC (Unity-supported desktop platforms)

### Gameplay Overview

The player competes against the CPU in a classic Rock-Paper-Scissors match.

- Choose Rock, Paper, or Scissors.
- The CPU makes its own selection.
- The game compares both choices and determines the round result.
- Player and CPU scores are displayed.
- The game displays the final winner on the Game Over screen.

### Game Rules

| Player Choice | Beats |
|---|---|
| ✊ Rock | Scissors |
| ✋ Paper | Rock |
| ✌️ Scissors | Paper |

- Rock beats Scissors.
- Scissors beats Paper.
- Paper beats Rock.
- Matching choices result in a draw.

## ✨ Features

- **Main Menu:** Starting point for the game.
- **How to Play:** Instructions explaining the game rules.
- **Player Interaction:** Choose between Rock, Paper, and Scissors.
- **CPU Opponent:** Automatically selects a move.
- **Round System:** Tracks the progress of the match.
- **Score Tracking:** Displays player and CPU scores.
- **Result Display:** Shows the outcome of each round.
- **Game Over Screen:** Displays the final result and winner.
- **Scene Navigation:** Moves between the menu, gameplay, and game-over scenes.

## 🕹️ Game Scenes

The project contains three main Unity scenes:

| Scene | Description |
|---|---|
| `MenuScene` | Main menu and game entry point. |
| `GameScene` | Main gameplay, player choices, CPU choices, and score display. |
| `GameOverScene` | Displays the final game result and winner. |

### Scene Flow

`MenuScene` → `GameScene` → `GameOverScene`

## 📂 Project Structure

```text
RPS_Project/
│
├── Assets/
│   ├── Audio/
│   ├── Prefabs/
│   ├── Scenes/
│   │   ├── MenuScene.unity
│   │   ├── GameScene.unity
│   │   └── GameOverScene.unity
│   │
│   ├── Scripts/
│   │   ├── GameManager.cs
│   │   ├── UIManager.cs
│   │   ├── SceneController.cs
│   │   └── RPS_Game_Demo.cs
│   │
│   ├── Settings/
│   └── TextMesh Pro/
│
├── ProjectSettings/
│
└── README.md
```

## 💻 Scripts and Responsibilities

| Script | Responsibility |
|---|---|
| `GameManager.cs` | Handles the core Rock-Paper-Scissors game logic, player selections, CPU selections, and game flow. |
| `UIManager.cs` | Manages UI elements, score updates, round information, results, choice buttons, and game-over information. |
| `SceneController.cs` | Handles navigation between different game scenes. |
| `RPS_Game_Demo.cs` | Contains the Rock-Paper-Scissors demonstration script. |

## 🛠️ Technologies Used

- **Unity** – Game development engine.
- **C#** – Main programming language.
- **TextMesh Pro** – UI text rendering.
- **Unity UI** – Buttons, panels, and interface elements.
- **Unity Scene Management** – Scene navigation.

## 🚀 How to Run the Project

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Choose the downloaded `RPS_Project` folder.
5. Open the project using a compatible Unity Editor version.
6. Open `MenuScene` from `Assets/Scenes/`.
7. Press the **Play** button in Unity to start the game.

## 📸 Screenshots and Gameplay Demo

Screenshots and gameplay recordings can be added here to demonstrate:

- Main Menu
- Gameplay Screen
- Player and CPU Choices
- Round Results
- Game Over Screen

## 🎯 Learning Objectives

This project was developed to practice and demonstrate:

- Understanding Unity Editor and project structure.
- Implementing game logic using C#.
- Working with Unity UI and button events.
- Managing multiple scenes.
- Handling player input and CPU decisions.
- Organizing scripts using separate responsibilities.

## 👨‍💻 Project Information

**Project:** Rock Paper Scissors  
**Engine:** Unity  
**Language:** C#  
**Repository:** `week5_practise`

---

*Developed as a Unity game development practice project.*
