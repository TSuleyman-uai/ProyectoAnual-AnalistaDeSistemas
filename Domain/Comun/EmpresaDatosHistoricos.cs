using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que define las propiedades de los datos históricos de la empresa.
    /// </summary>
    public class EmpresaDatosHistoricos
    {
        /// <value>La propiedad <c>IdEmpresaDatosHistoricos</c> representa el valor identificatorio único del dato histórico de la empresa.</value>
        public Guid IdEmpresaDatosHistoricos { get; set; }

        /// <value>La propiedad <c>FechaInicioActividad</c> representa la fecha de inicio de actividad de la empresa.</value>
        public DateTime FechaInicioActividad { get; set; }

        /// <value>La propiedad <c>CUIT</c> representa el CUIT de la empresa.</value>
        public string CUIT { get; set; }

        /// <value>La propiedad <c>RazonSocial</c> representa la razón social de la empresa.</value>
        public string RazonSocial { get; set; }

        /// <value>La propiedad <c>Domicilio</c> representa el domicilio fiscal de la empresa.</value>
        public string Domicilio { get; set; }

        /// <value>La propiedad <c>CondicionIVA</c> representa la condición frente al IVA de la empresa.</value>
        public string CondicionIVA { get; set; }

        /// <value>La propiedad <c>FechaVigenciaDesde</c> representa la fecha de inicio de vigencia de estos datos de la empresa.</value>
        public DateTime FechaVigenciaDesde { get; set; }

        /// <value>La propiedad <c>FechaVigenciaHasta</c> representa la fecha de fin de vigencia de estos datos de la empresa.</value>
        public DateTime FechaVigenciaHasta { get; set; }
    }
}
