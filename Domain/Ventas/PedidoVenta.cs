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
        /// <remarks>
        /// Usualmente sólo las empresas brindan su propio código de orden de compra.
        /// No reemplaza a <see cref="Codigo"/>, que es el código interno generado por el sistema.
        /// </remarks>
        public String CodigoReferenciaCliente { get; set; }

        /// <value>La propiedad <c>EmpleadoVendedor</c> de tipo <see cref="Domain.Empleado"/> representa el empleado responsable de la venta.</value>
        public Empleado EmpleadoVendedor {  get; set; }

        /// <value>La propiedad <c>FechaRecibida</c> representa la fecha y hora en la que se recibió el pedido de venta de cliente.</value>
        public DateTime FechaRecibida {  get; set; }


        public PedidoVentaEstado Estado { get; set; }


        public List<PedidoVentaCambioEstado> HistorialEstados { get; set; }


        public Cliente Cliente { get; set; }

        // MMMM SACAR ESTO
        public Decimal CondIVACliente { get; set; }


        public String CondicionVenta { get; set; }


        public String Moneda { get; set; }


        public Decimal Subtotal { get; set; }


        public Decimal PorcentajeBonifiacion { get; set; }


        public Decimal BonificacionNominal { get; set; }


        public Decimal Total { get; set; }
    }
}
