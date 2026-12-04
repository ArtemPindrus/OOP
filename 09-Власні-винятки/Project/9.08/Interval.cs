using Project.Exceptions;

namespace Project;

public class Interval {
    public float Low {
        get;
        set {
            if (value > High) throw new InvariantException($"{nameof(Low)} should be less than {nameof(High)}");

            field = value;
        }
    } = float.MinValue;

    public float High {
        get;
        set {
            if (value < Low) throw new InvariantException($"{nameof(High)} should be greater than {nameof(Low)}");

            field = value;
        }
    } = float.MaxValue;

    public Interval(float low, float high) {
        Low = low;
        High = high;
    }

    public void Widen(float delta) {
        ArgumentNegativeException.ThrowIfNegative(delta);

        High += delta;
        Low -= delta;
    }

    public void Shift(float delta) {
        High += delta;
        Low += delta;
    }
}