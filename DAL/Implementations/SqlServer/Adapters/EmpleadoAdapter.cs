using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using Domain;
using static Domain.Empleado;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Empleado"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class EmpleadoAdapter : IGenericAdapter<Empleado>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="EmpleadoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static EmpleadoAdapter _instance = new EmpleadoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de empleados.
        /// </summary>
        public static EmpleadoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private EmpleadoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Empleado"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Empleado"/>.</returns>
        public Empleado Adapt(object[] obj)
        {
            try
            {
                Persona personaempleado = PersonaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)EMPLEADOCOLUMNA.idpersona].ToString()));
                return new Empleado()
                {
                    IdEmpleado = Guid.Parse(obj[(int)EMPLEADOCOLUMNA.idempleado].ToString()),
                    IdPersona = personaempleado.IdPersona,
                    Nombre = personaempleado.Nombre,
                    Apellido = personaempleado.Apellido,
                    CUIL = personaempleado.CUIL,
                    Domicilio = personaempleado.Domicilio,
                    Localidad = personaempleado.Localidad,
                    Email = personaempleado.Email,
                    Telefono = personaempleado.Telefono,
                    Puesto = obj[(int)EMPLEADOCOLUMNA.puesto].ToString(),
                    FechaIngreso = Convert.ToDateTime(obj[(int)EMPLEADOCOLUMNA.fechaingreso].ToString()),
                    IdSucursalAsignada = Guid.Parse(obj[(int)EMPLEADOCOLUMNA.idsucursalasignada].ToString()),
                    FechaNac = DateTime.Parse(obj[(int)EMPLEADOCOLUMNA.fechanac].ToString()),
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del empleado dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum EMPLEADOCOLUMNA
        {
            idempleado,
            idpersona,
            puesto,
            fechaingreso,
            fechanac,
            idsucursalasignada
        }
    }


}
