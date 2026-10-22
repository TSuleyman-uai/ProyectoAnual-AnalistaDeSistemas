using DAL.Implementations.SqlServer;
using DAL.Implementations.SqlServer.Enums;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Interfaces.RepositoryInterfaces.Enums;
using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Factory
{
    /// <summary>
    /// Implementa el patrón de diseño Factory, proporcionando el repositorio correspondiente según el motor de persistencia configurado para la aplicación.
    /// </summary>
    /// <remarks>
    /// La implementación concreta de cada repositorio se determina a partir del valor configurado en la clave <c>Backend</c> del archivo de configuración. 
    /// Esto permite cambiar el origen de los datos sin modificar el código ni el programa durante producción.
    /// </remarks>
    public sealed class FactoryDAL
    {
        #region Singleton
        /// <summary>
        /// Instancia única de la clase <see cref="FactoryDAL"/>.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="FactoryDAL"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static FactoryDAL _instance = new FactoryDAL();

        /// <summary>
        /// Obtiene la instancia única de la clase..
        /// </summary>
        public static FactoryDAL Current
        {
            get
            { 
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private FactoryDAL()
        {
            //Implement here the initialization code
        }
        #endregion

        /// <summary>
        /// Almacena el nombre del motor de persistencia configurado para la aplicación.
        /// </summary>
        private String backend = ConfigurationManager.AppSettings["Backend"];

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de personas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IPersonaRepository"/>.</returns>
        public IPersonaRepository GetPersonaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PersonaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de provincias, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{Provincia}"/>.</returns>
        public IGenericRepository<Provincia> GetProvinciaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProvinciaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de localidades, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="ILocalidadRepository"/>.</returns>
        public ILocalidadRepository GetLocalidadRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return LocalidadSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de sucursales, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="ISucursalRepository"/>.</returns>
        public ISucursalRepository GetSucursalRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return SucursalSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de clientes, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IClienteRepository"/>.</returns>
        public IClienteRepository GetClienteRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ClienteSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de empleados, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IEmpleadoRepository"/>.</returns>
        public IEmpleadoRepository GetEmpleadoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return EmpleadoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de facturas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IFacturaRepository"/>.</returns>
        public IFacturaRepository GetFacturaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return FacturaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de detalles de facturas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IFacturaDetalleRepository"/>.</returns>
        public IFacturaDetalleRepository GetFacturaDetalleRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return FacturaDetalleSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de materias primas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IMateriaPrimaRepository"/>.</returns>
        public IMateriaPrimaRepository GetMateriaPrimaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MateriaPrimaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de materiales usados, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IMaterialUsadoRepository"/>.</returns>
        public IMaterialUsadoRepository GetMaterialUsadoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MaterialUsadoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de medidas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IMedidaRepository"/>.</returns>
        public IMedidaRepository GetMedidaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MedidaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de órdenes de compra, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IOrdenCompraRepository"/>.</returns>
        public IOrdenCompraRepository GetOrdenCompraRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return OrdenCompraSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de detalles de órdenes de compra, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IOrdenCompraDetalleRepository"/>.</returns>
        public IOrdenCompraDetalleRepository GetOrdenCompraDetalleRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return OrdenCompraDetalleSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de pedidos personalizados, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IPedidoPersonalizadoRepository"/>.</returns>
        public IPedidoPersonalizadoRepository GetPedidoPersonalizadoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PedidoPersonalizadoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de presupuestos, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IPresupuestoRepository"/>.</returns>
        public IPresupuestoRepository GetPresupuestoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PresupuestoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de detalles de presupuestos, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IPresupuestoDetalleRepository"/>.</returns>
        public IPresupuestoDetalleRepository GetPresupuestoDetalleRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PresupuestoDetalleSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de productos finales, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IProductoFinalRepository"/>.</returns>
        public IProductoFinalRepository GetProductoFinalRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProductoFinalSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de proveedores, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IProveedorRepository"/>.</returns>
        public IProveedorRepository GetProveedorRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProveedorSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de mercaderías de proveedores, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IProveedorMercaderiaRepository"/>.</returns>
        public IProveedorMercaderiaRepository GetProveedorMercaderiaRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProveedorMercaderiaSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de stocks de materias primas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IStockMPRepository"/>.</returns>
        public IStockMPRepository GetStockMPRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return StockMPSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de stocks de productos finales, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IStockPFRepository"/>.</returns>
        public IStockPFRepository GetStockPFRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return StockPFSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de condiciones fiscales, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{CondicionFiscal}"/>.</returns>
        public IGenericRepository<CondicionFiscal> GetCondicionFiscalRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return CondicionFiscalSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de tipos de medida, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{MedidaTipo}"/>.</returns>
        public IGenericRepository<MedidaTipo> GetMedidaTipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MedidaTipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de tipos de producto final, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{ProductoFinalTipo}"/>.</returns>
        public IGenericRepository<ProductoFinalTipo> GetProductoFinalTipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProductoFinalTipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de tipos de materia prima, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{MateriaPrimaTipo}"/>.</returns>
        public IGenericRepository<MateriaPrimaTipo> GetMateriaPrimaTipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MateriaPrimaTipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de subtipos de materia prima, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IMateriaPrimaSubtipoRepository"/>.</returns>
        public IMateriaPrimaSubtipoRepository GetMateriaPrimaSubtipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MateriaPrimaSubtipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de subtipos de medidas, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IMedidaSubtipoRepository"/>.</returns>
        public IMedidaSubtipoRepository GetMedidaSubtipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MedidaSubtipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de subtipos de producto final, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IProductoFinalSubtipoRepository"/>.</returns>
        public IProductoFinalSubtipoRepository GetProductoFinalSubtipoRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProductoFinalSubtipoSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de calidades de materia prima, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IGenericRepository{MateriaPrimaCalidad}"/>.</returns>
        public IGenericRepository<MateriaPrimaCalidad> GetMateriaPrimaCalidadRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return MateriaPrimaCalidadSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de medidas de pedidos personalizados, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IPedidoPersonalizadoDetalleMedidasRepository"/>.</returns>
        public IPedidoPersonalizadoDetalleMedidasRepository GetPedidoPersonalizadoDetalleMedidasRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return PedidoPersonalizadoDetalleMedidasSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de medidas de productos finales, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IProductoFinalMedidasRepository"/>.</returns>
        public IProductoFinalMedidasRepository GetProductoFinalMedidasRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return ProductoFinalMedidasSqlServerRepository.Current;
                default:
                    return null;
            }
        }

        /// <summary>
        /// Obtiene el repositorio correspondiente para la gestión de calidades de las materias primas en stock, según el motor de persistencia configurado.
        /// </summary>
        /// <returns>Una implementación de <see cref="IStockMPCalidadRepository"/>.</returns>
        public IStockMPCalidadRepository GetStockMPCalidadRepository()
        {
            switch (backend)
            {
                case "SqlServer":
                    return StockMPCalidadSqlServerRepository.Current;
                default:
                    return null;
            }
        }
    }
}
