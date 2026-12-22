using System.Numerics;

namespace Pzl.Tools.Numbers;

public readonly record struct Rational(BigInteger Num, BigInteger Den)
{
    public static implicit operator Rational(int value) => new(value, 1);

    public bool IsZero => Num.IsZero;

    public static Rational Of(BigInteger num, BigInteger den)
    {
        if (den.Sign < 0)
        {
            num = -num;
            den = -den;
        }

        var gcd = BigInteger.GreatestCommonDivisor(num, den);
        return new Rational(num / gcd, den / gcd);
    }

    public static Rational operator -(Rational a) => new(-a.Num, a.Den);

    public static Rational operator +(Rational a, Rational b) => Of(a.Num * b.Den + b.Num * a.Den, a.Den * b.Den);

    public static Rational operator -(Rational a, Rational b) => Of(a.Num * b.Den - b.Num * a.Den, a.Den * b.Den);

    public static Rational operator *(Rational a, Rational b) => Of(a.Num * b.Num, a.Den * b.Den);

    public static Rational operator /(Rational a, Rational b) => Of(a.Num * b.Den, a.Den * b.Num);

    public override string ToString() => Den.IsOne ? Num.ToString() : $"{Num}/{Den}";
}