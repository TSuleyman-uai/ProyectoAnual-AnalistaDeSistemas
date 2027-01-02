using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase abstracta que define las propiedades comunes de un cambio de estado de un documento comercial.
    /// </summary>
    /// <typeparam name="TEstado">Tipo del catálogo de estados del documento (por ejemplo, <see cref="PedidoVentaEstado"/>).</typeparam>
    public abstract class CambioEstado<TEstado> where TEstado : class
    {
        /// <value>La propiedad <c>IdCambioEstado</c> representa el valor identificatorio único del cambio de estado.</value>
        public Guid IdCambioEstado { get; set; }

        /// <value>La propiedad <c>EstadoAnterior</c> representa el estado que tenía el documento antes del cambio, o <see langword="null"/> en el primer registro del historial.</value>
        public TEstado EstadoAnterior { get; set; }

        /// <value>La propiedad <c>EstadoNuevo</c> representa el estado que toma el documento a partir de este cambio.</value>
        public TEstado EstadoNuevo { get; set; }

        /// <value>La propiedad <c>EmpleadoResponsable</c> representa el empleado que realizó el cambio de estado.</value>
        public Empleado EmpleadoResponsable { get; set; }

        /// <value>La propiedad <c>FechaCambio</c> representa la fecha y hora en la que se realizó el cambio de estado.</value>
        public DateTime FechaCambio { get; set; }

        /// <value>La propiedad <c>Observaciones</c> representa los comentarios del empleado sobre el cambio de estado, o <see langword="null"/> si no los hay.</value>
        public string Observaciones { get; set; }
    }
}
