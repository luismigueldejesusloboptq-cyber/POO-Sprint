using System;
using System.Collections.Generic;
using System.Text;

namespace POO.entities
{
    public abstract class ContaBancaria
    {
        public string NumeroConta { get; private set; }
        public string Senha { get; private set; }
        public decimal Saldo { get; protected set; }
        public  string Pessoatitular { get;  private set; }

        public ContaBancaria(string numeroConta, string senha, string pessoatitular)
        {
            NumeroConta = numeroConta;
            Senha = senha;
            Saldo = 0;
            Pessoatitular = pessoatitular;
        }
        public void Depositar(decimal valor)
        {
            if (valor > 0)
                Saldo += valor;
        }

        public bool Autenticar(string senha)
        {
            return Senha == senha;
        }
        public abstract void Sacar(decimal valor);
    }
    
}
