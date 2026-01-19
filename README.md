# The Trials of Harap-Alb

An educational mini-game collection based on **"The Story of Harap-Alb"** (*Povestea lui Harap-Alb*) by Ion Creangă (1877).

This project was originally created as a **book trailer** for a high-school project in 2021, and was later expanded into a full set of interactive mini-games. The codebase was refactored and reorganized in 2026.

## Purpose

The goal of this project is to help students engage with the classic Romanian fairy tale through interactive gameplay. Each mini-game represents a key scene or trial from the story, reinforcing the narrative, characters, and themes in an engaging way.

## About the Story

"The Story of Harap-Alb" is one of Romania's most beloved fairy tales. It follows a young prince who is tricked by a bald villain (Spânul) into becoming his servant. Throughout the story, the prince must complete seemingly impossible tasks to earn his freedom and prove his worth. Along the way, he receives help from magical companions with extraordinary abilities.

**Main Themes:**
- Good vs. evil
- The importance of kindness and helping others
- Perseverance through difficult challenges
- The consequences of breaking promises

## Conference Presentations

### PCID Sibiu 2021

This project was presented at **PCID** (*Programare, Comunicare, Imaginație, Design*), the National Conference on Informatics for Students, organized by the Department of Mathematics and Computer Science at **Lucian Blaga University of Sibiu**, Romania.

PCID brings together high-school students from across Romania to present original software applications covering topics such as software development, multimedia, game design, educational software, and more. Projects undergo a blind peer-review process, and top submissions are recognized with awards.

### ICDD International Conference

Following the presentation at PCID, this project was invited to participate in **ICDD** (*International Conference on Applied Informatics: Imagination, Creativity, Design, Development*), an international academic conference also organized by Lucian Blaga University of Sibiu.

For ICDD, the project was presented with:
- **Video documentation** demonstrating gameplay and features
- **Academic paper** describing the project objectives, implementation, and educational value
- **Poster presentation** summarizing the design and key features

## Mini-Games

### Single Player

| Game | Description |
|------|-------------|
| **Castle Trial** | A spot-the-differences puzzle. Two similar images of the Emperor's castle are displayed side by side. Find and click on all the differences between them to complete the trial. |
| **Horse Trial** | The prince must choose the right horse from the stable. Players are shown horses with letters and must arrange them in alphabetical order by clicking them in the correct sequence. |
| **Bridge Trial** | A sliding puzzle game representing the magical bridge. Rearrange the scrambled tiles to form the complete image by sliding pieces into the empty space. |
| **Island Trial** | A dialogue-based story game set on the island where the prince meets Baba Cloanța (the old witch). Make choices in conversations to progress through the scene. |
| **Bear Trial** | A math challenge set in the enchanted garden. Answer arithmetic questions correctly to help the prince gather magical lettuce while avoiding the bear. |
| **Deer Trial** | A memory and matching game. The prince must catch the enchanted deer by matching pairs of deer images. |
| **Running Trial** | A reflex-based challenge. React quickly to on-screen prompts as the prince races through obstacles. |
| **Helpers Trial** | A character identification quiz. Videos of the magical helpers (Ochilă, Flămânzilă, Setilă, Gerilă, Păsări-Lăți-Lungila) are shown, and the player must correctly identify each one. |
| **Escape Trial** | A maze navigation game. Guide the prince through the labyrinth of the Brass House (Casa de Aramă) to escape. |
| **Watcher Trial** | A nature knowledge quiz based on the forest scenes. Answer questions about animals and nature to help the bird character. |
| **Bald Man Trial** | A reaction time challenge. The villain Spânul appears randomly and the player must click on him as fast as possible. |

### Multiplayer (2 Players)

| Game | Description |
|------|-------------|
| **Lightning Trial** | A speed competition. Two players compete to answer questions faster than their opponent. |
| **Hangman Trial** | Classic word guessing game. One player thinks of a word, and the other tries to guess it letter by letter before the hangman is complete. |
| **Tic-Tac-Toe** | The classic X and O game. Two players take turns marking spaces on a 3x3 grid, trying to get three in a row. |
| **Weapons Trial** | A whack-a-mole style game. Two players compete to hit targets that appear on screen. Player 1 uses a hammer, Player 2 uses an axe. The player with the most hits wins. |

## Requirements

- Windows 7 or later
- .NET Framework 4.7.2 or higher
- Visual Studio 2019 or 2022 (for development)

## Getting Started

1. Clone this repository
2. Open `HarapAlbTrials.sln` in Visual Studio
3. Build the solution (Ctrl+Shift+B)
4. Run the `TheTrialsOfHarapAlb` project

## Project Structure

```
src/
├── App/
│   ├── TheTrialsOfHarapAlb/    # Main menu and launcher
│   └── Trailer/                 # Original book trailer video player
└── Trials/
    ├── GameMenu/                # Single-player game selection
    ├── MultiplayerMenu/         # Multiplayer game selection
    ├── BaldManTrial/
    ├── BearTrial/
    ├── BridgeTrial/
    ├── CastleTrial/
    ├── DeerTrial/
    ├── EscapeTrial/
    ├── HangmanTrial/
    ├── HelpersTrial/
    ├── HorseTrial/
    ├── IslandTrial/
    ├── LightningTrial/
    ├── RunningTrial/
    ├── TicTacToeTrial/
    ├── WatcherTrial/
    └── WeaponsTrial/
```

## Screenshots

*Coming soon*
