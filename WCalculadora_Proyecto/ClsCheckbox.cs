using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace WCalculadora_Proyecto
{
    public class ClsCheckbox
    {
        public float Num1 { get; set; }
        public float Num2 { get; set; }

        public ClsCheckbox(float n1, float n2)
        {
            Num1 = n1;
            Num2 = n2;
        }

        public float Sumar()
        {
            return Num1 + Num2;
        }

        public float Restar()
        {
            return Num1 - Num2;
        }

        public float Multiplicar()
        {
            return Num1 * Num2;
        }

        public float Dividir()
        {
            if (Num2 == 0)
                throw new DivideByZeroException("No se puede dividir entre 0.");

            return Num1 / Num2;
        }
    }
}