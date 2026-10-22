using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Domain.Enums;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de clientes, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        /// <summary>
        /// Trae la información de todos los clientes habilitados asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de persona.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados..</returns>
        Cliente GetByIdPersona(Guid id);

        /// <summary>
        /// Método que devuelve un listado de objetos de tipo <see cref='Cliente'/> a partir del id de un objeto de tipo <see cref='CondicionFiscal'/>.
        /// </summary>
        /// <param name="id">Un id de tipo <see cref='Guid'/>.</param>
        /// <returns>Un listado de objetos de tipo <see cref='Cliente'/> que contengan el <see cref='CondicionFiscal'/> buscado.</returns>
        List<Cliente> GetListByIdCondicionFiscal(Guid id);

        /// <summary>
        /// Trae la información completa de los clientes habilitados asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes habilitados encontrados.</returns>
        List<Cliente> GetListByIdLocalidad(Guid id);

        /// <summary>
        /// Trae la información completa del cliente, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Cliente"/>> cargado con sus respectivos datos.</returns>
        Cliente GetByIdPersonaIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todos los clientes, independientemente de su estado de habilitación, asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados.</returns>
        List<Cliente> GetListByIdCondicionFiscalIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información completa de los clientes, independientemente de su estado de habilitación, asociados al ID de una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Localidad"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados.</returns>
        List<Cliente> GetListByIdLocalidadIncludingDisabled(Guid id);
    }
}
