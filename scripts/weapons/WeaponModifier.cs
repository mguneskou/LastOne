namespace BridgeShooter.Weapons;

public readonly record struct WeaponModifier(string Name, float Magnitude, double DurationSeconds = 0);
