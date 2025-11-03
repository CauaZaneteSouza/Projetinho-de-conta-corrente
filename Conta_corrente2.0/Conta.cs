using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conta_corrente2._0
{
    //modificador de acesso trocado
    public class Conta
    {
        // para devolver um valor por encapsulamento os atributos tem que estar em private
        private double valor;
        private double saldo = 0;

        // atributos privados precisam de métodos set - get para retornar o valor

        public void set_valor(double valor)
        {
            this.valor = valor;
        }

        /*
        public double get_valor()
        {
             return this.valor;
        }
        Não precisa do get_valor pois o que vai retornar é o get_saldo
        public void set_saldo(double valor)
        {
            this.saldo = saldo;
        }
        Não precisamos colocar o set_saldo pois a conta será feita dentro da classe
        */

        public double get_saldo()
        {
            return this.saldo;
        }

        public void depositar()
        {
            this.saldo = this.saldo + valor;
        }

        public string sacar()
        {
            string msg = "Saldo insuficiênte";
            if (valor <= saldo)
            {
                this.saldo = this.saldo - valor;
            }
            else
            {
                return msg;
            }
            return "";

        }
    }


}
