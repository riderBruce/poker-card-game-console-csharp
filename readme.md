# Poker Card Game (C# Console)

A console-based poker-style card game that simulates rounds between a user and a computer using object-oriented design.

## Overview

This project implements a simple card game using multiple collaborating classes such as `Card`, `Deck`, `Hand`, `Player`, and `Game`.  
The focus of the project is not UI, but **class relationships, responsibility separation, and game flow control**.

Each round:

- Cards are shuffled and dealt
- The user chooses to play or fold
- Hands are evaluated
- Balances are updated
- The game continues until a player loses or the user quits

## Features

- Card deck generation with shuffle (Fisher–Yates algorithm)
- Dealing cards evenly to multiple players
- Hand evaluation (Straight Flush, Royal Flush, or normal)
- game loop with round tracking
- User interaction (Play / Fold / Continue / Quit)
- Balance tracking and game summary output

## Class Design

- **Card**  
  Represents a single playing card (Rank + Suit).

- **Deck**  
  Creates, shuffles, and deals cards to players.

- **Hand**  
  Holds cards for a player and evaluates hand strength.

- **Player**  
  Stores player name, balance, and hand.

- **Game**  
  Controls the game flow, rounds, user input, and results.

Each class has a clear responsibility, and the game logic emerges from their interaction rather than being written in one place.

## Key Code Example

Hand evaluation is delegated to the `Hand` class, not the `Game`:

```csharp
public void Compute()
{
    if (Cards.Count != 3) { AbsoluteGrade = 0; return; }

    List<Card> arranged = Cards.OrderBy(c => c.Num).ToList();
    IsStraightFlush = CheckIsStraightFlush(arranged);
    IsRoyalFlush = CheckIsRoyalFlush(arranged);
    HandSummation = arranged.Sum(c => (int)c.Num);
    AbsoluteGrade = CalculateAbsoluteGrade();
}
```

This keeps evaluation logic encapsulated inside the Hand class.

## How to run

1. Open the project in Visual Studio (or run from the command line).
2. Run the program.
3. Follow the console prompts to play, fold, continue, or quit.
4. The game ends when a player’s balance reaches zero or the user quits.

## Status

Completed (school assignment and OOP practice project).

## Reflection

This project was really challenging, but I learned a lot about how classes relate to and interact with each other.

At first, managing the relationships between Game, Player, Hand, Deck, and Card felt overwhelming.
However, as the project came together, I began to understand how separating responsibilities across classes makes the overall system easier to reason about and extend.

This project helped me realize that object-oriented programming is not just about creating classes, but about designing clear relationships and data flow between them.

## Screenshot

![Play Game](screenshots/play.png)
![Finish Game](screenshots/finish.png)
