using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conta
{
    public class ContaBancaria
    {
        public int Nconta { get; private set; }
        public string Titular { get; set; }
        public double Saldo { get; private set; }

        public ContaBancaria(int nconta, string titular)
        {
            Nconta = nconta;
            Titular = titular;
            Saldo = 0.0;
        }


        public void Depositar(double valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("Valor de depósito deve ser positivo.");
            }
            Saldo += valor;
        }

        public void Sacar(double valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("Valor de saque deve ser positivo.");
            }
            if (valor > Saldo)
            {
                throw new InvalidOperationException("Saldo insuficiente para saque.");
            }
            Saldo -= valor;
        }
    }
}
