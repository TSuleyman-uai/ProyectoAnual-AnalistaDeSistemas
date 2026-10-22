using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los subtipos de Producto Final que interactúan con nuestro sistema.
    /// </summary>
    public class ProductoFinalSubtipo
    {
        /// <value>La propiedad <c>IdProductoFinalSubtipo</c> representa el valor identificatorio único del subtipo de Producto Final.</value>
        public Guid IdProductoFinalSubtipo { get; set; }

        /// <value>La propiedad <c>ProductoFinalTipo</c> de tipo <see cref="ProductoFinalTipo"/> representará a qué Tipo de Producto Final se subgrupará este subtipo.</value>
        public ProductoFinalTipo PFTipo { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la clasificación.</value>
        public string Descripcion { get; set; }

        /// <value>La propiedad <c>MedidasPredeterminadas</c> representa el listado de medidas que corresponden a este subtipo de producto final.</value>
        public List<MedidaSubtipo> MedidasPredeterminadas { get; set; }
    }
}
