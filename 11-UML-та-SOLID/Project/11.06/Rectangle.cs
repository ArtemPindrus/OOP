namespace Project;

public sealed record Rectangle : Shape {
    public double Width { get; }
    public double Height { get; }
    public override double Area => Width * Height;

    public Rectangle(double width, double height) {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;
    }

    public Rectangle WithWidth(double width) => new(width, Height);
    public Rectangle WithHeight(double height) => new(Width, height);
}
