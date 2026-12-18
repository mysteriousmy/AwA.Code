using System;
using System.Numerics;

namespace WaylandDemo;

public readonly record struct Frame(double Position, double Opacity);

public sealed class Motion
{
    const double Duration = 0.85;

    public Frame Sample(TimeSpan elapsed)
    {
        var time = Math.Clamp(elapsed.TotalSeconds / Duration, 0, 1);
        var progress = EaseOut(time);
        var position = 64 * (1 - progress);
        var opacity = Math.Min(1, 2 * progress);
        return new Frame(position, opacity);
    }

    static double EaseOut(double time)
    {
        var rest = 1 - time;
        return 1 - rest * rest * rest;
    }

    public static Vector2 Interpolate(Vector2 from, Vector2 to, float time)
    {
        var progress = (float)EaseOut(Math.Clamp(time, 0, 1));
        return Vector2.Lerp(from, to, progress);
    }
}
