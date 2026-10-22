using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad Proveedor.
    /// </summary>
    /// <remarks>Esta clase heredará los atributos de <see cref="Persona"./></remarks>
    public class Proveedor : Persona
    {
        /// <value>La propiedad <c>IdProveedor</c> representa el valor identificatorio único del Proveedor.</value>
        public Guid IdProveedor { get; set; }

        /// <value>La propiedad <c>Tipo</c> de tipo <see cref="CondicionFiscal"/> representará la categoría fiscal que pertenece el Proveedor.</value>
        /// <remarks>Este valor será util para anotar su condición ante el IVA en la Orden de Compra u otro comprobante.</remarks>
        public CondicionFiscal CondicionFiscal { get; set; }

        /// <value>La propiedad <c>RazonSocial</c> representa la razón social del Proveedor.</value>
        /// <remarks>Este valor puede ser nulo, ya que no todos los proveedores tendrán razón social.</remarks>
        public String RazonSocial { get; set; }

        /// <value>La propiedad <c>ListadoMP</c> de tipo <see cref="List{ProveedorMercaderia}"/> representa el listado de materia prima que vende el Proveedor.</value>
        public List<ProveedorMercaderia> ListadoMP { get; set; }

        /// <value>La propiedad <c>Extra</c> representa alguna descripción extra que puede tener el Proveedor.</value>
        /// <remarks>Este valor puede ser nulo.</remarks>
        public String Extra { get; set; }
    }
}
