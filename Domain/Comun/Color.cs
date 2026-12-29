using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Color.
    /// </summary>
    public class Color
    {
        /// <value>La propiedad <c>IdColor</c> representa el valor identificatorio único del Color.</value>
        public Guid IdColor { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre del color.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>CodigoHexadecimal</c> representa el valor hexadecimal para indicar el nivel de RGB que tiene el color.</value>
        public String CodigoHexadecimal { get; set; }

    }
}
