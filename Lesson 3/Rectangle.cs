
namespace Lesson_3
{
    internal class Rectangle: Shape
    {
       private double length;
        private double width;
        public double Width
        {
            get { return width; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Width must be positive.");
                }
                width= value;
            }
        }

        public double Length
        {
            get { return length; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("length must be positive.");
                }
                length= value;
            }
        }
        public Rectangle (double w, double l): base("Rectangle")
        {
            Width = w;
            Length = l;
        }

        public override double Area()
        {
            return Width * Length;
        }
        public override double Perimeter()
        {
            return 2 * (Width + Length);
        }

    }
}
