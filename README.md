
# Hangman Game

A modern desktop Hangman game built with C#, .NET 8 and Windows Forms, focusing on object-oriented programming, separation of concerns and automated testing.

## Features

- Modern dark-themed user interface
- 300 English words and phrases across 10 categories
- Letter and full-word guessing
- Visual hangman drawing and remaining attempts indicator
- Input validation and duplicate guess detection
- Color-coded guessed letters
- Multiple rounds within a single game session
- Individual round scores and cumulative session scoring
- Persistent JSON-based leaderboard with the top 10 results
- Keyboard support
- Confirmation dialogs and error handling

## Technologies

- C#
- .NET 8
- Windows Forms
- xUnit
- JSON
- Git and GitHub

## Project Architecture

The application separates game logic, session management,
data persistence and user interface responsibilities.

| Component | Responsibility |
|---|---|
| HangmanGame.cs | Core game logic, guesses and scoring |
| GameSession.cs | Session management and cumulative scoring |
| Highscore.cs | Persistent JSON-based score storage |
| Form1.cs | User interface and user interaction |
| Words.txt | Word and category data |
| HangmanGame.Tests | Automated unit tests |

## Testing

The project includes 18 automated unit tests covering
game logic and session management.

Test coverage includes:

- Correct and incorrect guesses
- Input validation
- Duplicate guesses
- Game state transitions
- Score accumulation across multiple rounds
- Prevention of duplicate scoring
- Session initialization and reset
- Handling unfinished rounds

Manual regression testing was also performed to verify
the user interface and existing functionality after refactoring.

NuGet dependencies were audited and updated to resolve
identified security vulnerabilities.

## Getting Started

### Prerequisites

- Windows
- .NET 8 SDK

### Build the project

```powershell
dotnet restore
dotnet build
```

### Run the application

```powershell
dotnet run --project HangmanGame1.csproj
```

### Run automated tests

```powershell
dotnet test
```

### Check dependencies for known vulnerabilities

```powershell
dotnet list package --vulnerable --include-transitive
```

## Screenshots

### Gameplay
![Gameplay](screenshots/gameplay.png)

### Completed Round
![Completed Round](screenshots/round-completed.png)

### Leaderboard
![Leaderboard](screenshots/leaderboard.png)

### Save Score
![Save Score](screenshots/save-score.png)

## Project Background

Originally developed as a university project for an
Object-Oriented Programming course, the application was
later independently refactored and extended to improve
its architecture, maintainability, usability and testability.

## Author

Mia Matković

Computer Science student at FESB,
University of Split, Croatia.
