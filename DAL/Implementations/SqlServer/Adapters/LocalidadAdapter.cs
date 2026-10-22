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
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Localidad"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class LocalidadAdapter : IGenericAdapter<Localidad>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="LocalidadAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static LocalidadAdapter _instance = new LocalidadAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de localidades.
        /// </summary>
        public static LocalidadAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private LocalidadAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Localidad"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Localidad"/>.</returns>
        public Localidad Adapt(object[] obj)
        {
            try
            {
                return new Localidad()
                {
                    IdLocalidad = Guid.Parse(obj[(int)LOCALIDADCOLUMNA.idlocalidad].ToString()),
                    Nombre = obj[(int)LOCALIDADCOLUMNA.nombre].ToString(),
                    CodigoPostal = obj[(int)LOCALIDADCOLUMNA.codigopostal].ToString(),
                    Provincia = ProvinciaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)LOCALIDADCOLUMNA.idprovincia].ToString()))
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del localidad dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum LOCALIDADCOLUMNA
        {
            idlocalidad,
            nombre,
            codigopostal,
            idprovincia
        }
    }


}
