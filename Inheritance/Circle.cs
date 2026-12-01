namespace Inheritance
{
    internal class Circle : Shape2D
    {
        public Circle(int radius) : base("Koło", radius * 2, radius * 2)
        {
            Radius = radius;
        }
        public int Radius { get; set; }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        override public string ToString()
        {
            return GetName() + " o promieniu: " + Radius;
        }
    }
}
