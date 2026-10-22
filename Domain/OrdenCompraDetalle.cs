using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Detalle de productos dentro de una Orden de Compra.
    /// Esta clase heredará los atributos de <see cref="ComprobanteDetalle"/>
    /// </summary>
    /// <remarks>Esta clase se crea debido a que la Orden de Compra tiene una propiedad característica que es la fecha de entrega de cada producto comprado.</remarks>
    public class OrdenCompraDetalle : ComprobanteDetalle
    {
        /// <value>La propiedad <c>Codigos</c> representa el código numérico identificatorio de la materia prima a comprar.</value>
        public int Codigo { get; set; }

        //public OrdenCompra OrdenCompra { get; set; }

        /// <value>La propiedad <c>IdOrdenCompraAsignada</c> representa el valor identificatorio único de la orden de compra asociada a este detalle.</value>
        public Guid IdOrdenCompraAsignada { get; set; }

        /// <value>La propiedad <c>Producto</c> de tipo <see cref="ProveedorMercaderia"/> representa la materia prima que se va a enlistar en la orden de compra.</value>
        public ProveedorMercaderia Producto { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio unitario histórico de la materia prima a comprar.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>FechaEntrega</c> representa la fecha de entrega deseada de los productos comprados al proveedor.</value>
        public DateTime FechaEntrega { get; set; }
    }
}
