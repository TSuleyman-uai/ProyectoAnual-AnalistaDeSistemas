using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Sucursal"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class SucursalAdapter : IGenericAdapter<Sucursal>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="SucursalAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static SucursalAdapter _instance = new SucursalAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de sucursales.
        /// </summary>
        public static SucursalAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private SucursalAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Sucursal"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Sucursal"/>.</returns>
        public Sucursal Adapt(object[] obj)
        {
            try
            {
                return new Sucursal()
                {
                    IdSucursal = Guid.Parse(obj[(int)SUCURSALCOLUMNA.idsucursal].ToString()),
                    Codigo = obj[(int)SUCURSALCOLUMNA.codigo].ToString(),
                    Direccion = obj[(int)SUCURSALCOLUMNA.direccion].ToString(),
                    Localidad = LocalidadSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)SUCURSALCOLUMNA.localidad].ToString())),
                    StockMP = StockMPSqlServerRepository.Current.GetListByIdSucursal(Guid.Parse(obj[(int)SUCURSALCOLUMNA.idsucursal].ToString())),
                    StockPF = StockPFSqlServerRepository.Current.GetListByIdSucursal(Guid.Parse(obj[(int)SUCURSALCOLUMNA.idsucursal].ToString())),
                    EmpleadosAsignados = EmpleadoSqlServerRepository.Current.GetListByIdSucursal(Guid.Parse(obj[(int)SUCURSALCOLUMNA.idsucursal].ToString()))
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del sucursal dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum SUCURSALCOLUMNA
        {
            idsucursal,
            codigo,
            direccion,
            localidad
        }
    }


}
