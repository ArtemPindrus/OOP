namespace Project;

public sealed record Square : Shape {
    public double Side { get; }
    public override double Area => Side * Side;

    public Square(double side) {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(side);
        Side = side;
    }
}
