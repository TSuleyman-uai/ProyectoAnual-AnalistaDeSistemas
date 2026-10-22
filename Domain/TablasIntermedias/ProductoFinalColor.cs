using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un ProductoFinalColor, la cual describirá el color del producto final.
    /// </summary>
    public class ProductoFinalColor
    {
        /// <value>La propiedad <c>IdProductoFinalColor</c> representa el valor identificatorio único del ProductoFinalColor.</value>
        public Guid IdProductoFinalColor { get; set; }

        /// <value>La propiedad <c>ProductoFinal</c> de tipo <see cref="Domain.ProductoFinal"/> representa el producto final.</value>
        public ProductoFinal ProductoFinal { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="Domain.Color"/> representa el color.</value>
        public Color Color { get; set; }
    }
}
