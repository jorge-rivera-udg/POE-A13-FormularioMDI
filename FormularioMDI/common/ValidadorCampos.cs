using FormularioMDI.Forms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FormularioMDI.common
{
    internal static class Validador
    {
        public static bool Cadenas(params string[] args)
        {
            foreach (var arg in args)
            {
                if(arg == null || arg == string.Empty)
                    return false;
            }
            return true;
        }

        public static bool Numeros(params string[] args)
        {
            foreach (var arg in args)
            {
                if(!esDecimal(arg))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool Numeros(params decimal[] args)
        {
            return true;
        }

        public static decimal stringToDecimal(string valor)
        {
            decimal numero;
            if (decimal.TryParse(valor, out numero))
            {
                return numero;
            }
            return 0;
        }

        public static bool esDecimal(string valor)
        {
            decimal numero;
            if (decimal.TryParse(valor, out numero))
            {
                return true;
            }
            return false;
        }

    }
}
