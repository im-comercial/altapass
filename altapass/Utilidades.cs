using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace altapass
{
    public static class Utilidades
    {
        public static string getMd5(string cadena)
        {
            StringBuilder sb = new StringBuilder();

            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(cadena);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
            }
            return sb.ToString();
        }

        public static int CalcularSemillaPacking(string asNombreBase)
        {
            int retorno = 0;

            foreach(Char c in asNombreBase.ToArray())
            {
                retorno += (int)c;
            }

            return retorno;
        }
    }
}
