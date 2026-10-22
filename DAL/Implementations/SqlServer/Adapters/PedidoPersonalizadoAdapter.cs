using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using static Domain.ProductoFinal;
using static Domain.PedidoPersonalizado;
using DAL.Implementations.SqlServer.Enums;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.MedidaAdapter;
using static DAL.Implementations.SqlServer.Adapters.ProductoFinalAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="PedidoPersonalizado"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class PedidoPersonalizadoAdapter : IGenericAdapter<PedidoPersonalizado>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PedidoPersonalizadoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PedidoPersonalizadoAdapter _instance = new PedidoPersonalizadoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de pedidos personalizados.
        /// </summary>
        public static PedidoPersonalizadoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PedidoPersonalizadoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="PedidoPersonalizado"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="PedidoPersonalizado"/>.</returns>
        public PedidoPersonalizado Adapt(object[] obj)
        {
            try
            {
                ProductoFinalSubtipo pfsubtipo = ProductoFinalSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PPCOLUMNA.idpedidopersonalizadosubtipo].ToString()));

                return new PedidoPersonalizado()
                {
                    IdPedidoPersonalizado = Guid.Parse(obj[(int)PPCOLUMNA.idpedidopersonalizado].ToString()),
                    Codigo = (obj[(int)PPCOLUMNA.codigo].ToString()),
                    Cliente = ClienteSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PPCOLUMNA.idcliente].ToString())),
                    FechaEmision = DateTime.Parse(obj[(int)PPCOLUMNA.fechaemision].ToString()),
                    Estado = (Estados)Enum.Parse(typeof(Estados), obj[(int)PPCOLUMNA.estado].ToString())
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del pedido personalizado dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PPCOLUMNA
        {
            idpedidopersonalizado,
            codigo,
            idcliente,
            fechaemision,
            estado
        }
    }


}
