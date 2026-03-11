using POO.entities;
using System;
namespace POO.entities;
public class ContaEmpresarial : ContaBancaria
{
    public decimal LimiteEmprestimo { get; private set; } = 5000m;

    public ContaEmpresarial(string numero, string senha, string titular)
        : base(numero, senha, titular)
    {
        LimiteEmprestimo = 10000; 
    }

    public override void Sacar(decimal valor)
    {
        Saldo -= valor;
    }
}