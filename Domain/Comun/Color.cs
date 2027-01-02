using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define un color del, con su nombre y su código hexadecimal. Se utiliza para indicar los colores de los productos y mercaderías.
    /// </summary>
    public class Color
    {
        /// <value>La propiedad <c>IdColor</c> representa el valor identificatorio único del color.</value>
        public Guid IdColor { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre con el que el negocio identifica al color.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>CodigoHexadecimal</c> representa el color en formato hexadecimal RGB.</value>
        public String CodigoHexadecimal { get; set; }
    }
}
