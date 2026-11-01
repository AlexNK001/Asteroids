using System;

public sealed class Config
{
    public Config(SpeedConfig speed, RotationConfig rotation, FieldBoundaryConfig fieldBoundary, PriceConfig price)
    {
        Speed = speed ?? throw new ArgumentNullException(nameof(speed));
        Rotation = rotation ?? throw new ArgumentNullException(nameof(rotation));
        FieldBoundary = fieldBoundary ?? throw new ArgumentNullException(nameof(fieldBoundary));
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }

    public SpeedConfig Speed { get; }
    public RotationConfig Rotation { get; }
    public FieldBoundaryConfig FieldBoundary { get; }
    public PriceConfig Price { get; }
}