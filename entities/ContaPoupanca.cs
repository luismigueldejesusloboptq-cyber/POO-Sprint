using POO.entities;
using System;

namespace POO.entities
{
    public class ContaPoupanca : ContaBancaria
    {
        public ContaPoupanca(string numero, string senha, string titular)
            : base(numero, senha, titular)
        {
        }

        public override void Sacar(decimal valor)
        {
            if (Saldo >= valor)
            {
                Saldo -= valor;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente.");
            }
        }

        public void AplicarRendimento()
        {
            decimal rendimento = Saldo * 0.05m;
            Saldo += rendimento;

            Console.WriteLine($"Rendimento aplicado: {rendimento}");
            Console.WriteLine($"Novo saldo: {Saldo}");
        }
    }
}