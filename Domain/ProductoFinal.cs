using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Producto Final.
    /// </summary>
    public class ProductoFinal
    {
        /// <value>La propiedad <c>IdProductoFinal</c> representa el valor identificatorio único del Producto Final.</value>
        public Guid IdProductoFinal { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico identificatorio del Producto Final.</value>
        /// <remarks>Este número se utilizará como número identificatorio del producto final en un comprobante (ya sea factura u orden de compra).</remarks>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Subtipo</c> de tipo <see cref="ProductoFinalSubtipo"/> representa qué subtipo de Producto Final es.</value>
        public ProductoFinalSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa el nombre/descripción del Producto Final.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>Colores</c> de tipo <see cref="List{Domain.Color}"/> representa los colores que tiene el Producto Final.</value>
        public List<Color> Colores { get; set; }

        /// <value>La propiedad <c>MaterialUsado</c> de tipo <see cref="List{MaterialUsado}"/> representa la lista de materia prima utilizada para fabricar este Producto Final.</value>
        public List<MaterialUsado> MaterialUsado { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio unitario del Producto Final.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>Costo</c> representa el costo del Producto Final.</value>
        public decimal Costo { get; set; }

        /// <value>La propiedad <c>Medidas</c> de tipo <see cref="List{ProductoFinalMedidas}"/> representa el listado de medidas que tiene un Producto Final.</value>
        public List<Medida> Medidas { get; set; }

        /// <value>La propiedad <c>Extra</c> representa la descripción extra que puede tener el Producto Final.</value>
        /// <remarks>Este valor puede ser nulo.</remarks>
        public String Extra { get; set; }
    }
}
