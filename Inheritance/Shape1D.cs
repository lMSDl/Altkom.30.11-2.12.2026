namespace Inheritance
{
    internal abstract class Shape1D : Shape
    {
        //base(..) - pozwala na wywołanie konstruktora klasy bazowej z określonymi argumentami. W tym przypadku przekazujemy nazwę kształtu do konstruktora klasy Shape, który przypisuje ją do pola _name.
        public Shape1D(string name, int width) : base(name)
        {
            Width = width;
        }

        public int Width { get; set; }


        public override string ToString()
        {            
            return base.ToString() + " o szerokości: " + Width;
        }
    }
}
