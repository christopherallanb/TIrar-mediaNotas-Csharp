using System;
Console.Clear();

double[] notas = new double[5];  

double soma = 0;


for (int i = 0; i < notas.Length; i++) 
{ 
    Console.WriteLine("Digite sua nota: ");
    notas[i] = double.Parse(Console.ReadLine());
    soma += notas[i];
    
}

double media = soma / notas.Length;

for (int i = 0; i < notas.Length; i++) 
{
    Console.WriteLine("Sua nota é: " + notas[i]);
}

Console.Write("sua media é: " + media );

