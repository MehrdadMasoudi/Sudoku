# Sudoku

A Sudoku game for Windows and Android, built in Unity.
Every puzzle is generated in the game and has exactly one solution.

## Features
Seeded procedural generator, several difficulty levels, and a daily puzzle.
Classic mode (undo, erase, check) and Strict mode (3 mistakes and you lose).
Pencil notes, hints, timer, highlighting, and pause.

## Structure
`Core` is plain C# (board, validator, solver, generator), `Game` holds the game state, and `UI` only draws it.
Each layer only knows the one below it: UI, then Game, then Core.

## Tests
EditMode tests cover Core and Game. Run them in Window > General > Test Runner.

## Releases
GitHub Actions runs the tests and builds Windows with GameCI.
Push a tag like `v1.0.0`, or run the workflow manually and enter a version.

## Assets
Icons by [Kenney](https://kenney.nl/assets/game-icons) (CC0).
