using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace aprendizadoCSharp
{
    internal class Conta
    {
        public int NumeroConta { get; set; }
        public string Titular { get; set; }
        public decimal Saldo { get; set; }

        public Conta() { }


        public Conta(int numeroConta, string titular)
        {
            NumeroConta = numeroConta;
            Titular = titular;
        }

       public Conta(int numeroConta, string titular, decimal saldo) : this(numeroConta, titular)
        {
            Saldo = saldo;
        }

        public override string ToString()
        {
            return $"Conta {NumeroConta}, Titular: {Titular}, Saldo: $ {Saldo}";
        }

        public void Depositar()
        {
            Console.Write("Entre um valor para depósito: ");
            decimal valor = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            if (valor <= 0)
            {
                Console.WriteLine("Valor inserido está abaixo de zero");
                return;
            }
            Saldo += valor;
        }

        public void Sacar()
        {
            Console.Write("Entre um valor para sacar: ");
            decimal valor = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            if (valor <= 0 || valor > Saldo)
            {
                Console.WriteLine("Valor inserido está abaixo de zero ou é maior que o saldo disponível");
                return;
            }
            Saldo -= valor + 5;
        }
    }
}
