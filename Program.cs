int vidaDragon = 100;
int escolha;
int turno;
int danoGerado;

Console.WriteLine("=== DESAFIO DO DRAGON ===");
Console.WriteLine("Você tem 5 turnos para derrotar o dragon");

for(turno = 1; turno <= 5; turno++)
{
    Console.WriteLine("\n------------------------------------------------------");
    Console.WriteLine($"TURNO {turno} | VDA DO DRAGON {vidaDragon} HP");
    Console.WriteLine("[1] Ataque com Espada");
    Console.WriteLine("[2] Lança Magia");
    Console.WriteLine("[3] Cura");

    escolha = int.Parse(Console.ReadLine());

    if(escolha == 1)
    {
        danoGerado = 20;
        vidaDragon = vidaDragon - danoGerado;
        Console.WriteLine($"Você golpeou o Dragon {danoGerado} de dano"); 
    }
    else if(escolha == 2)
    {
        danoGerado = 30;
        vidaDragon = vidaDragon - danoGerado;
        Console.WriteLine($"Magia Poderosa! Causou {danoGerado} de dano");
    }
    else
    {
        Console.WriteLine("VOcê se curou, mas o dragon riu de voce!");
    }
    
    
    if(vidaDragon <= 0)
    {
        Console.WriteLine("O Dragon Morreu!");
        break;
    }
}
if(vidaDragon >= 0)
{
    Console.WriteLine("Game Over! Você é um péssimo jogador!");
}