using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WCalculadora_Proyecto
{
    public class ClsList
    {
        public float Num1 { get; set; }
        public float Num2 { get; set; }

        public ClsList(float n1, float n2)
        {
            Num1 = n1;
            Num2 = n2;
        }

        public float Operar(string operacionSeleccionada)
        {
            switch (operacionSeleccionada)
            {
                case "Sumar":
                    return Num1 + Num2;

                case "Restar":
                    return Num1 - Num2;

                case "Multiplicar":
                    return Num1 * Num2;

                case "Dividir":
                    if (Num2 == 0)
                        throw new DivideByZeroException("No se puede dividir entre 0.");
                    return Num1 / Num2;

                default:
                    throw new Exception("Operación no válida desde ListBox.");
            }
        }
    }
}
