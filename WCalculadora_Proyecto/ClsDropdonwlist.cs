using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WCalculadora_Proyecto
{
    public class ClsDropdownlist
    {
        public float Num1 { get; set; }
        public float Num2 { get; set; }
        public string Operacion { get; set; }

        public ClsDropdownlist(float n1, float n2, string operacion)
        {
            Num1 = n1;
            Num2 = n2;
            Operacion = operacion;
        }

        public float Ejecutar()
        {
            switch (Operacion)
            {
                case "Suma":
                    return Num1 + Num2;

                case "Resta":
                    return Num1 - Num2;

                case "Multiplicacion":
                    return Num1 * Num2;

                case "Division":
                    if (Num2 == 0)
                        throw new DivideByZeroException("No se puede dividir entre 0.");
                    return Num1 / Num2;

                default:
                    throw new Exception("Operacion invalida.");
            }
        }
    }
}