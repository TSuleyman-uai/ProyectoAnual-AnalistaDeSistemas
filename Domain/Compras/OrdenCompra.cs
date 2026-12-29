using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una orden de compra que se envía al proveedor.
    /// </summary>
    public class OrdenCompra
    {
        /// <value>La propiedad <c>IdOrdenCompra</c> representa el valor identificatorio único de la Orden de Compra.</value>
        public Guid IdOrdenCompra { get; set; }

        // Datos de la OC
        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico del comprobante, es decir, de la orden de compra.</value>
        public long Codigo { get; set; }

        /// <value>La propiedad <c>FechaEmision</c> representa la fecha y hora en la que se emite la Orden de Compra.</value>
        public DateTime FechaEmision { get; set; }


        //Datos del Proveedor
        /// <value>La propiedad <c>Proveedor</c> de tipo <see cref="Domain.Proveedor"/>representa el Proveedor que nos vende la materia prima.</value>
        public Proveedor Proveedor { get; set; }


        // Datos del Comprador (nosotros, la empresa)
        /// <value>La propiedad <c>EmpleadoSolicitante</c> de tipo <see cref="Empleado"/>representa el empleado encargado en enviar la Orden de Compra.</value>
        public Empleado EmpleadoSolicitante { get; set; }

        /// <value>La propiedad <c>EmpresaDatos</c> representa los datos de la empresa al momento de realizar la factura.</value>
        public EmpresaDatosHistoricos EmpresaDatos { get; set; }

        /// <value>La propiedad <c>CondVenta</c> representa la condición de venta aplicada por la empresa (nosotros) en la Orden de Compra.</value>
        /// <remarks>Esta condición de venta esta relacionada con el método de pago elegido por el Cliente.</remarks>
        public String CondVenta { get; set; }


        // Detalle de los productos comprados
        /// <value>La propiedad <c>DetalleProductos</c> de tipo <see cref="List{OrdenCompraDetalle}"/> representa el detalle completo de la lista de productos comprados al Proveedor.</value>
        public List<OrdenCompraDetalle> DetalleProductos { get; set; }


        //Detalles finales
        /// <value>La propiedad <c>SubtotalOC</c> representa el valor de la suma de todos los precios subtotales de cada materia prima/producto comprado al Proveedor.</value>
        public decimal SubtotalOC { get; set; }

        /// <value>La propiedad <c>IVA</c> representa el porcentaje de IVA (Impuesto al Valor Agregado) que se aplica al subtotal de la Orden de Compra.</value>
        public decimal IVA { get; set; }

        /// <value>La propiedad <c>SubtotalOCIVA</c> representa el valor del impuesto aplicado al subtotal de la Orden de Compra.</value>
        /// <remarks>Para obtener el valor de SubtotalOCIVa se realiza: <code>SubtotalOCIVA = SubtotalOC + (SubtotalOC * IVA / 100)</code></remarks>
        public decimal SubtotalOCIVA { get; set; }

        /// <value>La propiedad <c>Total</c> representa el valor del precio total de la Orden de Compra.</value>
        /// <remarks>Para obtener el valor de Total se realiza: <code>Total = SubtotalOC * IVA</code>.</remarks>
        public decimal Total { get; set; }

        /// <value>La propiedad <c>Moneda</c> representa la moneda utilizada en la transacción de la Orden de Compra.</value>
        public String Moneda { get; set; }

        /// <value>La propiedad <c>Observaciones</c> representa una descripción u observaciones extra que ocurren durante la transacción de la Orden de Compra.</value>
        /// <remarks>Este valor puede ser nulo.</remarks>
        public String Observaciones { get; set; }
    }
}
