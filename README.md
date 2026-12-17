# Guess Quest – Number Guessing Game

A Windows desktop game where you guess a hidden number between 1 and 100. Built with C# and WPF.

## How to play
1. Enter your name and click **Start**.
2. Type a number from 1 to 100 and click **Guess**. The game tells you to go **higher** or **lower**.
3. You have 5 tries per round. Guessing correctly earns `tries left × 10` points and moves you up a level.
4. **Give Up** ends the round, **Restart** resets your score and level, and the music button turns background music on or off.

## Features
- Input validation for empty, non-numeric and out-of-range guesses
- Score, level and remaining-tries tracking
- Win and lose screens with sound effects and background music
- Layout adjusts when the window is maximized

## Built with
- C# / .NET 10
- WPF (Windows Presentation Foundation)

## Run it
**Requirements:** Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download), and Visual Studio with the *.NET desktop development* workload (optional).

- **Visual Studio:** open `GuessingGame.slnx` and press **F5**.
- **Command line:**
  ```bash
  dotnet run --project GuessingGame
  ```

## Project structure
```
GuessingGame/
├─ MainWindow.xaml       Game screen layout
├─ MainWindow.xaml.cs    Game logic, scoring and sound
├─ App.xaml              App entry point
└─ Assets/               Images and sound effects
```

## Author
Alois Salinas – BS Computer Engineering, Cebu Technological University
