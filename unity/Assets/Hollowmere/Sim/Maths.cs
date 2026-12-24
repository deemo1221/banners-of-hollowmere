using System;

namespace Hollowmere.Sim
{
  /// <summary>Sines and the like from plain arithmetic. The ones built into Windows can differ in the last digit from one PC to the next, and in an online game that is enough to make two PCs drift apart.</summary>
  public static class Maths
  {
    const double Quarter = Math.PI / 2, Ln2 = 0.69314718055994530942;

    public static float Sin(float x) => (float)Wave(x, 0);
    public static float Cos(float x) => (float)Wave(x, 1);

    static double Wave(double x, int shift)
    {
      double turns = Math.Floor(x / Quarter + .5), r = x - turns * Quarter, q = r * r;
      long side = ((long)turns + shift) & 3;
      double v = (side & 1) == 0
        ? r * (1 - q / 6 * (1 - q / 20 * (1 - q / 42 * (1 - q / 72 * (1 - q / 110 * (1 - q / 156))))))
        : 1 - q / 2 * (1 - q / 12 * (1 - q / 30 * (1 - q / 56 * (1 - q / 90 * (1 - q / 132 * (1 - q / 182))))));
      return side < 2 ? v : -v;
    }

    public static float Exp(float x) => (float)Raise(x);

    static double Raise(double x)
    {
      if (x < -700) return 0;
      if (x > 700) return double.PositiveInfinity;
      double k = Math.Floor(x / Ln2 + .5), r = x - k * Ln2, sum = 1;
      for (int i = 13; i > 0; i--) sum = 1 + sum * r / i;
      return sum * BitConverter.Int64BitsToDouble(((long)k + 1023) << 52);
    }

    static double Log(double x)
    {
      long bits = BitConverter.DoubleToInt64Bits(x);
      int power = (int)(bits >> 52) - 1023;
      double m = BitConverter.Int64BitsToDouble(bits & 0xFFFFFFFFFFFFFL | 1023L << 52); // 1 to 2
      if (m > 1.5) { m /= 2; power++; }
      double s = (m - 1) / (m + 1), q = s * s, sum = 0;
      for (int i = 23; i > 0; i -= 2) sum = sum * q + 1.0 / i;
      return 2 * s * sum + power * Ln2;
    }

    /// <summary>For x of 0 or more.</summary>
    public static float Pow(float x, float y) => y == 0 ? 1 : x <= 0 ? 0 : (float)Raise(y * Log(x));

    public static float Atan2(float y, float x)
    {
      double a = Math.Abs((double)x), b = Math.Abs((double)y), big = Math.Max(a, b);
      if (big == 0) return 0;
      double t = Math.Min(a, b) / big, add = 0;
      if (t > .41421356) { t = (t - 1) / (t + 1); add = Math.PI / 4; }
      double q = t * t, sum = 0;
      for (int i = 27; i > 0; i -= 2) sum = 1.0 / i - sum * q;
      double angle = add + t * sum;
      if (b > a) angle = Quarter - angle;
      if (x < 0) angle = Math.PI - angle;
      return (float)(y < 0 ? -angle : angle);
    }
  }
}
