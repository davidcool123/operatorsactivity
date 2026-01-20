using System;

namespace U1B2_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n=== CAP_U1B2: Complex Numbers Boot Camp ===\n");

            // ------------------------------------------------------------
            // PART A: Warm-up Construction + ToString
            // ------------------------------------------------------------
            Console.WriteLine("=== PART A: Construction + Display ===");

            // TODO A1: Create two complex numbers:
            //   a = 3 + 4i
            //   b = -2 + 5i
            // Then print them using Console.WriteLine.
            // Expected format examples:
            //   3 + 4i
            //   -2 + 5i
            var a = new Complex(3, 4);
            var b = new Complex(-2, 5);
            Console.WriteLine(a);
            Console.WriteLine(b);

            // ------------------------------------------------------------
            // PART B: Basic Methods (Magnitude, Conjugate)
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART B: Magnitude + Conjugate ===");

            // TODO B1: Print magnitude of a.
            // Magnitude of (3 + 4i) is 5.
            Console.WriteLine($"|a| = {a.Magnitude()}");

            // TODO B2: Print conjugate of b.
            // Conjugate of (-2 + 5i) is (-2 - 5i).
            Console.WriteLine($"conj(b) = {b.Conjugate()}");

            // ------------------------------------------------------------
            // PART C: Add/Subtract (methods first, then operators later)
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART C: Add/Subtract (methods) ===");

            // TODO C1: Compute:
            //   sum = a.Add(b)
            //   diff = a.Subtract(b)
            // Print them.
            // a + b = (3 + -2) + (4 + 5)i = 1 + 9i
            // a - b = (3 - -2) + (4 - 5)i = 5 - 1i
            var sum = a.Add(b);
            var diff = a.Subtract(b);
            Console.WriteLine($"a + b (method) = {sum}");
            Console.WriteLine($"a - b (method) = {diff}");

            // ------------------------------------------------------------
            // PART D: Multiply (method) + Operator Overloads
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART D: Multiply + Operator Overloads ===");

            // TODO D1: Compute product = a.Multiply(b) and print it.
            // (3 + 4i)(-2 + 5i) =
            //   (3*-2 - 4*5) + (3*5 + 4*-2)i
            // = (-6 - 20) + (15 - 8)i
            // = -26 + 7i
            var product = a.Multiply(b);
            Console.WriteLine($"a * b (method) = {product}");

            // TODO D2: Implement operator overloads in Complex so that:
            //   a + b, a - b, a * b work.
            // Then re-compute using operators and print results.
            Console.WriteLine($"a + b (operator) = {a + b}");
            Console.WriteLine($"a - b (operator) = {a - b}");
            Console.WriteLine($"a * b (operator) = {a * b}");

            // ------------------------------------------------------------
            // PART E: Division + Safety
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART E: Division ===");

            // TODO E1: Implement Divide in Complex using:
            // (a + bi) / (c + di) =
            //   [(ac + bd) / (c^2 + d^2)] + [(bc - ad) / (c^2 + d^2)] i
            //
            // If divisor magnitude squared (c^2 + d^2) is 0, throw:
            //   new DivideByZeroException("Cannot divide by 0 + 0i");

            // TODO E2: Compute q1 = a / b (using Divide method) and print it.
            // TODO E3: Add operator /, then compute q2 = a / b and print it.
            var q1 = a.Divide(b);
            Console.WriteLine($"a / b (method) = {q1}");
            var q2 = a / b;
            Console.WriteLine($"a / b (operator) = {q2}");

            // ------------------------------------------------------------
            // PART F: Equality + Approx Comparisons (because doubles are weird)
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART F: Equality ===");

            // TODO F1: Implement Equals + GetHashCode + == and !=.
            // Use a small tolerance EPS = 1e-9:
            //   Two complex numbers are “equal” if both parts are within EPS.

            // TODO F2: Test equality:
            //   c = new Complex(1.0, 9.0)
            //   (a + b) == c  should be true (within EPS)
            var c = new Complex(1.0, 9.0);
            Console.WriteLine($"(a + b) == c ? { (a + b) == c }");

            // ------------------------------------------------------------
            // PART G: Mini “Test Suite” (no testing framework needed)
            // ------------------------------------------------------------
            Console.WriteLine("\n=== PART G: Mini Test Suite ===");

            // TODO G1: After everything is implemented, uncomment these tests
            // and make sure they all print PASS.

            RunAllTests();

            Console.WriteLine("\n=== Done (for now). If something broke, it’s probably math being dramatic. ===\n");
        }

        // ------------------------------------------------------------
        // Mini test helpers (keep these as-is; fix your code instead)
        // ------------------------------------------------------------
        static void RunAllTests()
        {
            var a = new Complex(3, 4);
            var b = new Complex(-2, 5);

            AssertTrue(a.ToString() == "3 + 4i", "ToString A");
            AssertTrue(b.ToString() == "-2 + 5i", "ToString B");

            AssertNear(a.Magnitude(), 5.0, 1e-9, "Magnitude");

            AssertTrue(b.Conjugate().ToString() == "-2 - 5i", "Conjugate");

            AssertTrue((a.Add(b)).ToString() == "1 + 9i", "Add method");
            AssertTrue((a - b).ToString() == "5 - 1i", "Subtract operator");

            AssertTrue((a.Multiply(b)).ToString() == "-26 + 7i", "Multiply method");
            AssertTrue((a * b).ToString() == "-26 + 7i", "Multiply operator");

            var c = new Complex(1.0, 9.0);
            AssertTrue((a + b) == c, "Equality with EPS");

            // Division sanity check: b / b should be ~ 1 + 0i
            var one = b / b;
            AssertTrue(one == new Complex(1, 0), "Division (b/b)");

            // Divide by zero check
            try
            {
                var z = new Complex(0, 0);
                var boom = a / z;
                Console.WriteLine("FAIL: DivideByZero (no exception)");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("PASS: DivideByZero");
            }
        }

        static void AssertTrue(bool condition, string testName)
        {
            Console.WriteLine((condition ? "PASS: " : "FAIL: ") + testName);
        }

        static void AssertNear(double actual, double expected, double eps, string testName)
        {
            bool ok = Math.Abs(actual - expected) <= eps;
            Console.WriteLine((ok ? "PASS: " : "FAIL: ") + testName + $" (got {actual}, expected {expected})");
        }
    }

    // ============================================================
    // Implemented Complex class
    // ============================================================
    public class Complex
    {
        private double _real;
        private double _imag;

        public Complex(double real, double imag)
        {
            _real = real;
            _imag = imag;
        }

        public double Real => _real;
        public double Imag => _imag;

        public override string ToString()
        {
            // Format: "a + bi" or "a - bi"
            if (_imag >= 0)
            {
                return $"{_real} + {_imag}i";
            }
            else
            {
                return $"{_real} - {Math.Abs(_imag)}i";
            }
        }

        // B3: Magnitude
        public double Magnitude()
        {
            return Math.Sqrt(_real * _real + _imag * _imag);
        }

        // B4: Conjugate
        public Complex Conjugate()
        {
            return new Complex(_real, -_imag);
        }

        // C2: Add
        public Complex Add(Complex other)
        {
            return new Complex(_real + other._real, _imag + other._imag);
        }

        // C3: Subtract
        public Complex Subtract(Complex other)
        {
            return new Complex(_real - other._real, _imag - other._imag);
        }

        // D3: Multiply
        public Complex Multiply(Complex other)
        {
            double real = _real * other._real - _imag * other._imag;
            double imag = _real * other._imag + _imag * other._real;
            return new Complex(real, imag);
        }

        // E4: Divide
        public Complex Divide(Complex other)
        {
            double denom = other._real * other._real + other._imag * other._imag;
            if (denom == 0.0)
            {
                throw new DivideByZeroException("Cannot divide by 0 + 0i");
            }

            double real = (_real * other._real + _imag * other._imag) / denom;
            double imag = (_imag * other._real - _real * other._imag) / denom;
            return new Complex(real, imag);
        }

        // D4: Operator overloads
        public static Complex operator +(Complex a, Complex b) => a.Add(b);
        public static Complex operator -(Complex a, Complex b) => a.Subtract(b);
        public static Complex operator *(Complex a, Complex b) => a.Multiply(b);
        public static Complex operator /(Complex a, Complex b) => a.Divide(b);

        // F3: Equality with EPS
        private const double EPS = 1e-9;

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            if (obj is null) return false;
            if (obj is Complex other)
            {
                return Math.Abs(_real - other._real) <= EPS && Math.Abs(_imag - other._imag) <= EPS;
            }
            return false;
        }

        public override int GetHashCode()
        {
            // Round to 9 decimal places to be consistent with EPS
            double r = Math.Round(_real, 9);
            double i = Math.Round(_imag, 9);
            return HashCode.Combine(r, i);
        }

        public static bool operator ==(Complex? a, Complex? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }

        public static bool operator !=(Complex? a, Complex? b) => !(a == b);
    }
}