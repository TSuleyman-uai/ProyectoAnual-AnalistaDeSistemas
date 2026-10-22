using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de personas, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IPersonaRepository : IGenericRepository<Persona>
    {
        /// <summary>
        /// Trae la información de todas las personas habilitados asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos las personas encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del localidad.</param>
        List<Persona> GetListByIdLocalidad(Guid id);

        /// <summary>
        /// Trae la información de todas las personas, independientemente de su estado de habilitación, asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Persona"/>> cargado con los datos las personas encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del localidad.</param>
        List<Persona> GetListByIdLocalidadIncludingDisabled(Guid id);
    }
}
