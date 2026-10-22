using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Enums;
using DAL.Interfaces;
using Domain;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.PedidoPersonalizadoAdapter;
using static Domain.Cliente;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Cliente"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ClienteAdapter : IGenericAdapter<Cliente>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ClienteAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ClienteAdapter _instance = new ClienteAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de clientes.
        /// </summary>
        public static ClienteAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ClienteAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Cliente"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Cliente"/>.</returns>
        public Cliente Adapt(object[] obj)
        {
            try
            {
                // Los clientes heredan los parámetros de la entidad Persona, por lo que es necesario traer todos los datos de tipo Persona a partir del ID del cliente.
                Persona personacliente = PersonaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)CLIENTECOLUMNA.idpersona].ToString()));

                return new Cliente()
                {
                    IdCliente = Guid.Parse(obj[(int)CLIENTECOLUMNA.idcliente].ToString()),
                    IdPersona = personacliente.IdPersona,
                    Nombre = personacliente.Nombre,
                    Apellido = personacliente.Apellido,
                    CUIL = personacliente.CUIL,
                    Domicilio = personacliente.Domicilio,
                    Localidad = personacliente.Localidad,
                    Email = personacliente.Email,
                    Telefono = personacliente.Telefono,
                    CondicionFiscal = CondicionFiscalSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)CLIENTECOLUMNA.idcondicionfiscal].ToString())),
                    RazonSocial = Convert.ToString(obj[(int)CLIENTECOLUMNA.razonsocial])
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del cliente dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum CLIENTECOLUMNA
        {
            idcliente,
            idpersona,
            idcondicionfiscal,
            razonsocial

        }
    }
}
