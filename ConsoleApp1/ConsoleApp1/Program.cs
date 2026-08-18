float width;
float height;

Console.Write("Enter Width : ");
width = float.Parse(Console.ReadLine());

Console.Write("Enter Height : ");
height = float.Parse(Console.ReadLine());

double area = width * height;
Console.WriteLine($"Area Is : {area}");