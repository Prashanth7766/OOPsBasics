// See https://aka.ms/new-console-template for more information

abstract class Shape
{
    
    public string Color { get; set; }

    public abstract double GetArea();
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Shape Color: {Color}");
    }
}
class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(string color, double radius)
    {
        Color = color;
        Radius = radius;
    }

    public override double GetArea()
    {
        return 3.14 * Radius * Radius;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Circle - Color: {Color}, Radius: {Radius}, Area: {GetArea()}");
    }
}


class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(string color, double width, double height)
    {
        Color = color;
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Rectangle - Color: {Color}, Width: {Width}, Height: {Height}, Area: {GetArea()}");
    }
}

class Program
{
    static void Main()
    {
        
        Shape circle = new Circle("Red", 5);
        Shape rectangle = new Rectangle("Blue", 4, 6);

        circle.DisplayInfo();
        rectangle.DisplayInfo();
        
        
        
    }
}





