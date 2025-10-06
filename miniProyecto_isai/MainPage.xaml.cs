using System;
using Microsoft.Maui.Controls;

namespace miniProyecto_isai
{
    public partial class MainPage : ContentPage
    {
        double numero1 = 0;
        string operador = "";
        bool nuevaEntrada = false;

        public MainPage()
        {
            InitializeComponent();
        }

        void OnNumberClicked(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string numero = boton.Text;

            if (lblResultado.Text == "0" || nuevaEntrada)
            {
                lblResultado.Text = numero;
                nuevaEntrada = false;
            }
            else
            {
                lblResultado.Text += numero;
            }
        }

        void OnOperatorClicked(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            numero1 = double.Parse(lblResultado.Text);
            operador = boton.Text;
            nuevaEntrada = true;
        }

        void OnCalculateClicked(object sender, EventArgs e)
        {
            double numero2 = double.Parse(lblResultado.Text);
            double resultado = 0;

            switch (operador)
            {
                case "+": resultado = numero1 + numero2; break;
                case "-": resultado = numero1 - numero2; break;
                case "×": resultado = numero1 * numero2; break;
                case "÷":
                    if (numero2 != 0) resultado = numero1 / numero2;
                    else { lblResultado.Text = "Error"; return; }
                    break;
            }

            lblResultado.Text = resultado.ToString();
            nuevaEntrada = true;
        }

        void OnClearClicked(object sender, EventArgs e)
        {
            lblResultado.Text = "0";
            numero1 = 0;
            operador = "";
            nuevaEntrada = false;
        }

        void OnSignClicked(object sender, EventArgs e)
        {
            if (lblResultado.Text != "0")
            {
                double valor = double.Parse(lblResultado.Text);
                lblResultado.Text = (valor * -1).ToString();
            }
        }

        void OnPercentClicked(object sender, EventArgs e)
        {
            double valor = double.Parse(lblResultado.Text);
            lblResultado.Text = (valor / 100).ToString();
        }
    }
}
