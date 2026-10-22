using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using static Domain.Proveedor;
using DAL.Implementations.SqlServer.Enums;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Proveedor"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class ProveedorAdapter : IGenericAdapter<Proveedor>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProveedorAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProveedorAdapter _instance = new ProveedorAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de proveedors.
        /// </summary>
        public static ProveedorAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProveedorAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Proveedor"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Proveedor"/>.</returns>
        public Proveedor Adapt(object[] obj)
        {
            try
            {
                Persona personaproveedor = PersonaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PROVEEDORCOLUMNA.idpersona].ToString()));


                return new Proveedor()
                {
                    IdProveedor = Guid.Parse(obj[(int)PROVEEDORCOLUMNA.idproveedor].ToString()),
                    IdPersona = personaproveedor.IdPersona,
                    Nombre = personaproveedor.Nombre,
                    Apellido = personaproveedor.Apellido,
                    CUIL = personaproveedor.CUIL,
                    Domicilio = personaproveedor.Domicilio,
                    Localidad = personaproveedor.Localidad,
                    Email = personaproveedor.Email,
                    Telefono = personaproveedor.Telefono,
                    CondicionFiscal = CondicionFiscalSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)PROVEEDORCOLUMNA.idcondicionfiscal].ToString())),
                    RazonSocial = Convert.ToString(obj[(int)PROVEEDORCOLUMNA.razonsocial]),
                    ListadoMP = ProveedorMercaderiaSqlServerRepository.Current.GetListByIdProveedor(Guid.Parse(obj[(int)PROVEEDORCOLUMNA.idproveedor].ToString())),
                    Extra = Convert.ToString(obj[(int)PROVEEDORCOLUMNA.extra])
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del proveedor dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum PROVEEDORCOLUMNA
        {
            idproveedor,
            idpersona,
            idcondicionfiscal,
            razonsocial,
            extra
        }
    }


}
