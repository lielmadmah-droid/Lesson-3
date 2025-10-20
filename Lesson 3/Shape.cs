
namespace Lesson_3
{
    internal class Shape
    {
        public string Name { get; init; }

        public Shape(string name)
        {
            Name = name;
        }

        public virtual double Area()
        {
            return 0.0;
        }
        public virtual double Perimeter()
        {
            return 0.0;
        }
    }
}
