# 🎰 Slot Machine Game – Unity

## 📌 Overview

A 2D Slot Machine Game developed in Unity using C# as part of a game development assignment. The project focuses on implementing a modular, data-driven slot machine system with structured code architecture, randomized outcomes, reel animations, and wallet management.

The game features three spinning reels, configurable symbol probabilities, betting mechanics, and a payout system based on winning combinations.

## 🛠️ Technologies Used

- Unity Engine
- C#
- ScriptableObjects
- Object-Oriented Programming (OOP)
- Git & GitHub

## 🎮 Implemented Features

### Core Game Systems
- Modular project architecture with separated responsibilities.
- Defined game states and symbol types using enums.
- Implemented structured spin result data handling.
- Created a ScriptableObject-based Symbol Database.
- Implemented wallet and betting management systems.
- Integrated game flow and spin control management.
- Added bet validation and balance deduction logic.

### Randomization & Winning System
- Configurable symbol probabilities.
- Defined payout multipliers for individual symbols.
- Implemented randomized reel outcomes.
- Added winning combination detection.
- Implemented payout calculation based on matching symbols.

### Reel & Animation System
- Created reusable symbol prefabs.
- Configured symbol data assets.
- Set up three independent reels using `RectMask2D`.
- Implemented vertical symbol strip population.
- Added continuous vertical reel movement and looping.
- Coordinated reel spin-up and staggered stopping.
- Synchronized reel stopping with the selected spin results.

### User Interface
- Designed the slot machine interface.
- Added balance display.
- Implemented bet increase and decrease controls.
- Added an interactive spin button.
- Configured UI feedback for game results.

## 📁 Project Structure

The project follows a modular folder structure to maintain separation of concerns and make future development easier.

```text
Assets/
├── Animations/
├── Prefabs/
├── Scenes/
├── Scripts/
│   ├── Core/
│   ├── Data/
│   ├── Managers/
│   ├── Reels/
│   └── UI/
├── ScriptableObjects/
├── Sprites/
└── UI/
```

## 🧠 Development Approach

The project was developed in phases, starting with the foundational data architecture before moving into the core gameplay systems.

1. **Foundation:** Established enums, data structures, and ScriptableObject-based symbol management.
2. **Game Logic:** Implemented wallet management, betting, balance validation, and game state management.
3. **Randomization:** Configured symbol probabilities, spin results, and payout multipliers.
4. **Reel Setup:** Created three masked reels with reusable symbol prefabs and dynamic symbol population.
5. **Reel Mechanics:** Implemented continuous spinning, looping, and coordinated reel stopping.
6. **UI Integration:** Connected the gameplay systems with the slot machine interface and player controls.

The main development focus was to keep gameplay logic independent from visual presentation, making individual systems easier to maintain, test, and extend.

## ▶️ How to Run

### Run Through Unity
1. Clone or download this repository.
2. Open the project using Unity Hub.
3. Open the main game scene.
4. Press Play in the Unity Editor.

### Run the WebGL Build
1. Open the WebGL build using the provided hosting link.
2. Wait for the game to load.
3. Use the betting controls to select your bet.
4. Press the Spin button to start the reels.
5. Match all three symbols to achieve a winning combination.

*Note: WebGL builds should be hosted on a compatible web server rather than opened directly from the local file system.*

## ✨ Future Improvements

- Additional symbol types and winning combinations.
- Bonus rounds and special symbols.
- Sound effects and improved visual feedback.
- More advanced reel animations and effects.
- Additional gameplay features and UI polish.

## 👨‍💻 Author

**Shobhit Negi**

Game Developer | Unity & Unreal Engine

*Developed as part of the Unity Slot Game Assignment.*
