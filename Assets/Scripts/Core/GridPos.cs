using System;

// One square of the navigation grid: column x and row y.
public readonly struct GridPos : IEquatable<GridPos>
{
    public readonly int x;
    public readonly int y;

    public GridPos(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool Equals(GridPos other)
    {
        return x == other.x && y == other.y;
    }

    public override bool Equals(object obj)
    {
        return obj is GridPos other && Equals(other);
    }

    public override int GetHashCode()
    {
        return x * 7919 + y;
    }

    public override string ToString()
    {
        return "(" + x + ", " + y + ")";
    }

    // Straight-line distance in squares.
    public static float Distance(GridPos a, GridPos b)
    {
        float dx = a.x - b.x;
        float dy = a.y - b.y;
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }
}
