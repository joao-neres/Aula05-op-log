/*Ref. (15 pontos)
7 - Para doar sangue é necessário ter entre 18 e 67 anos e possuir mais de 60 kg.
Faça um aplicativo que pergunte a idade de uma pessoa e seu peso e diga se ela pode
doar sangue ou não; caso não possa, diga o(s) motivo(s).
Nome:
*/

public static class Atv7
{
    public static void Executar()
    {
        double idade;
        double peso;

        Console.Clear();

        Console.WriteLine("Digite sua idade: ");
        idade = double.Parse(Console.ReadLine()!);

        Console.WriteLine("Digite seu peso: ");
        peso = double.Parse(Console.ReadLine()!);

        if (idade >=18 && idade <=67 )
        {
            if (peso >60)
            {
                Console.WriteLine("Você pode doar sangue.");
            }
            else
            {
                Console.WriteLine("Você não tem o peso suficiente para doar");
            }
        }
        else
        {
            if (peso <60)
            {
                Console.WriteLine("você não tem o peso suficiente para doar");
            }
            else
            {
                Console.WriteLine("Você não tem a idade suficiente para doar");
            }
        }
    }
}