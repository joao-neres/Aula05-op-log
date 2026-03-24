/*Ref (15 pontos)
4 – Ler valor de nota de N1 e N2, calcular a média e escrever a nota correspondente,
tal que 0 é a menor nota e 10 a maior, e imprimir o conceito equivalente
(A, B, C, D ou E), conforme a seguinte tabela:
 A - nota >= 8,5 e nota <= 10
 B - nota >= 7 e nota < 8,5
 C - nota >= 5 e nota < 7
 D - nota >= 3 e nota < 5
 E - nota < 3
Nome:
*/
public static class Atv4
{
    public static void Executar()
    {
        Console.Clear();

        double Media;

        Console.WriteLine("Primeira nota: ");
        double Primeiranota = double.Parse(Console.ReadLine()!);

        Console.WriteLine();

        Console.WriteLine("Segunda nota: ");
        double Segundanota = double.Parse(Console.ReadLine()!);

        Media = (Primeiranota + Segundanota) / 2;
        
            if(Media <=10 && Media >= 8.5)
            {
                Console.WriteLine($"A média final é {Media} logo nota:A");
            }
           else if(Media < 8.5 && Media >=7)
            {
                Console.WriteLine($"A média final é {Media} logo nota:B");
            }
            else if(Media < 7 && Media >=5)
            {
                Console.WriteLine($"A média final é {Media} logo nota:C");
            }
            else if(Media >=3 && Media < 5)
            {
                Console.WriteLine($"A média final é {Media} logo nota:D");
            }
            else
        {
            Console.WriteLine($"A média final é {Media} logo nota:E");
        }
    }
}