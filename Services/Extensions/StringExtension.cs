using Services.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Extensions
{
    public static class StringExtension
    {
        public static String Traducir(this string palabra)
        {
            try
            {
                return IdiomaBll.Current.Traducir(palabra);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public static void HandleException(this Exception ex)
        {
            try
            {
                Console.WriteLine("Aplicando política de exception..." + ex.Message);
            }
            catch (Exception ex1)
            {

                throw ex1;
            }
            
        }

        /// <summary>
        /// Retorna el primer carácter del string ingresado en mayúscula.
        /// </summary>
        public static string FirstLetterToUpperCase(this string s)
        {
            try
            {
                if (string.IsNullOrEmpty(s))
                    throw new ArgumentException("There is no first letter.".Traducir());

                char[] a = s.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                return new string(a);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
    }
}
