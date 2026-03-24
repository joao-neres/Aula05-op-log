/*Ref. (10 pontos)
3 - Escreva um programa que receba três números inteiros e mostre eles em ordem
crescente.
Nome:
*/
public static class Atv3
{
    public static void Executar()
    {
        Console.Clear();
        
        Console.WriteLine("Escreva um valor1: ");
        int n1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Escreva um valor2: ");
        int n2 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Escreva um valor3: ");
        int n3 = int.Parse(Console.ReadLine()!);

        int maior = 0;
        int intermediario = 0;
        int menor = 0;

        if(n1 > n2 || n1 > n3)
        {
            if (n1 > n2 && n1 > n3)
            {
                maior = n1;
            }
            else
            {
                intermediario = n1;
            }
        }
        else
        {
            menor = n1;
        }
                if(n2 > n1 || n1 > n3)
        {
            if (n2 > n1 && n1 > n3)
            {
                maior = n2;
            }
            else
            {
                intermediario = n2;
            }
        }
        else
        {
            menor = n2;
        }
                if(n3 > n1 || n3 > n2)
        {
            if (n3 > n1 && n3 > n2)
            {
                maior = n3;
            }
            else
            {
                intermediario = n3;
            }
        }
        else
        {
            menor = n3;
        }
        Console.WriteLine($"A ordem crescente é: {menor} {intermediario} {maior} ");
    }
}