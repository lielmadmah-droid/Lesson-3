
namespace Lesson_3
{
    internal class Circle:Shape
    {
        private double radios;

        public double Radios
        {
            get { return radios; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("radios must be positive.");
                }
                radios = value;
            }
        }
        public Circle(double radios) : base("Circle")
        {
            Radios = radios;
        }

        public override double Area()
        {
            return Math.PI * Radios * Radios;
        }
        public override double Perimeter()
        {
            return 2 * Math.PI * Radios;
        }
    }
}
