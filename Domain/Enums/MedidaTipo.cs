using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los tipos de Medida que interactúan con nuestro sistema.
    /// </summary>
    public class MedidaTipo
    {
        /// <value>La propiedad <c>IdMedidaTipo</c> representa el valor identificatorio único de la clasificación de la Medida.</value>
        public Guid IdMedidaTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }
    }
}
