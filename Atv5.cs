/*Ref (15 pontos)
5 - As maçãs custam R$ 0,30 cada se forem compradas menos do que uma dúzia,
e R$ 0,25 se forem compradas pelo menos doze. Escreva um programa que leia o número
de maçãs compradas, calcule e escreva o valor total da compra.
Nome:
*/
public static class atv5
{
    public static void Executar()
    {
        Console.Clear();

        Console.WriteLine("Quantas maças: ");
        double macas = double.Parse(Console.ReadLine()!);
        double valorT;
        
        if(macas < 12)
        {
            valorT = 0.3 * macas;
        }
        else
        {
            valorT = 0.25 * macas;
        }
        Console.WriteLine($"Custo total foi de {valorT} reais");
    }
}