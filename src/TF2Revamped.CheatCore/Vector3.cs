using System;

namespace TF2Revamped.CheatCore;

public struct Vector3
{
    public float X, Y, Z;

    public Vector3(float x, float y, float z) { X = x; Y = y; Z = z; }

    public static Vector3 Zero => new(0, 0, 0);

    public float DistanceTo(Vector3 other)
    {
        float dx = X - other.X, dy = Y - other.Y, dz = Z - other.Z;
        return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public Vector3 AngleTo(Vector3 target)
    {
        float dx = target.X - X, dy = target.Y - Y, dz = target.Z - Z;
        float hyp = (float)Math.Sqrt(dx * dx + dy * dy);
        return new Vector3
        {
            X = (float)(-Math.Atan2(dz, hyp) * 180 / Math.PI),
            Y = (float)(Math.Atan2(dy, dx) * 180 / Math.PI),
            Z = 0
        };
    }

    public float Length => (float)Math.Sqrt(X * X + Y * Y + Z * Z);

    public Vector3 Normalized()
    {
        float len = Length;
        if (len < 0.0001f) return Zero;
        return new Vector3(X / len, Y / len, Z / len);
    }

    public void Clamp()
    {
        X = Math.Max(-89f, Math.Min(89f, X));
        Y = Math.Max(-180f, Math.Min(180f, Y));
        Z = 0;
    }

    public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static Vector3 operator *(Vector3 a, float s) => new(a.X * s, a.Y * s, a.Z * s);
    public static Vector3 operator /(Vector3 a, float s) => new(a.X / s, a.Y / s, a.Z / s);
    public static bool operator ==(Vector3 a, Vector3 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z;
    public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
    public override bool Equals(object obj) => obj is Vector3 v && this == v;
    public override int GetHashCode() => X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
}
