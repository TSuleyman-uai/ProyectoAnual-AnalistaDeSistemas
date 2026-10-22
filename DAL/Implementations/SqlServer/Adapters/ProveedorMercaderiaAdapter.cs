using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using static Domain.MateriaPrima;
using DAL.Implementations.SqlServer.Enums;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.ProductoFinalAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="ProveedorMercaderia"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ProveedorMercaderiaAdapter : IGenericAdapter<ProveedorMercaderia>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProveedorMercaderiaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProveedorMercaderiaAdapter _instance = new ProveedorMercaderiaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de las mercaderías de proveedores.
        /// </summary>
        public static ProveedorMercaderiaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProveedorMercaderiaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="ProveedorMercaderia"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="ProveedorMercaderia"/>.</returns>
        public ProveedorMercaderia Adapt(object[] obj)
        {
            try
            {
                MateriaPrimaSubtipo mpsubtipo = MateriaPrimaSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)LISTADOMPCOLUMNA.idproveedormercaderiasubtipo].ToString()));

                return new ProveedorMercaderia()
                {
                    IdProveedorMercaderia = Guid.Parse(obj[(int)LISTADOMPCOLUMNA.idproveedormercaderia].ToString()),
                    IdProveedorAsignado = Guid.Parse(obj[(int)LISTADOMPCOLUMNA.idproveedor].ToString()),
                    Nombre = Convert.ToString(obj[(int)LISTADOMPCOLUMNA.nombre]),
                    Subtipo = mpsubtipo,
                    Color = ColorSqlServerRepository.Current.GetListByIdProveedorMercaderia(Guid.Parse(obj[(int)LISTADOMPCOLUMNA.idproveedormercaderia].ToString())),
                    PrecioUnitario = Convert.ToDecimal(obj[(int)LISTADOMPCOLUMNA.preciounitario]),
                    UnidadMedida = (Unidades)Enum.Parse(typeof(Unidades), obj[(int)LISTADOMPCOLUMNA.unidadmedida].ToString()),
                    FechaLista = Convert.ToDateTime(obj[(int)LISTADOMPCOLUMNA.fechalista])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato de la mercadería del proveedor dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum LISTADOMPCOLUMNA
        {
            idproveedormercaderia,
            idproveedor,
            nombre,
            idproveedormercaderiasubtipo,
            preciounitario,
            unidadmedida,
            fechalista
        }
    }


}
