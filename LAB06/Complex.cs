namespace LAB06
{
    internal class Complex
    {
        private double real;
        private double imag;

        public double Real
        {
            get { return real; }
            set { real = value; }
        }

        public double Imag
        {
            get { return imag; }
            set { imag = value; }
        }

        public Complex(double real, double imag)
        {
            this.real = real;
            this.imag = imag;
        }

        public Complex(double real) : this(real, 0)
        {
        }

        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Real + b.Real, a.Imag + b.Imag);
        }

        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.Real - b.Real, a.Imag - b.Imag);
        }

        public static Complex operator *(Complex a, Complex b)
        {
            double newReal = a.Real * b.Real - a.Imag * b.Imag;
            double newImag = a.Real * b.Imag + a.Imag * b.Real;
            return new Complex(newReal, newImag);
        }

        public static Complex operator /(Complex a, Complex b)
        {
            double denominator = b.Real * b.Real + b.Imag * b.Imag;
            if (denominator == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно.");
            }

            double newReal = (a.Real * b.Real + a.Imag * b.Imag) / denominator;
            double newImag = (a.Imag * b.Real - a.Real * b.Imag) / denominator;
            return new Complex(newReal, newImag);
        }

        public override string ToString()
        {
            if (imag < 0)
            {
                return $"{real} - {-imag}i";
            }
            return $"{real} + {imag}i";
        }
    }
}
