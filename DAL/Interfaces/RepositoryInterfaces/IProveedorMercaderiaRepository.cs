using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de las mercaderías de los proveedores, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IProveedorMercaderiaRepository : IGenericRepository<ProveedorMercaderia>
    {
        ///// <summary>
        ///// Asigna la mercadería a un proveedor existente.
        ///// </summary>
        ///// <param name="idproveedormercaderia">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la mercaderia.</param>
        ///// <param name="idproveedor">Objeto de tipo <see cref="Guid"/>> cargado con el ID del proveedor.</param>
        //void AsignarProveedor(Guid idproveedormercaderia, Guid proveedor);

        /// <summary>
        /// Deshabilita todas las mercaderías habilitadas asociadas a un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        void DisableByIdProveedor(Guid id);

        /// <summary>
        /// Habilita todas las mercaderías deshabilitadas asociadas a un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        void EnableByIdProveedor(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías del proveedor encontrado habilitadas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        List<ProveedorMercaderia> GetListByIdProveedor(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas de proveedores asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        List<ProveedorMercaderia> GetListByIdMateriaPrimaTipo(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas de proveedores asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima.</param>
        List<ProveedorMercaderia> GetListByIdMateriaPrimaSubtipo(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías del proveedor encontrado.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        List<ProveedorMercaderia> GetListByIdProveedorIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, de proveedores asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        List<ProveedorMercaderia> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, de proveedores asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima habilitado.</param>
        List<ProveedorMercaderia> GetListByIdMateriaPrimaSubtipoIncludingDisabled(Guid id);
    }
}
