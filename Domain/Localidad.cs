using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad Localidad.
    /// </summary>
    public class Localidad
    {
        /// <value>La propiedad <c>IdLocalidad</c> representa el valor identificatorio único del Localidad.</value>
        public Guid IdLocalidad { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre de la Localidad.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>CodigoPostal</c> representa el código numérico que asocia a un territorio Argentino de manera geográfica y política. Cada Localidad tiene uno.</value>
        public String CodigoPostal { get; set; }

        /// <value>La propiedad <c>Provincia</c> de tipo <see cref="Domain.Provincia"/> representa el Provincia al cual pertenece la Localidad.</value>
        public Provincia Provincia { get; set; }
    }
}
