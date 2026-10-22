using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad Carrito, es decir, el listado de productos finales deseados a comprar por el Cliente.
    /// </summary>
    public class Carrito
    {
        /// <value>La propiedad <c>IdCarrito</c> representa el valor identificatorio único del Carrito.</value>
        public Guid IdCarrito { get; set; }

        /// <value>La propiedad <c>Cliente</c> representa el Cliente que generó el Carrito.</value>
        public Cliente Cliente { get; set; }

        /// <value>La propiedad <c>Productos</c> de tipo <see cref="List{ProductoFinal}"/> representa el listado de productos finales que el Cliente desea comprar.</value>
        public List<ProductoFinal> Productos { get; set; }

        /// <value>La propiedad <c>PrecioTotal</c> representa el precio total a pagar por el pedido de productos finales.</value>
        public double PrecioTotal { get; set; }

        /// <value>La propiedad <c>Pago</c> de tipo <see cref="MetodosPago"/> representa el método de pago elegido.</value>
        public MetodosPago Pago { get; set; }

        /// <value>La propiedad <c>MetodosPago</c> representa un enum de los distintos métodos de pago disponibles.</value>
        public enum MetodosPago 
        { 
            Contado,
            TransferenciaBancaria,
            MercadoPago,
            TarjetaDébito,
            TarjetaCrédito
        }
    }
}
