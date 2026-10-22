using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="StockMP"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class StockMPAdapter : IGenericAdapter<StockMP>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="StockMateriaPrimaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static StockMPAdapter _instance = new StockMPAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de stocks de materias primas.
        /// </summary>
        public static StockMPAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private StockMPAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="StockMP"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="StockMP"/>.</returns>
        public StockMP Adapt(object[] obj)
        {
            try
            {
                return new StockMP()
                {
                    IdStockMP = Guid.Parse(obj[(int)STOCKMPCOLUMNA.idstockmp].ToString()),
                    IdSucursalAsignada = Guid.Parse(obj[(int)STOCKMPCOLUMNA.idsucursal].ToString()),
                    MateriaPrima = MateriaPrimaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)STOCKMPCOLUMNA.idmateriaprima].ToString())),
                    Cantidad = Convert.ToDecimal(obj[(int)STOCKMPCOLUMNA.cantidad]),
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del stock de materia prima dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum STOCKMPCOLUMNA
        {
            idstockmp,
            idsucursal,
            idmateriaprima,
            cantidad
        }
    }


}
