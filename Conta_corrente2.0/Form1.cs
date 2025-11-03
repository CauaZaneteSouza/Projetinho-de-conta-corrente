using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conta_corrente2._0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // criando instancia da classe é uma forma de acessar os valores da classe
        Conta cb = new Conta();

        private void btn_cadastra_Click(object sender, EventArgs e)
        {
            //valor passado pelo método set da classe conta
            cb.set_valor(double.Parse(txt_valor.Text));

            switch (cmb_operacao.Text)
            {
                case "Saque":
                    cb.sacar();
                    if (double.Parse(txt_valor.Text) > cb.get_saldo())
                    {
                        lbl_resultado.Text = cb.sacar();
                    }
                    else
                    {
                        lbl_resultado.Text = cb.get_saldo().ToString();
                    }                    
                    break;

                case "Deposito":
                    cb.depositar();
                    lbl_resultado.Text = cb.get_saldo().ToString();
                    break;

                default:
                    MessageBox.Show("Opção inválida");
                    break;
            }
        }
    }
}
