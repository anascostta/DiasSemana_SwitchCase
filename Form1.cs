using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiaSemana
{
    public partial class frmDiaDaSemana : Form
    {
        public frmDiaDaSemana()
        {
            InitializeComponent();
        }

        private void txtEntradaUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                int dia;

                if (int.TryParse(txtEntradaUsuario.Text, out dia))
                {

                    string result;

                    switch (dia)
                    {
                        case 1:
                            result = "Domingo";
                            break;

                        case 2:
                            result = "Segunda-Feira";
                            break;

                        case 3:
                            result = "Terça-Feira";
                            break;

                        case 4:
                            result = "Quarta-Feira";
                            break;

                        case 5:
                            result = "Quinta-Feira";
                            break;

                        case 6:
                            result = "Sexta-Feira";
                            break;

                        case 7:
                            result = "Sábado";
                            break;

                        default:
                            lblResult.Text = "Insira um número válido.";
                            txtEntradaUsuario.Clear();
                            return;
                    }

                    lblResult.Text = result;
                    txtEntradaUsuario.Clear();

                }

                else
                {
                    lblResult.Text = "Insira um número válido.";
                }
            }
        }
    }
}