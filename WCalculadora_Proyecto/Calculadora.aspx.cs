using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WCalculadora_Proyecto
{
    public partial class Calculadora : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        //  numeros
        protected void Numero_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            lresultado.Text += btn.Text;
        }

        // +-/*
        protected void Operacion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lresultado.Text))
                return;

            ClsOperacion.valor1 = float.Parse(lresultado.Text);

            var btn = (Button)sender;

            //No limpiar 
            ClsOperacion.sumar = btn.ID == "bsuma";
            ClsOperacion.restar = btn.ID == "bresta";
            ClsOperacion.multiplicar = btn.ID == "bmult";
            ClsOperacion.dividir = btn.ID == "bdiv";

            lresultado.Text = "";
        }

        // avanzadas
        protected void OperacionEsp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lresultado.Text))
                return;

            ClsOperacion.valor1 = float.Parse(lresultado.Text);

            var btn = (Button)sender;

            // No limpiar 
            ClsOperacion.exponente2 = btn.ID == "bp2";
            ClsOperacion.exponente3 = btn.ID == "bp3";
            ClsOperacion.raiz = btn.ID == "braiz";
            ClsOperacion.factorial = btn.ID == "bfact";
            ClsOperacion.fibonacci = btn.ID == "bfibo";

            lresultado.Text = "";
        }

        // calc
        protected void bresultado_Click(object sender, EventArgs e)
        {
            try
            {
                float r = 0;
                long lr = 0;

                // para valor 2
                if (ClsOperacion.sumar || ClsOperacion.restar ||
                    ClsOperacion.multiplicar || ClsOperacion.dividir)
                {
                    if (string.IsNullOrEmpty(lresultado.Text))
                        return;

                    ClsOperacion.valor2 = float.Parse(lresultado.Text);
                }

                // ejecutar
                if (ClsOperacion.sumar) r = ClsOperacion.metodo_sumar(ClsOperacion.valor1, ClsOperacion.valor2);
                else if (ClsOperacion.restar) r = ClsOperacion.metodo_restar(ClsOperacion.valor1, ClsOperacion.valor2);
                else if (ClsOperacion.multiplicar) r = ClsOperacion.metodo_multiplicar(ClsOperacion.valor1, ClsOperacion.valor2);
                else if (ClsOperacion.dividir) r = ClsOperacion.metodo_dividir(ClsOperacion.valor1, ClsOperacion.valor2);

                else if (ClsOperacion.exponente2) r = ClsOperacion.metodo_exponente2(ClsOperacion.valor1);
                else if (ClsOperacion.exponente3) r = ClsOperacion.metodo_exponente3(ClsOperacion.valor1);
                else if (ClsOperacion.raiz) r = ClsOperacion.metodo_raiz(ClsOperacion.valor1);
                else if (ClsOperacion.factorial) lr = ClsOperacion.metodo_factorial((int)ClsOperacion.valor1);
                else if (ClsOperacion.fibonacci) lr = ClsOperacion.metodo_fibonacci((int)ClsOperacion.valor1);

                // Mmostar
                lresultado.Text = (ClsOperacion.factorial || ClsOperacion.fibonacci)
                    ? lr.ToString()
                    : r.ToString();

                ClsOperacion.limpiar();
            }
            catch
            {
                lresultado.Text = "Error";
                ClsOperacion.limpiar();
            }
        }

        // boton c
        protected void bclear_Click(object sender, EventArgs e)
        {
            lresultado.Text = "";
            ClsOperacion.limpiar();
        }
    }
}