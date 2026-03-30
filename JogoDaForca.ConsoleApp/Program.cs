using System.ComponentModel.Design;
using System.Diagnostics;

string palavraSecreta = "ABACATE";

char[] letrasCorretas = new char[7];

for (int contadorLetras = 0; contadorLetras < 7; contadorLetras++)
{
    letrasCorretas[contadorLetras] = '_';
    Console.Write(letrasCorretas[contadorLetras]);
}


Console.ReadLine();

bool jogadorAcertou = false;

while (!jogadorAcertou)
{
    Console.Clear();
    Console.Write("Digite uma letra: ");
    char letra = Convert.ToChar(Console.ReadLine());

    for (int contadorPalavraSecreta = 0; contadorPalavraSecreta < palavraSecreta.Length; contadorPalavraSecreta++)
    {


        char letraSecretaAtual = palavraSecreta[contadorPalavraSecreta];


        if (chute == letraSecretaAtual)
        {
            letrasCorretas[contadorPalavraSecreta] = chute;
        }
    }

    Console.ReadLine();
}

