using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System;

namespace WCalculadora_Proyecto
{
    public class ClsRadiobutton
    {
        public float Num1 { get; set; }
        public float Num2 { get; set; }

        public ClsRadiobutton(float n1, float n2)
        {
            Num1 = n1;
            Num2 = n2;
        }

        public float Sumar() => Num1 + Num2;

        public float Restar() => Num1 - Num2;

        public float Multiplicar() => Num1 * Num2;

        public float Dividir()
        {
            if (Num2 == 0)
                throw new Exception("No se puede dividir entre cero.");

            return Num1 / Num2;
        }
    }
}