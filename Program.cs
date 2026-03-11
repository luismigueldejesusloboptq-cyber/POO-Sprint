
using POO.entities;

using System;


using System.Collections.Generic;

using System.Linq;

namespace POO
{
    class Program
    {

        // Aqui estamos simulando um banco de dados.
        // Todas as contas criadas ficarão armazenadas nessa lista
        // enquanto o programa estiver rodando.
        static List<ContaBancaria> contas = new List<ContaBancaria>();



        // Toda vez que uma nova conta for criada,
        // esse número será incrementado.
        static int contadorConta = 1000;



        // MÉTODO PRINCIPAL (PONTO DE ENTRADA DO PROGRAMA)

        static void Main(string[] args)
        {
            int opcaoInicial = 0;

            // Loop principal do sistema
            // Ele só para quando o usuário escolher a opção 3 (Sair)
            while (opcaoInicial != 3)
            {
                Console.WriteLine("\n=== SISTEMA BANCÁRIO ===");
                Console.WriteLine("1 - Criar Conta");
                Console.WriteLine("2 - Login");
                Console.WriteLine("3 - Sair");

                Console.Write("Escolha uma opção: ");

                // Lê a opção digitada pelo usuário
                opcaoInicial = int.Parse(Console.ReadLine());

                // Estrutura de decisão baseada na escolha
                switch (opcaoInicial)
                {
                    case 1:

                        CriarConta();
                        break;

                    case 2:

                        Login();
                        break;

                    case 3:
                        Console.WriteLine("Encerrando sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }


        // MÉTODO PARA GERAR NÚMERO DE CONTA AUTOMÁTICO

        static string GerarNumeroConta()
        {

            contadorConta++;

            return contadorConta.ToString();
        }



        // MÉTODO RESPONSÁVEL POR CRIAR UMA NOVA CONTA

        static void CriarConta()
        {
            Console.WriteLine("\n=== CRIAR CONTA ===");


            Console.Write("Nome do titular: ");
            string titular = Console.ReadLine();


            Console.Write("Senha: ");
            string senha = Console.ReadLine();


            Console.WriteLine("\nTipo da conta:");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");
            Console.WriteLine("3 - Conta Empresarial");

            Console.Write("Escolha: ");
            int tipo = int.Parse(Console.ReadLine());


            string numero = GerarNumeroConta();


            ContaBancaria conta = null;

            switch (tipo)
            {
                case 1:
                    conta = new ContaCorrente(numero, senha, titular);
                    break;

                case 2:
                    conta = new ContaPoupanca(numero, senha, titular);
                    break;

                case 3:
                    conta = new ContaEmpresarial(numero, senha, titular);

                    break;

                default:
                    Console.WriteLine("Tipo inválido!");
                    return;
            }

            // Adiciona a conta criada na lista (nosso "banco de dados")
            contas.Add(conta);

            Console.WriteLine("\nConta criada com sucesso!");
            Console.WriteLine($"Número da Conta: {numero}");
            Console.WriteLine("Guarde esse número para fazer login.");

        }



        // MÉTODO RESPONSÁVEL PELO LOGIN
        static void Login()
        {
            Console.WriteLine("\n=== LOGIN ===");

            Console.Write("Número da conta: ");
            string numero = Console.ReadLine();
            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            ContaBancaria conta = contas
                .FirstOrDefault(c => c.NumeroConta == numero);

            if (conta != null && conta.Autenticar(senha))
            {
                Console.WriteLine("Login realizado com sucesso!");
                MenuConta(conta);
            }
            else
            {
                Console.WriteLine("Conta ou senha inválida!");
            }
        }










        // MENU INTERNO DA CONTA (APÓS LOGIN)

        static void MenuConta(ContaBancaria conta)
        {
            int opcao = 0;

            // Loop do menu da conta
            while (opcao != 6)
            {
                Console.WriteLine($"\n=== MENU DA CONTA ({conta.Pessoatitular}) ===");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3 - Ver Saldo");

                if (conta is ContaPoupanca)
                {
                    Console.WriteLine("4 - Aplicar Redndimento");

                }


                if (conta is ContaEmpresarial)
                {
                    Console.WriteLine("5 - Consultar Limite de Empréstimo");
                }

                Console.WriteLine("6 - Logout");

                Console.Write("Escolha: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.Write("Valor para depositar: ");
                        decimal deposito = decimal.Parse(Console.ReadLine());


                        conta.Depositar(deposito);

                        Console.WriteLine("Depósito realizado!");
                        break;

                    case 2:
                        Console.Write("Valor para sacar: ");
                        decimal saque = decimal.Parse(Console.ReadLine());


                        conta.Sacar(saque);

                        Console.WriteLine("Operação concluída!");
                        break;

                    case 3:
                        Console.WriteLine($"Saldo atual: {conta.Saldo}");
                        break;

                    case 4:
                        if (conta is ContaPoupanca poupanca)
                        {
                            poupanca.AplicarRendimento();
                        }
                        break;

                    case 5:
                        if (conta is ContaEmpresarial empresarial)
                        {

                            Console.WriteLine($"Seu limite de empréstimo é: {empresarial.LimiteEmprestimo:C}");
                        }
                        else
                        {
                            Console.WriteLine("Opção inválida!");
                        }
                        break;

                    case 6:
                        Console.WriteLine("Logout realizado.");
                        return;
                }
            }
        }
    }
}