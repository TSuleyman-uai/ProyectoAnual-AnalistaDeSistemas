using DAL.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="EmpresaDatosHistoricos"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class EmpresaDatosHistoricosAdapter : IGenericAdapter<EmpresaDatosHistoricos>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="EmpresaDatosHistoricosAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static EmpresaDatosHistoricosAdapter _instance = new EmpresaDatosHistoricosAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de los datos históricos de la empresa.
        /// </summary>
        public static EmpresaDatosHistoricosAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private EmpresaDatosHistoricosAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="EmpresaDatosHistoricos"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="EmpresaDatosHistoricos"/>.</returns>
        public EmpresaDatosHistoricos Adapt(object[] obj)
        {
            try
            {
                return new EmpresaDatosHistoricos()
                {
                    IdEmpresaDatosHistoricos = Guid.Parse(obj[(int)DATOSHISTORICOSCOLUMNA.idempresadatoshistoricos].ToString()),
                    FechaInicioActividad = Convert.ToDateTime(obj[(int)DATOSHISTORICOSCOLUMNA.fechainicioactividad]),
                    CUIT = obj[(int)DATOSHISTORICOSCOLUMNA.cuit].ToString(),
                    RazonSocial = obj[(int)DATOSHISTORICOSCOLUMNA.razonsocial].ToString(),
                    Domicilio = obj[(int)DATOSHISTORICOSCOLUMNA.domicilio].ToString(),
                    CondicionIVA = obj[(int)DATOSHISTORICOSCOLUMNA.condicioniva].ToString(),
                    FechaVigenciaDesde = Convert.ToDateTime(obj[(int)DATOSHISTORICOSCOLUMNA.fechavigenciadesde]),
                    FechaVigenciaHasta = Convert.ToDateTime(obj[(int)DATOSHISTORICOSCOLUMNA.fechavigenciahasta])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del dato histórico de la empresa dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum DATOSHISTORICOSCOLUMNA
        {
            idempresadatoshistoricos,
            fechainicioactividad,
            cuit,
            razonsocial,
            domicilio,
            condicioniva,
            fechavigenciadesde,
            fechavigenciahasta
        }
    }
}
