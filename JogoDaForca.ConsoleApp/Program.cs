using System.Diagnostics;

string palavraSecreta = "ABACATE";

bool jogadorAcertou = false;

while (!jogadorAcertou)
{
    Console.Write("Digite uma letra: ");
    char letra = Convert.ToChar(Console.ReadLine());

    Console.WriteLine(letra);
    Console.ReadLine();
}

