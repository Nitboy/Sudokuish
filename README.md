# Sudokuish

Sudokuish is a .NET 9 Blazor Server app for editing and solving a custom 4x6 number puzzle.

The app lets you:
- enter values (`0` to `6`) in a 4x6 matrix
- load a `medium` puzzle from `https://www.immer.co/spil/sudokuish/mellem`
- load a `hard` puzzle from `https://www.immer.co/spil/sudokuish/svaer`
- validate legality against predefined unique sets
- inspect each set as a series
- run a brute-force solver that fills empty cells

## Requirements

- .NET SDK 9.0+

## Run Locally

```bash
dotnet restore
dotnet run
```

Then open the local URL shown in the terminal (typically `https://localhost:xxxx`).

## Lookup Import

Use these buttons in the UI:
- `Load Medium`
- `Load Hard`

The app loads the puzzle matrix from Immer lookup data and maps empty cells to `0`.

## Puzzle Rules (Current Implementation)

Non-zero values must be unique within each of these 6-cell sets:
- 4 horizontal sets (`OneH` through `FourH`)
- 4 shaped vertical sets (`OneV` through `FourV`)
- 4 T-style sets (`TopT`, `LeftT`, `RightT`, `BottomT`)

`0` is treated as empty and ignored by legality checks.

## Project Structure

- `Program.cs`: app startup and Blazor configuration
- `Components/Pages/Home.razor`: UI and page actions
- `Model.cs`: puzzle model, legality checks, and brute-force solver
- `wwwroot/`: static assets
