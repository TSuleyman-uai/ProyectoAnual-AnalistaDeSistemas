using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de localidades, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface ILocalidadRepository : IGenericRepository<Localidad>
    {
        /// <summary>
        /// Deshabilita todas las localidades habilitadas ubicadas en una localidad específica.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        void DisableByIdProvincia(Guid id);

        /// <summary>
        /// Habilita todas las localidades deshabilitadas ubicadas en una localidad específica.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        void EnableByIdProvincia(Guid id);

        /// <summary>
        /// Trae la información de todas las localidades habilitados a partir del ID de una provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados.</returns>
        List<Localidad> GetListByIdProvincia(Guid id);

        /// <summary>
        /// Trae la información de todas las localidades, independientemente de su estado de habilitación, a partir del ID de una provincia.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la provincia.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Localidad"/>> cargado con los datos de las localidades encontrados.</returns>
        List<Localidad> GetListByIdProvinciaIncludingDisabled(Guid id);
    }
}
