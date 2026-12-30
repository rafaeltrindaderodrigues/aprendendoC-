using aprendizadoCSharp;
using System.Globalization;


Conta c = new Conta();
Console.Write("Entre o número da conta: ");
c.NumeroConta = int.Parse(Console.ReadLine());

Console.Write("Entre o titular da conta: ");
c.Titular = Console.ReadLine();

Console.Write("Haverá depósito inicial (s/n)? ");
c.Saldo = 0;

if (Console.ReadLine().ToLower() == "s")
{
    Console.Write("Entre o valor do depósito inicial: ");
    c.Saldo = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
}

Console.WriteLine("Dados da conta: ");
Console.WriteLine(c);

c.Depositar();
Console.WriteLine("Dados atualizados: ");
Console.WriteLine(c);
c.Sacar();
Console.WriteLine("Dados atualizados: ");
Console.WriteLine(c);
