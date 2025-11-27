namespace Tumakov12.Classes
{
    public class Rational : IComparable<Rational>
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0) throw new ArgumentException("Знаменатель не может быть 0");
            Numerator = numerator;
            Denominator = denominator;
            Normalize();
        }
        private void Normalize()
        {
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
            var g = Gcd(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= g;
            Denominator /= g;
        }
        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                var t = b;
                b = a % b;
                a = t;
            }
            return a == 0 ? 1 : a;
        }
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
        public override bool Equals(object? obj)
        {
            if (obj is not Rational other)
            {
                return false;
            }
            return Numerator == other.Numerator && Denominator == other.Denominator;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }
        public int CompareTo(Rational? other)
        {
            if (other == null)
            {
                return 1;
            }
            var left = Numerator * other.Denominator;
            var right = other.Numerator * Denominator;
            return left.CompareTo(right);
        }
        public static Rational operator +(Rational left, Rational right)
        {
            return new Rational(left.Numerator * right.Denominator + right.Numerator * left.Denominator,
                left.Denominator * right.Denominator);
        }
        public static Rational operator -(Rational left, Rational right)
        {
            return new Rational(left.Numerator * right.Denominator - right.Numerator * left.Denominator,
                left.Denominator * right.Denominator);
        }
        public static Rational operator *(Rational left, Rational right)
        {
            return new Rational(left.Numerator * right.Numerator, left.Denominator * right.Denominator);
        }
        public static Rational operator /(Rational left, Rational right)
        {
            return new Rational(left.Numerator * right.Denominator, left.Denominator * right.Numerator);
        }
        public static Rational operator %(Rational left, Rational right)
        {
            var div = left / right;
            var whole = div.Numerator / div.Denominator;
            return left - new Rational(whole, 1) * right;
        }
        public static Rational operator ++(Rational value)
        {
            return new Rational(value.Numerator + value.Denominator, value.Denominator);
        }
        public static Rational operator --(Rational value)
        {
            return new Rational(value.Numerator - value.Denominator, value.Denominator);
        }
        public static bool operator ==(Rational? left, Rational? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }
            if (left is null || right is null)
            {
                return false;
            }
            return left.Equals(right);
        }
        public static bool operator !=(Rational? left, Rational? right)
        {
            return !(left == right);
        }
        public static bool operator <(Rational left, Rational right)
        {
            return left.CompareTo(right) < 0;
        }
        public static bool operator >(Rational left, Rational right)
        {
            return left.CompareTo(right) > 0;
        }
        public static bool operator <=(Rational left, Rational right)
        {
            return left.CompareTo(right) <= 0;
        }
        public static bool operator >=(Rational left, Rational right)
        {
            return left.CompareTo(right) >= 0;
        }
        public static implicit operator Rational(int value)
        {
            return new Rational(value, 1);
        }
        public static implicit operator Rational(float value)
        {
            return new Rational((int)(value * 1000), 1000);
        }
        public static explicit operator float(Rational value)
        {
            return (float)value.Numerator / value.Denominator;
        }
        public static explicit operator int(Rational value)
        {
            return value.Numerator / value.Denominator;
        }
    }
}
