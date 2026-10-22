using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de una entidad Cliente.
    /// Esta clase heredará los atributos de <see cref="Persona"/>
    /// </summary>
    public class Cliente : Persona
    {
        /// <value>La propiedad <c>IdCliente</c> representa el valor identificatorio único del Cliente.</value>
        public Guid IdCliente { get; set; }

        /// <value>La propiedad <c>Condicion fiscal</c> de tipo <see cref="CondicionFiscal"/> representará la categoría fiscal que pertenece el Cliente.</value>
        /// <remarks>Este valor será util para anotar su condición ante el IVA en la Factura.</remarks>
        public CondicionFiscal CondicionFiscal { get; set; }

        /// <value>La propiedad <c>RazonSocial</c> representa la razón social del Cliente.</value>
        /// <remarks>Este valor puede ser nulo, ya que no todos los clientes tendrán razón social.</remarks>
        public String RazonSocial { get; set; }
    }
}
