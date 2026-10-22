using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Domain.MateriaPrima;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de un ProveedorMercaderia, entidad que se muestra en el listado de materia prima que vende un determinado proveedor.
    /// </summary>
    public class ProveedorMercaderia
    {
        /// <value>La propiedad <c>IdProveedorMercaderia</c> representa el valor identificatorio único del ProveedorMercaderia.</value>
        public Guid IdProveedorMercaderia { get; set; }

        //public Proveedor Proveedor { get; set; }

        /// <value>La propiedad <c>IdProveedorAsignado</c> representa el valor identificatorio único del proveedor correspondiente a la mercadería..</value>
        public Guid IdProveedorAsignado { get; set; }

        /// <value>La propiedad <c>Nombre</c> representa un nombre o descripción de la materia prima dada por el proveedor.</value>
        public String Nombre { get; set; }

        /// <value>La propiedad <c>Subtipo</c> de tipo <see cref="MateriaPrimaSubtipo"/> representa qué subtipo de Materia prima es.</value>
        public MateriaPrimaSubtipo Subtipo { get; set; }

        /// <value>La propiedad <c>Colores</c> de tipo <see cref="List{Color}<"/> representa los colores que tiene la Materia prima.</value>
        public List<Color> Colores { get; set; }

        /// <value>La propiedad <c>PrecioUnitario</c> representa el precio unitario de venta de la materia prima, puesto por el proveedor.</value>
        public decimal PrecioUnitario { get; set; }

        /// <value>La propiedad <c>UnidadMedida</c> de tipo <see cref="Unidades"/> representa la medida por la que se determina la materia prima.</value>
        public Unidades UnidadMedida { get; set; }

        /// <value>La propiedad <c>FechaLista</c> representa la fecha en la que se ingresó en la base de datos esta relación de proveedor y mercadería.</value>
        public DateTime FechaLista { get; set; }
    }
}
