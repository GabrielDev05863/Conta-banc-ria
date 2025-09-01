// See https://aka.ms/new-console-template for more information
using System;
using Conta;

Console.WriteLine("Entre com o número da conta ");
int numeroConta = int.Parse(Console.ReadLine());

Console.WriteLine("Entre o titular da conta: ");
string titularConta = Console.ReadLine();

Console.WriteLine("Haverá depósito inicial? (s/n): ");
string resposta = Console.ReadLine().ToLower();

ContaBancaria conta = new(numeroConta, titularConta);

if (resposta == "n")
{
    Console.WriteLine("Dados da conta:");
    Console.WriteLine($"Conta:{numeroConta}, Titular{titularConta}, Saldo:{conta.Saldo} ");

    Console.WriteLine("Deseja realizar um saque: S/N");
    string saqueResposta = Console.ReadLine().ToLower();
    if (saqueResposta == "s")
    {
        Console.WriteLine("Entre o valor do saque: ");
        double valorSaque = double.Parse(Console.ReadLine());
        try
        {
            conta.Sacar(valorSaque);
            Console.WriteLine("Saque realizado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao realizar saque: {ex.Message}");
        }
    }

}
else if (resposta == "s")
{
    Console.WriteLine("Entre o valor do depósito inicial: ");
    double depositoInicial = double.Parse(Console.ReadLine());
    conta.Depositar(depositoInicial);
    Console.WriteLine("Dados da conta atualizados:");
    Console.WriteLine($"Conta:{numeroConta}, Titular{titularConta}, Saldo:{conta.Saldo} ");
}

Console.WriteLine("Deseja altera o seu nome: S/N ");
string alterarNomeResposta = Console.ReadLine().ToLower();

if (alterarNomeResposta == "s")
{
    Console.WriteLine("Entre o novo nome do titular: ");
    string novoTitular = Console.ReadLine();
    conta.Titular = novoTitular;
    Console.WriteLine("Dados da conta atualizados:");
    Console.WriteLine($"Conta:{numeroConta}, Titular{conta.Titular}, Saldo:{conta.Saldo} ");
}
