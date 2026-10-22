using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un ProductoFinalMedidas, la cual contendrá la medida que utilizará un producto final.
    /// </summary>
    public class ProductoFinalMedidas
    {
        /// <value>La propiedad <c>IdProductoFinalMedidas</c> representa el valor identificatorio único del ProductoFinalMedidas.</value>
        public Guid IdProductoFinalMedidas { get; set; }

        /// <value>La propiedad <c>Producto</c> de tipo <see cref="ProductoFinal"/> representa el Producto Final.</value>
        public ProductoFinal Producto { get; set; }

        /// <value>La propiedad <c>Medida</c> de tipo <see cref="Domain.Medida"/> representa cuál Medida se utiliza al fabricar el producto.</value>
        public Medida Medida { get; set; }
    }
}
