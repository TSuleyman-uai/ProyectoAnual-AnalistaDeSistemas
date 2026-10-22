using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    /// <summary>
    /// Define el contrato del patrón Adapter utilizado para transformar los datos obtenidos desde la base de datos en entidades del dominio.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad que será construida a partir de los datos recibidos.</typeparam>
    public interface IGenericAdapter<T>
    {
        /// <summary>
        /// Transforma los datos obtenidos provenientes de la base de datos en un objeto de la entidad especificada.
        /// </summary>
        /// <param name="obj">Datos obtenidos de la consulta SQL.</param>
        /// <returns>Un objeto genérico de tipo <see cref="T"/>, construida a partir de los datos recibidos.</returns>
        T Adapt(object[] obj);
    }
}
