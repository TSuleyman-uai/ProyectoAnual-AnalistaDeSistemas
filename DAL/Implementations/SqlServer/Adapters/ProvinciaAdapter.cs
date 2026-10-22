using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Provincia"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ProvinciaAdapter : IGenericAdapter<Provincia>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProvinciaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProvinciaAdapter _instance = new ProvinciaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de provincias.
        /// </summary>
        public static ProvinciaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProvinciaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Provincia"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Provincia"/>.</returns>
        public Provincia Adapt(object[] obj)
        {
            try
            {
                return new Provincia()
                {
                    IdProvincia = Guid.Parse(obj[(int)PROVINCIACOLUMNA.idprovincia].ToString()),
                    Nombre = obj[(int)PROVINCIACOLUMNA.nombre].ToString()
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato de la provincia dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PROVINCIACOLUMNA
        {
            idprovincia,
            nombre
        }
    }


}
