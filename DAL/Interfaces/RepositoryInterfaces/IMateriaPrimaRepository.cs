using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace DAL.Interfaces.RepositoryInterfaces
{
    /// <summary>
    /// Define el contrato para los repositorios de materia prima, proporcionando operaciones adicionales a las establecidas por el contrato genérico.
    /// </summary>
    public interface IMateriaPrimaRepository : IGenericRepository<MateriaPrima>
    {
        /// <summary>
        /// Deshabilita todas las materias primas habilitadas provenientes de un proveedor específico.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        void DisableByIdProveedor(Guid id);

         /// <summary>
         /// Habilita todas las materias primas deshabilitadas provenientes de un proveedor específico.
         /// </summary>
         /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        void EnableByIdProveedor(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas habilitados traídos por un proveedor/a específico/a.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados..</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor/a.</param>
        List<MateriaPrima> GetListByIdProveedor(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas habilitados de un tipo de MP en específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima/a.</param>
        List<MateriaPrima> GetListByIdMateriaPrimaTipo(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas habilitados de un subtipo de MP en específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima/a.</param>
        List<MateriaPrima> GetListByIdMateriaPrimaSubtipo(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, traídos por un proveedor/a específico/a.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor/a.</param>
        List<MateriaPrima> GetListByIdProveedorIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, de un tipo de materia prima en específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima/a.</param>
        List<MateriaPrima> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id);

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, de un subtipo de materia prima en específico.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima/a.</param>
        List<MateriaPrima> GetListByIdMateriaPrimaSubtipoIncludingDisabled(Guid id);
    }
}
