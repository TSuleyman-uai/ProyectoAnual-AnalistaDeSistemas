using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad Provincia.
    /// </summary>
    public class Provincia
    {
        /// <value>La propiedad <c>IdProvincia</c> representa el valor identificatorio único del Provincia.</value>
        public Guid IdProvincia { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre de la Provincia.</value>
        public String Nombre { get; set; }
    }
}
