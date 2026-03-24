/*Ref. (10 pontos)
8 - Crie um programa que faça 5 perguntas para uma pessoa sobre um crime.
As perguntas são:
 "Telefonou para a vítima?"
 "Esteve no local do crime?"
 "Mora perto da vítima?"
 "Devia para a vítima?"
 "Já trabalhou com a vítima?"
O programa deve, no final, emitir uma classificação sobre a participação da pessoa no
crime. Se a pessoa responder positivamente a 2 questões, ela deve ser
classificada/exibida como "Suspeita", entre 3 e 4 como "Cúmplice" e 5 como "Assassino".
Caso contrário, ela será classificada como "Inocente".
Aluno:
*/
 public static class atv8
{
    public static void Executar()
    {
        Console.Clear();

        string Telefonou;
        string Esteve;
        string Mora;
        string Devia;
        string trabalhou;
        int respostaspositivas = 0;

        Console.WriteLine("Telefonou para a vítima? ");
        Telefonou = Console.ReadLine();

        Console.WriteLine("Esteve no local do crime? ");
        Esteve = Console.ReadLine();

        Console.WriteLine("Mora perto da vítima? ");
        Mora = Console.ReadLine();

        Console.WriteLine("Devia para a vítima? ");
        Devia = Console.ReadLine();

        Console.WriteLine("Já trabalhou com a vítima? ");
        trabalhou = Console.ReadLine();

        if (Telefonou == "s")
        {
            respostaspositivas++;
        }
        if (Esteve == "s")
        {
            respostaspositivas++;
        }
        if (Mora == "s")
        {
            respostaspositivas++;
        }
        if (Devia == "s")
        {
            respostaspositivas++;
        }
        if (trabalhou == "s")
        {
            respostaspositivas++;
        }
        if (respostaspositivas == 5 )
        {
            Console.WriteLine("Você é assasino");
        }
        else if(respostaspositivas <=4 && respostaspositivas >= 3)
        {
            Console.WriteLine("Você é Cumplíce");
        }
        else if(respostaspositivas == 2)
        {
            Console.WriteLine("Você é suspeito");
        }
        else
        {
            Console.WriteLine("Você é inocente");
        }
    }
}