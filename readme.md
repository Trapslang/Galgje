# Hangman

A classic Hangman word-guessing game built with C# as a Console Application.

## About the Project

Hangman is a simple word-guessing game where players try to discover a hidden word by guessing individual letters. Every incorrect guess adds another part to the hangman's drawing.

The game features three difficulty levels, each offering a different number of lives.

## Features

- **Three difficulty levels** – Choose between Easy, Medium and Hard.
- **Dynamic hangman drawing** – Every incorrect guess adds a new part to the drawing.
- **Letter validation** – Get notified when you enter a letter you have already guessed.
- **Hidden word** – Discover the word one letter at a time.
- **Console-based gameplay** – Play directly in the Windows terminal.

## Difficulty Levels

| Difficulty | Lives |
|:---:|:---:|
| Easy | 8 |
| Medium | 5 |
| Hard | 3 |

## How to Play

1. Start the application.
2. Select your preferred difficulty level.
3. A random word will be selected.
4. Enter a letter to guess.
5. Correct guesses reveal the matching letters in the word.
6. Incorrect guesses add another part to the hangman drawing and cost you one life.
7. Guess the complete word before running out of lives to win!

**Important:** There is no overview of previously guessed letters, so you will have to remember which letters you have already tried.

## Technologies Used

- C#
- .NET
- Console Application

## Installation & Running

1. Clone this repository:

   ```bash
   git clone https://github.com/Trapslang/Galgje.git
   ```

2. Open the project in Visual Studio.

3. Build and run the application.

Alternatively, run it through the terminal:

```bash
dotnet run
```

## Developer

**Trapslang Studios**

Developed as a C# programming project.

[GitHub – Trapslang](https://github.com/Trapslang)
