using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una orden de compra que recibo por parte del cliente. El negocio lo denomina "pedido de venta".
    /// </summary>
    public class PedidoVenta
    {
        /// <value>La propiedad <c>IdPedidoVenta</c> representa el valor identificatorio único del pedido de venta.</value>
        public Guid IdPedidoVenta { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico interno del comprobante; en este caso, del pedido de venta.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>CodigoReferenciaCliente</c> representa el valor alfanumérico de la orden de compra propio del cliente.</value>
        /// <remarks> Usualmente sólo las empresas brindan su propio código de orden de compra. No reemplaza a <see cref="Codigo"/>, que es el código interno generado por el sistema. </remarks>
        public String CodigoReferenciaCliente { get; set; }

        /// <value>La propiedad <c>EmpleadoVendedor</c> de tipo <see cref="Domain.Empleado"/> representa el empleado responsable de la venta.</value>
        public Empleado EmpleadoVendedor {  get; set; }

        /// <value>La propiedad <c>FechaRecibida</c> representa la fecha en la que se recibió el pedido de venta.</value>
        public DateTime FechaRecibida {  get; set; }

        /// <value>La propiedad <c>FechaEntrega</c> representa la fecha en la que el cliente solicita recibir los productos comprados.</value>
        public DateTime FechaEntrega { get; set; }

        /// <value>La propiedad <c>Estado</c> representa el estado actual del pedido de venta.</value>
        public PedidoVentaEstado Estado { get; set; }

        /// <value>La propiedad <c>HistorialEstados</c> representa el historial de cambios de estado del pedido de venta.</value>
        public List<PedidoVentaCambioEstado> HistorialEstados { get; set; }

        /// <value>La propiedad <c>Cliente</c> representa el cliente que realizó el pedido de venta.</value>
        public Cliente Cliente { get; set; }

        /// <value>La propiedad <c>DetalleProductos</c> representa el detalle completo de la lista de productos finales que solicitó comprar el cliente.</value>
        public List<PedidoVentaDetalle> DetalleProductos { get; set; }

        /// <value>La propiedad <c>CondicionVenta</c> representa la condición de venta acordada con el cliente.</value>
        public String CondicionVenta { get; set; }

        /// <value>La propiedad <c>Moneda</c> representa la moneda utilizada en la transacción de la venta.</value>
        /// <remarks>Por el momento, este campo siempre será ARS (Pesos Argentinos).</remarks>
        public String Moneda { get; set; }

        /// <value>La propiedad <c>Subtotal</c> representa el valor de la suma de todos los precios subtotales de cada producto final.</value>
        public Decimal Subtotal { get; set; }

        /// <value>La propiedad <c>PorcentajeBonificacion</c> representa el porcentaje de bonificación presente en el subtotal final.</value>
        /// <remarks>Este valor puede ser nulo, ya que la venta puede no tener ninguna bonificación ni descuento.</remarks>
        public Decimal PorcentajeBonificacion { get; set; }

        /// <value>La propiedad <c>Total</c> representa el valor del precio total a cobrar.</value>
        /// <remarks>Para obtener el valor de Total se realiza <code>Total = Subtotal * (1 − PorcentajeBonificacion / 100)</code></remarks>
        public Decimal Total { get; set; }
    }
}
