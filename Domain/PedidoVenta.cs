using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un PedidoVenta.
    /// </summary>
    public class PedidoVenta
    {
        /// <value>La propiedad <c>IdPedidoVenta</c> representa el valor identificatorio único del Medida.</value>
        public Guid IdPedidoVenta { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico del comprobante, es decir, de la orden de compra.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>Empleado</c> de tipo <see cref="Empleado"/>representa el empleado encargado en enviar la Orden de Compra.</value>
        public Empleado Empleado {  get; set; }

        /// <value>La propiedad <c>Empleado</c> de tipo <see cref="Empleado"/>representa el empleado encargado en enviar la Orden de Compra.</value>
        public Factura Factura { get; set; }

        /// <value>La propiedad <c>EmpresaDatos</c> representa los datos de la empresa al momento de realizar la factura.</value>
        public EmpresaDatosHistoricos EmpresaDatos { get; set; }

        /// <value>La propiedad <c>FechaEmision</c> representa la fecha y hora en la que se emite la Factura.</value>
        public DateTime FechaEmision {  get; set; }


        public EstadoEnum Estado { get; set; }

        public String TESTGIT { get; set; }

        public Cliente Cliente { get; set; }


        public Decimal CondIVACliente { get; set; }


        public String CondicionVenta { get; set; }


        public String Moneda { get; set; }


        public Decimal Subtotal { get; set; }


        public Decimal PorcentajeBonifiacion { get; set; }


        public Decimal BonificacionNominal { get; set; }


        public Decimal Total { get; set; }

        public enum EstadoEnum
        {
            Pendiente,
            Confirmado,
            En_Preparacion,
            Preparado,
            Despachado,
            Entregado,
            Cancelado
        }
    }
}
