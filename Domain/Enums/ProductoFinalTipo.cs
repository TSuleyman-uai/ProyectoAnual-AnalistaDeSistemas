using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los tipos de Producto Final que interactúan con nuestro sistema.
    /// </summary>
    public class ProductoFinalTipo
    {
        /// <value>La propiedad <c>IdProductoFinalTipo</c> representa el valor identificatorio único de la clasificación del Producto Final.</value>
        public Guid IdProductoFinalTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; } 
    }
}
