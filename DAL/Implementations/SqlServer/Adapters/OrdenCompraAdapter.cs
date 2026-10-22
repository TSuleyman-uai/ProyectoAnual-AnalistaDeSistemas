using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;
using static DAL.Implementations.SqlServer.Adapters.FacturaAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="OrdenCompra"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class OrdenCompraAdapter : IGenericAdapter<OrdenCompra>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="OrdenCompraAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static OrdenCompraAdapter _instance = new OrdenCompraAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de las órdenes de compras.
        /// </summary>
        public static OrdenCompraAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private OrdenCompraAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="OrdenCompra"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="OrdenCompra"/>.</returns>
        public OrdenCompra Adapt(object[] obj)
        {
            try
            {
                return new OrdenCompra()
                {
                    IdOrdenCompra = Guid.Parse(obj[(int)OCCOLUMNA.idoc].ToString()),
                    Codigo = (obj[(int)OCCOLUMNA.codigo].ToString()),
                    FechaEmision = Convert.ToDateTime(obj[(int)OCCOLUMNA.fechaemision]),
                    Proveedor = ProveedorSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)OCCOLUMNA.idproveedor].ToString())),
                    EmpleadoSolicitante = EmpleadoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)OCCOLUMNA.idempleado].ToString())),
                    EmpresaDatos = EmpresaDatosHistoricosSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)OCCOLUMNA.idempresadatoshistoricos].ToString())),
                    CondVenta = obj[(int)OCCOLUMNA.condventa].ToString(),
                    DetalleProductos = OrdenCompraDetalleSqlServerRepository.Current.GetListByIdOrdenCompra(Guid.Parse(obj[(int)OCCOLUMNA.idoc].ToString())),
                    SubtotalOC = Convert.ToDecimal(obj[(int)OCCOLUMNA.subtotaloc]),
                    IVA = Convert.ToDecimal(obj[(int)OCCOLUMNA.iva]),
                    Total = Convert.ToDecimal(obj[(int)OCCOLUMNA.total]),
                    Moneda = obj[(int)OCCOLUMNA.moneda].ToString(),
                    Observaciones = Convert.ToString(obj[(int)OCCOLUMNA.observaciones])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato de la orden de compra dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum OCCOLUMNA
        {
            idoc,
            codigo,
            fechaemision,
            idempresadatoshistoricos,
            idproveedor,
            idempleado,
            condventa,
            subtotaloc,
            iva,
            total,
            moneda,
            observaciones
        }
    }


}
