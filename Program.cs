//1. Area de un Triangulo 

double areaTriangulo(double baset, double altura)
{
    return (baset * altura) / 2;

}

Console.WriteLine("Ingrese la base:");
double baset = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese la altura:");
double altura = int.Parse(Console.ReadLine());
Console.WriteLine("El area del triangulo es:"+ areaTriangulo(baset,altura));

