using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una Factura, comprobante utilizado al registrar una accion de compra-venta.
    /// </summary>
    public class Factura
    {
        /// <value>La propiedad <c>IdFactura</c> representa el valor identificatorio único de la Factura.</value>
        public Guid IdFactura { get; set; }

        //Datos de la Factura
        /// <value>La propiedad <c>Codigo</c> representa el valor alfanúmerico del comprobante, es decir, de la Factura.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>FechaEmision</c> representa la fecha y hora en la que se emite la Factura.</value>
        public DateTime FechaEmision { get; set; }

        /// <value>La propiedad <c>PedidoVenta</c> de tipo <see cref="Domain.PedidoVenta"/> representa el pedido de venta que origina la Factura.</value>
        public PedidoVenta PedidoVenta { get; set; }


        // Datos de la Empresa
        /// <value>La propiedad <c>EmpresaDatos</c> representa los datos de la empresa al momento de realizar la factura.</value>
        public EmpresaDatosHistoricos EmpresaDatos { get; set; }


        //Datos del Cliente
        /// <value>La propiedad <c>Cliente</c> de tipo <see cref="Domain.Cliente"/> representa el Cliente que nos compra los productos finales.</value>
        public Cliente Cliente { get; set; }

        /// <value>La propiedad <c>CondVenta</c> representa la condición de venta acordada con el cliente.</value>
        public String CondVenta { get; set; }

        /// <value>La propiedad <c>MedioPago</c> de tipo representa el medio de pago utilizado por el cliente para realizar la compra.</value>
        public MedioPago MedioPago { get; set; }

        // Detalle de los productos vendidos
        /// <value>La propiedad <c>DetalleProductos</c> de tipo <see cref="List{FacturaDetalle}"/> representa el detalle completo de la lista de productos finales vendidos al cliente.</value>
        public List<FacturaDetalle> DetalleProductos { get; set; }


        // Detalle finales de la factura.
        /// <value>La propiedad <c>SubtotalFact</c> representa el valor de la suma de todos los precios subtotales de cada producto final.</value>
        public decimal SubtotalFact { get; set; }

        /// <value>La propiedad <c>PorcentajeBonificacion</c> representa el porcentaje de bonificación presente en el subtotal final.</value>
        /// <remarks>Este valor puede ser nulo, ya que la venta puede no tener ninguna bonificación ni descuento.</remarks>
        public decimal PorcentajeBonificacion { get; set; }

        /// <value>La propiedad <c>BonifFact</c> representa la bonificación aplicable al subtotal de la factura.</value>
        /// <remarks>Para obtener el valor de BonifFact se realiza: <code>BonifFact = SubtotalFact * PorcentajeBonificacion</code></remarks>
        public decimal BonifFact { get; set; }

        /// <value>La propiedad <c>Total</c> representa el valor del precio total a cobrar.</value>
        /// <remarks>Para obtener el valor de Total se realiza <code>Total = SubtotalFact - BonifFact</code></remarks>
        public decimal Total { get; set; }

        /// <value>La propiedad <c>Moneda</c> representa la moneda utilizada en la transacción de la venta.</value>
        /// <remarks>Por el momento, este campo siempre será ARS (Pesos Argentinos).</remarks>
        public String Moneda { get; set; }

        /// <value>La propiedad <c>CAE</c> representa el CAE (Código de Autorización Electrónico), un número de 14 dígitos, de la Factura.</value>
        /// <remarks>Creo que este valor lo asigna el sistema externo de la AFIP.</remarks>
        public long CAE { get; set; }

        /// <value>La propiedad <c>FechaVencimiento</c> representa la fecha límite de la Factura en la que el cliente puede cancelar su compra de productos.</value>
        public DateTime FechaVencimiento { get; set; }

    }
}
