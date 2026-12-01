using Inheritance;


//nie możemy tworzyć obiektów klasy abstrakcyjnej, ponieważ mogą być one niekompletne.
/*Shape shape = new Shape("Some shape");

Console.WriteLine(shape.ToString());

Shape1D shape1D = new Shape1D("Some shape 1D", 10);
Shape2D shape2D = new Shape2D("Some shape 2D", 10, 20);

Console.WriteLine(shape1D.ToString());
Console.WriteLine(shape2D.ToString());*/

Line line = new Line(10);
Console.WriteLine(line.ToString());

Rectangle rectangle = new Rectangle(10, 20);
Console.WriteLine(rectangle.ToString());

Circle circle = new Circle(10);
Console.WriteLine(circle.ToString());

Shape shape = line;
Console.WriteLine(shape.ToString());

shape = rectangle;
Console.WriteLine(shape.ToString());

Shape1D shape1D = circle;
Console.WriteLine(shape1D.ToString());


IEnumerable<Shape> shapes = [line, rectangle, circle];
foreach (var s in shapes)
{
    //jeśli obiekty są przedstawione jako typ bazowy, to mamy dostęp tylko do metod i właściwości klasy bazowej
    Console.WriteLine(s.ToString());

    //jeśli potrzebujemy dostępu do metod i właściwości klasy pochodnej, to musimy zastosować rozwiązywanie typów w czasie wykonywania (runtime) - rzutowanie lub pattern matching
    if (s is Shape2D shape2D)
    {
        shape2D.GetArea();
    }

    if(s is Circle circle1)
    {
        circle1.Radius = 20;
        Console.WriteLine(circle1.ToString());
    }
}

rectangle.ChangeName("rectangle");
rectangle.Width = 30;
rectangle.Height = 40;
rectangle.GetArea();
rectangle.GetName();

Shape2D shape2DRectangle = rectangle;
shape2DRectangle.ChangeName("rectangle");
shape2DRectangle.Width = 30;
shape2DRectangle.Height = 40;
shape2DRectangle.GetArea();
shape2DRectangle.GetName();

Shape1D shape1DRectangle = rectangle;
//shape1DRectangle.ChangeName("rectangle");
shape1DRectangle.Width = 30;
//shape1DRectangle.Height = 40;
//shape1DRectangle.GetArea();
shape1DRectangle.GetName();

Shape shapeRectangle = rectangle;
//shapeRectangle.ChangeName("rectangle");
//shapeRectangle.Width = 30;
//shapeRectangle.Height = 40;
//shapeRectangle.GetArea();
shapeRectangle.GetName();

//rzutowanie jawne (explicit cast) - wymaga jawnego określenia typu docelowego w nawiasach, może spowodować wyjątek InvalidCastException, jeśli obiekt nie jest zgodny z typem docelowym
rectangle = (Rectangle)shapeRectangle;