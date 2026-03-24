/*Ref. (10 pontos)
6 - Um programa deve ler três ângulos e verificar qual é o tipo de triângulo formado.
Primeiro, é necessário conferir se a soma dos três ângulos é igual a 180°,
pois só assim eles formam um triângulo. Depois, se um dos ângulos for igual a 90°,
o triângulo é retângulo. Se um dos ângulos for maior que 90°, ele é obtusângulo.
Caso contrário, se os três forem menores que 90°, o triângulo é acutângulo.
Nome:
*/
public static class atv6
{
    public static void Executar()
    {
        Console.Clear();

        Console.WriteLine("Digite o primeiro angulo: ");
        double angulo1 = double.Parse(Console.ReadLine()!);
        Console.WriteLine();

        Console.WriteLine("Digite o segundo angulo: ");
        double angulo2 = double.Parse(Console.ReadLine()!);
        Console.WriteLine();

        Console.WriteLine("Digite o terceiro angulo");
        double angulo3 = double.Parse(Console.ReadLine()!);
        Console.WriteLine();

        double Sa = angulo1 + angulo2 + angulo3;
        if (Sa != 180 )
        {
            Console.WriteLine("Não é um triangulo");
        }
        else if (angulo1 == 90 || angulo2 == 90 || angulo3 == 90)
        {
            Console.WriteLine("É um triangulo retangulo");
            Console.WriteLine($"De angulos {angulo1}, {angulo2}, {angulo3}.");        
        }
        else if (angulo1 == 90 || angulo2 == 90 || angulo3 == 90)
        {
            Console.WriteLine("É um triangulo obtusangulo");
            Console.WriteLine($"De angulos {angulo1}, {angulo2}, {angulo3}.");        
        }
        else if (angulo1 == 90 || angulo2 == 90 || angulo3 == 90)
        {
            Console.WriteLine("É um triangulo acutangulo");
            Console.WriteLine($"De angulos {angulo1}, {angulo2}, {angulo3}.");        
        }
    }
}