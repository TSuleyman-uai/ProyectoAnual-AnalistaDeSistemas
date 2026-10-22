using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;
using static DAL.Implementations.SqlServer.Adapters.OrdenCompraDetalleAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Presupuesto"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class PresupuestoAdapter : IGenericAdapter<Presupuesto>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PresupuestoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PresupuestoAdapter _instance = new PresupuestoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de presupuestos.
        /// </summary>
        public static PresupuestoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PresupuestoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Presupuesto"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Presupuesto"/>.</returns>
        public Presupuesto Adapt(object[] obj)
        {
            try
            {
                return new Presupuesto()
                {
                    IdPresupuesto = Guid.Parse(obj[(int)PRESUPUESTOCOLUMNA.idpresupuesto].ToString()),
                    Codigo = (obj[(int)PRESUPUESTOCOLUMNA.codigo].ToString()),
                    EmpleadoSolicitante = EmpleadoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PRESUPUESTOCOLUMNA.idempleadosolicitante].ToString())),
                    FechaSolicitacion = DateTime.Parse(obj[(int)PRESUPUESTOCOLUMNA.fechasolicitacion].ToString()),
                    Asunto = obj[(int)PRESUPUESTOCOLUMNA.asunto].ToString(),
                    ListadoMP = PresupuestoDetalleSqlServerRepository.Current.GetListByIdPresupuesto(Guid.Parse(obj[(int)PRESUPUESTOCOLUMNA.idpresupuesto].ToString())),
                    TotalAproximado = Convert.ToDecimal(obj[(int)PRESUPUESTOCOLUMNA.totalaproximado])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del presupuesto dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PRESUPUESTOCOLUMNA
        {
            idpresupuesto,
            codigo,
            idempleadosolicitante,
            fechasolicitacion,
            asunto,
            totalaproximado
        }
    }


}
