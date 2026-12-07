using System.Text;

namespace Project;

public record Point(int X, int Y) : IComparable<Point> {
    public int CompareTo(Point? other) {
        if (other is null) return 1;

        int c = X.CompareTo(other.X);
        if (c != 0) return c;

        return Y.CompareTo(other.Y);
    }

    public static bool operator <(Point a, Point b) => a.CompareTo(b) < 0;
    public static bool operator >(Point a, Point b) => a.CompareTo(b) > 0;
    public static bool operator <=(Point a, Point b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Point a, Point b) => a.CompareTo(b) >= 0;
}
