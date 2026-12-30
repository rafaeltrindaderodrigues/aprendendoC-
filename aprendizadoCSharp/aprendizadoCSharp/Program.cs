using aprendizadoCSharp;
using System.Globalization;

Console.Write("Entre o número da conta: ");
int numeroConta = int.Parse(Console.ReadLine());

Console.Write("Entre o titular da conta: ");
string titular = Console.ReadLine();

Console.Write("Haverá depósito inicial (s/n)? ");
decimal saldo = 0;

if (Console.ReadLine().ToLower() == "s")
{
    Console.Write("Entre o valor do depósito inicial: ");
    saldo = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
}

Conta c = new (numeroConta, titular, saldo);

Console.WriteLine("Dados da conta: ");
Console.WriteLine(c);

c.Depositar();
Console.WriteLine("Dados atualizados: ");
Console.WriteLine(c);
c.Sacar();
Console.WriteLine("Dados atualizados: ");
Console.WriteLine(c);
