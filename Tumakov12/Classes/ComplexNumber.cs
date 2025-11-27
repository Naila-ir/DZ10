namespace Tumakov12.Classes
{
    public class ComplexNumber
    {
        public double Real { get; }
        public double Imag { get; }
        public ComplexNumber(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }
        public override string ToString()
        {
            var sign = Imag >= 0 ? "+" : "-";
            return $"{Real} {sign} {Math.Abs(Imag)}i";
        }
        public override bool Equals(object? obj)
        {
            if (obj is not ComplexNumber other) return false;
            return Real.Equals(other.Real) && Imag.Equals(other.Imag);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Real, Imag);
        }
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imag + b.Imag);
        }
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imag - b.Imag);
        }
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real * b.Real - a.Imag * b.Imag, a.Real * b.Imag + a.Imag * b.Real);
        }
        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }
        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }
    }
}
