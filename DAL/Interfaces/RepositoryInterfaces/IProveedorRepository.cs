using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Domain.Enums;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de proveedores, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IProveedorRepository : IGenericRepository<Proveedor>
    {
        /// <summary>
        /// Trae la información completa del proveedor habilitado asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos..</returns>
        Proveedor GetByIdPersona(Guid id);

        /// <summary>
        /// Trae la información de todos los proveedores habilitados asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados.</returns>
        List<Proveedor> GetListByIdCondicionFiscal(Guid id);

        /// <summary>
        /// Trae la información completa de los proveedores habilitados asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores habilitados encontrados.</returns>
        List<Proveedor> GetListByIdLocalidad(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcion(Guid id);

        /// <summary>
        /// Trae la información completa del proveedor, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos. Si no existe el proveedor, retorna un null.</returns>
        Proveedor GetByIdPersonaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los proveedores, independientemente de su estado de habilitación, asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados.</returns>
        List<Proveedor> GetListByIdCondicionFiscalIncludingDisabled(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcionIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información completa de los proveedores, independientemente de su estado de habilitación, asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores habilitados encontrados.</returns>
        List<Proveedor> GetListByIdLocalidadIncludingDisabled(Guid id);
    }
}
