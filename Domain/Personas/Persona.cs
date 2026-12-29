using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades generales de una Persona.
    /// </summary>
    public abstract class Persona
    {
        /// <value>La propiedad <c>IdPersona</c> representa el valor identificatorio único de la Persona.</value>
        public Guid IdPersona { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre de la Persona.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>Apellido</c> representa el apellido de la Persona.</value>
        public String Apellido { get; set; }

        /// <value>La propiedad <c>CUIL</c> representa el CUIL (Código Único de Identificación Laboral) de la Persona.</value>
        /// <remarks>También se puede reemplazar este valor por el CUIT (Clave Única de Identificación Tributaria).</remarks>
        public long CUIL { get; set; }

        /// <value>La propiedad <c>Domicilio</c> representa la dirección de domicilio de la Persona.</value>
        public String Domicilio { get; set; }

        /// <value>La propiedad <c>Localidad</c> de tipo <see cref="Domain.Localidad"/> representa la localidad en la que vive la Persona.</value>
        public Localidad Localidad { get; set; }

        /// <value>La propiedad <c>Email</c> representa el correo electrónico de la Persona.</value>
        /// <remarks>Se utilizará para contactarse con la persona.</remarks>
        public String Email { get; set; }

        /// <value>La propiedad <c>Telefono</c> representa el número de teléfono de la Persona.</value>
        /// <remarks>Se utilizará para contactarse con la persona.</remarks>
        public int Telefono { get; set; }
    }
}
