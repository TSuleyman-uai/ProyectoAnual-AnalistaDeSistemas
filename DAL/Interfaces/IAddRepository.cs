using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    /// <summary>
    /// Define un contrato proporcionando la acción de inserción de entidades en el repositorio.
    /// </summary>
    /// <typeparam name="T">Tipo genérico, cada repositorio lo reemplazara por su entidad administrada.</typeparam>
    public interface IAddRepository<T>
    {
        /// <summary>
        /// Agrega una nueva entidad al repositorio.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref='T'/>.</param>  
        void Add(T obj);
    }
}
