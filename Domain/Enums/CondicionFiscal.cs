using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica las condiciones fiscales de las personas que interactúan con nuestro sistema.
    /// </summary>
    public class CondicionFiscal
    {
        /// <value>La propiedad <c>IdCondicionFiscal</c> representa el valor identificatorio único de la clasificación de la Persona.</value>
        public Guid IdCondicionFiscal { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }
    }
}
