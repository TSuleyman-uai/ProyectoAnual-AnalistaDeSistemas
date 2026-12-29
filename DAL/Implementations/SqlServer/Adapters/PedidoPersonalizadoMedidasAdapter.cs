using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;
using DAL.Interfaces;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="PedidoPersonalizadoDetalleMedidas"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    public sealed class PedidoPersonalizadoMedidasAdapter : IGenericAdapter<PedidoPersonalizadoDetalleMedidas>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PedidoPersonalizadoMedidasAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PedidoPersonalizadoMedidasAdapter _instance = new PedidoPersonalizadoMedidasAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de las medidas de pedidos personalizados.
        /// </summary>
        public static PedidoPersonalizadoMedidasAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PedidoPersonalizadoMedidasAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="PedidoPersonalizadoDetalleMedidas"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="PedidoPersonalizadoDetalleMedidas"/>.</returns>
        public PedidoPersonalizadoDetalleMedidas Adapt(object[] obj)
        {
            try
            {
                return new PedidoPersonalizadoDetalleMedidas()
                {
                    IdPedidoPersonalizadoDetalleMedidas = Guid.Parse(obj[(int)PEDIDOPERSONALIZADOMEDIDASCOLUMNA.idpedidopersonalizadoemdidas].ToString()),
                    Producto = PedidoPersonalizadoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PEDIDOPERSONALIZADOMEDIDASCOLUMNA.idpedidopersonalizado].ToString())),
                    Medida = MedidaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PEDIDOPERSONALIZADOMEDIDASCOLUMNA.idmedida].ToString()))

                };
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato de la medida del pedido personalizado dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PEDIDOPERSONALIZADOMEDIDASCOLUMNA
        {
            idpedidopersonalizadoemdidas,
            idpedidopersonalizado,
            idmedida
        }
    }


}
