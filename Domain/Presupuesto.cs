using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un pedido de Presupuesto.
    /// </summary>
    public class Presupuesto
    {
        /// <value>La propiedad <c>IdPresupuesto</c> representa el valor identificatorio único del Presupuesto.</value>
        public Guid IdPresupuesto { get; set; }

        /// <value>La propiedad <c>Codigo</c> representa el valor alfanumérico del comprobante, es decir, del presupuesto.</value>
        public String Codigo { get; set; }

        /// <value>La propiedad <c>EmpleadoSolicitante</c> de tipo <see cref="Empleado"/> representa el empleado que solicitó el Presupuesto.</value>
        public Empleado EmpleadoSolicitante { get; set; }

        /// <value>La propiedad <c>FechaSolicitacion</c> representa la fecha en la que se solicitó el Presupuesto.</value>
        public DateTime FechaSolicitacion { get; set; }

        /// <value>La propiedad <c>Asunto</c> representa el asunto, razón o descripción del por qué se solicitó el Presupuesto.</value>
        public String Asunto { get; set; }

        /// <value>La propiedad <c>ListadoMP</c> de tipo <see cref="List{PresupuestoDetalle}"/>representa el listado de materia prima solicitado a comprar.</value>
        public List<PresupuestoDetalle> ListadoMP { get; set; }

        /// <value>La propiedad <c>TotalAproximado</c> representa el valor aproximado del precio total del presupuesto.</value>
        /// <remarks>Para obtener el valor de TotalAproximado se realiza <code>TotalAproximado = ListadoMP.Sum(detalle => detalle.SubtotalAproximado)</code></remarks>
        public Decimal TotalAproximado { get; set; }
    }
}
