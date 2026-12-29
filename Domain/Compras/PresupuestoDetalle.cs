using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un Detalle de Presupuesto para comprar Materia Prima, generado por un empleado.
    /// </summary>
    /// <remarks>Esta clase se utilizará en el caso de generar un nuevo presupuesto"/>.</remarks>
    public class PresupuestoDetalle : ComprobanteDetalle
    {
        //public Presupuesto Presupuesto { get; set; }

        /// <value>La propiedad <c>IdPresupuestoAsignado</c> representa el valor identificatorio único del presupuesto asociado a este detalle..</value>
        public Guid IdPresupuestoAsignado { get; set; }

        /// <value>La propiedad <c>MateriaPrima</c> de tipo <see cref="ProveedorMercaderia"/> representa la materia prima deseada a comprar.</value>
        public ProveedorMercaderia Mercaderia { get; set; }

        /// <value>La propiedad <c>PrecioUnitarioAproximado</c> representa el precio unitario aproximado de la mercadería del proveedor.</value>
        public Decimal PrecioUnitarioAproximado { get; set; }
    }
}
