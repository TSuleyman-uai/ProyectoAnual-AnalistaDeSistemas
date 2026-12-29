using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades del Stock de un Producto Final.
    /// </summary>
    public class StockPF
    {
        /// <value>La propiedad <c>IdStockPF</c> representa el valor identificatorio único del Stock de un producto final.</value>
        public Guid IdStockPF { get; set; }

        //public Sucursal SucursalAsignada { get; set; }

        /// <value>La propiedad <c>IdSucursalAsignada</c> representa el valor identificatorio único de la sucursal que contiene el stock del producto final.</value>
        public Guid IdSucursalAsignada { get; set; }

        /// <value>La propiedad <c>ProductoFinal</c> de tipo <see cref="Domain.ProductoFinal"/> representa el Producto Final al que queremos obtener/actualizar su stock.</value>
        public ProductoFinal ProductoFinal { get; set; }

        /// <value>La propiedad <c>Cantidad</c> representa el número de cantidad de productos finales actuales.</value>
        public decimal Cantidad { get; set; }
    }
}
