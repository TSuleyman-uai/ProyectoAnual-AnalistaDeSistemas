using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    /// <summary>
    /// Define el contrato base para los repositorios, proporcionando los métodos básicos de persistencia y recuperación de entidades.
    /// </summary>
    /// <typeparam name="T">Tipo genérico, cada repositorio lo reemplazara por su entidad administrada.</typeparam>
    public interface IGenericRepository<T> : IAddRepository<T>
    {
        /// <summary>
        /// Actualiza una entidad existente en el repositorio.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref='T'/>.</param>
        void Update(T obj);

        /// <summary>
        /// Deshabilita una entidad mediante un borrado lógico.
        /// </summary>
        /// <param name="id">Código identificatorio de tipo <see cref='Guid'/> del objeto.</param>
        void Disable(Guid id);

        /// <summary>
        /// Habilita una entidad previamente deshabilitada.
        /// </summary>
        /// <param name="id">Código identificatorio de tipo <see cref='Guid'/> del objeto.</param>
        void Enable(Guid id);

        /// <summary>
        /// Obtiene todas las entidades habilitadas del repositorio.
        /// </summary>
        /// <returns>Listado de objetos de tipo <see cref='T'/>.</returns>
        List<T> GetAll();

        /// <summary>
        /// Obtiene una entidad habilitada a partir de su ID.
        /// </summary>
        /// <param name="id">Código identificatorio único de tipo <see cref='Guid'/> del objeto.</param>
        /// <returns>Objeto de tipo <see cref='T'/>.</returns>
        T GetById(Guid id);

        /// <summary>
        /// Obtiene todas las entidades del repositorio, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Listado de objetos de tipo <see cref='T'/>.</returns>
        List<T> GetAllIncludingDisabled();

        /// <summary>
        /// Obtiene una entidad habilitada a partir de su ID, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">El código identificatorio de tipo <see cref='Guid'/> del objeto.</param>
        /// <returns>Objeto de tipo <see cref='T'/>.</returns>
        T GetByIdIncludingDisabled(Guid id);

    }
}
