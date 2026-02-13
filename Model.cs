using System;
using System.Collections.Generic;
using System.Linq;

public class SudokuishModel
{
    public int[,] matrix = new int[4, 6]; // 4 rows x 6 columns
    private const int MinCandidate = 1;
    private const int MaxCandidate = 6;

    public SudokuishModel()
    {
        FillMatrix(); // Initialize the matrix with default values (e.g., 0)        
    }

    void FillMatrix()
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] = 0; // Initialize all cells to 0
            }
        }
    }
    
    public (UniqueSet, int) isLegal()
    {
        // Check each UniqueSet only contains unique values (ignoring zeros)
        foreach (UniqueSet set in Enum.GetValues(typeof(UniqueSet)))
        {
            if (set == UniqueSet.None)
            {
                continue;
            }

            HashSet<int> seen = new HashSet<int>();
            foreach (int value in GetSeries(set))
            {
                if (value != 0)
                {
                    if (seen.Contains(value))
                    {
                        // returrns to position where duplicate found and which value
                        return  (set, value);
                    }
                    seen.Add(value);
                }
            }
        }

        return (UniqueSet.None, 0);
    }

    // Returns the values that belong to this series.
    public IEnumerable<int> GetSeries(UniqueSet set) =>
        GetSeriesCoordinates(set).Select(coord => matrix[coord.Row, coord.Col]);

    public IEnumerable<(int Row, int Col)> GetSeriesCoordinates(UniqueSet set) => set switch
    {
        UniqueSet.OneH => GetRowCoordinates(0),
        UniqueSet.TwoH => GetRowCoordinates(1),
        UniqueSet.ThreeH => GetRowCoordinates(2),
        UniqueSet.FourH => GetRowCoordinates(3),
        UniqueSet.OneV => GetColumnCoordinates(0),
        UniqueSet.TwoV => GetColumnCoordinates(1),
        UniqueSet.ThreeV => GetColumnCoordinates(2),
        UniqueSet.FourV => GetColumnCoordinates(3),
        UniqueSet.TopT => GetTopCoordinates(),
        UniqueSet.LeftT => GetLeftCoordinates(),
        UniqueSet.RightT => GetRightCoordinates(),
        UniqueSet.BottomT => GetBottomCoordinates(),
        _ => throw new NotSupportedException($"Unique set {set} is not supported.")
    };

    private IEnumerable<(int Row, int Col)> GetRowCoordinates(int row)
    {
        for (int col = 0; col < matrix.GetLength(1); col++)
        {
            yield return (row, col);
        }
    }

    private IEnumerable<(int Row, int Col)> GetColumnCoordinates(int col) => col switch
    {
        0 => new (int, int)[]
        {
            (0, 0),
            (0, 1),
            (1, 0),
            (2, 0),
            (3, 0),
            (3, 1)
        },
        1 => new (int, int)[]
        {
            (0, 2),
            (1, 1),
            (1, 2),
            (2, 1),
            (2, 2),
            (3, 2)
        },
        2 => new (int, int)[]
        {
            (0, 3),
            (1, 3),
            (1, 4),
            (2, 3),
            (2, 4),
            (3, 3)
        },
        3 => new (int, int)[]
        {
            (0, 4),
            (0, 5),
            (1, 5),
            (2, 5),
            (3, 4),
            (3, 5)
        },
        _ => throw new ArgumentOutOfRangeException(nameof(col), "Column index out of range.")
    };

    public BruteForceResult BruteForceSolve()
    {
        var legality = isLegal();
        if (legality.Item1 != UniqueSet.None)
        {
            return new BruteForceResult(false, 0, $"Matrix starts illegal in set {legality.Item1} (value {legality.Item2}).");
        }

        var originalState = (int[,])matrix.Clone();
        var lockedMask = BuildLockedMask();
        int placements = 0;

        bool solved = SolveCell(0, 0, lockedMask, ref placements);
        if (!solved)
        {
            matrix = originalState;
            return new BruteForceResult(false, placements, "No legal arrangement found.");
        }

        return new BruteForceResult(true, placements, null);
    }

    private bool[,] BuildLockedMask()
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        var locked = new bool[rows, cols];
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                locked[row, col] = matrix[row, col] != 0;
            }
        }
        return locked;
    }

    private bool SolveCell(int row, int col, bool[,] locked, ref int placements)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        if (col >= cols)
        {
            return SolveCell(row + 1, 0, locked, ref placements);
        }

        if (row >= rows)
        {
            return true;
        }

        if (locked[row, col])
        {
            return SolveCell(row, col + 1, locked, ref placements);
        }

        for (int candidate = MinCandidate; candidate <= MaxCandidate; candidate++)
        {
            matrix[row, col] = candidate;
            placements++;

            if (isLegal().Item1 == UniqueSet.None && SolveCell(row, col + 1, locked, ref placements))
            {
                return true;
            }
        }

        matrix[row, col] = 0;
        return false;
    }

    private IEnumerable<(int Row, int Col)> GetTopCoordinates() => new (int, int)[]
    {
        (0, 1),
        (0, 2),
        (0, 3),
        (0, 4),
        (1, 2),
        (1, 3)
    };

    private IEnumerable<(int Row, int Col)> GetLeftCoordinates() => new (int, int)[]
    {
        (0, 0),
        (1, 0),
        (1, 1),
        (2, 0),
        (2, 1),
        (3, 0)
    };

    private IEnumerable<(int Row, int Col)> GetRightCoordinates() => new (int, int)[]
    {
        (0, 5),
        (1, 4),
        (1, 5),
        (2, 4),
        (2, 5),
        (3, 5)
    };

    private IEnumerable<(int Row, int Col)> GetBottomCoordinates() => new (int, int)[]
    {
        (2, 2),
        (2, 3),
        (3, 1),
        (3, 2),
        (3, 3),
        (3, 4)
    };
}

public record BruteForceResult(bool Solved, int PlacementsTried, string? FailureReason);

public enum UniqueSet
{
    OneH,
    TwoH,
    ThreeH,
    FourH,
    OneV,
    TwoV,
    ThreeV,
    FourV,
    TopT,
    LeftT,
    RightT,
    BottomT,
    None
}
