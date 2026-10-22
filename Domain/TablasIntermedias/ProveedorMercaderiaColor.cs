using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.TablasIntermedias
{
    /// <summary>
    /// Clase que define las propiedades de un ProveedorMercaderiaColor, la cual describirá el color de la mercadería de un proveedor.
    /// </summary>
    public class ProveedorMercaderiaColor
    {
        /// <value>La propiedad <c>IdProveedorMercaderiaColor</c> representa el valor identificatorio único del ProveedorMercaderiaColor.</value>
        public Guid IdProveedorMercaderiaColor { get; set; }

        /// <value>La propiedad <c>ProveedorMercaderia</c> de tipo <see cref="Domain.ProveedorMercaderia"/> representa la mercadería del proveedor.</value>
        public ProveedorMercaderia ProveedorMercaderia { get; set; }

        /// <value>La propiedad <c>Calidad</c> de tipo <see cref="Domain.Color"/> representa el color.</value>
        public Color Color { get; set; }
    }
}
