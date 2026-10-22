using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de sucursales, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface ISucursalRepository : IGenericRepository<Sucursal>
    {
        /// <summary>
        /// Deshabilita todas las sucursales habilitadas asociadas a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        void DisableByIdLocalidad(Guid id);

        /// <summary>
        /// Habilita todas las sucursales deshabilitadas asociadas a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        void EnableByIdLocalidad(Guid id);

        /// <summary>
        /// Trae la información de todas las sucursales habilitadas asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        List<Sucursal> GetListByIdLocalidad(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcion(Guid id);

        /// <summary>
        /// Trae la información de todas las sucursales, independientemente de su estado de habilitación, asociadas a una localidad.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Sucursal"/>> cargado con los datos de las sucursales encontradas.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        List<Sucursal> GetListByIdLocalidadIncludingDisabled(Guid id);

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string GetDescripcionIncludingDisabled(Guid id);
    }
}
