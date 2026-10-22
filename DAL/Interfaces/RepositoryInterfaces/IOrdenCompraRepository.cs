using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de órdenes de compra, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IOrdenCompraRepository : IGenericRepository<OrdenCompra>
    {
        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas de un empleado específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        List<OrdenCompra> GetListByIdEmpleado(Guid id);

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas que se le hayan enviado a un proveedor específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        List<OrdenCompra> GetListByIdProveedor(Guid id);

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas que se hayan recibido de un cliente específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        List<OrdenCompra> GetListByIdCliente(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcion(Guid id);

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, de un empleado específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        List<OrdenCompra> GetListByIdEmpleadoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, que se le hayan enviado a un proveedor específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        List<OrdenCompra> GetListByIdProveedorIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, que se hayan recibido de un cliente específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        List<OrdenCompra> GetListByIdClienteIncludingDisabled(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcionIncludingDisabled(Guid id);
    }
}
