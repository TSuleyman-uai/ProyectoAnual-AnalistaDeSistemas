using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using System.Data.SqlTypes;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Persona"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    public sealed class PersonaAdapter : IGenericAdapter<Persona>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PersonaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PersonaAdapter _instance = new PersonaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de personas.
        /// </summary>
        public static PersonaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PersonaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Persona"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Persona"/>.</returns>
        public Persona Adapt(object[] obj)
        {
            try
            {
                return new Persona()
                {
                    IdPersona = Guid.Parse(obj[(int)PERSONACOLUMNA.idpersona].ToString()),
                    Nombre = obj[(int)PERSONACOLUMNA.nombre].ToString(),
                    Apellido = obj[(int)PERSONACOLUMNA.apellido].ToString(),
                    CUIL = Int64.Parse(obj[(int)PERSONACOLUMNA.cuil].ToString()),
                    Domicilio = obj[(int)PERSONACOLUMNA.domicilio].ToString(),
                    Localidad = LocalidadSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PERSONACOLUMNA.idlocalidad].ToString())),
                    Email = Convert.ToString(obj[(int)PERSONACOLUMNA.email]),
                    Telefono = Int32.Parse(obj[(int)PERSONACOLUMNA.telefono].ToString())

                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del persona dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PERSONACOLUMNA
        {
            idpersona,
            nombre,
            apellido,
            cuil,
            domicilio,
            idlocalidad,
            email,
            telefono
        }

    }


}
