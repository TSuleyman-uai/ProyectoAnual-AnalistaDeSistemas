using DAL.Interfaces;
using Domain.Enums;
using DAL.Implementations.SqlServer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Adapters.EnumAdapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="MedidaSubtipo"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class MedidaSubtipoAdapter : IGenericAdapter<MedidaSubtipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MedidaSubtipoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MedidaSubtipoAdapter _instance = new MedidaSubtipoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de subtipos de medida.
        /// </summary>
        public static MedidaSubtipoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MedidaSubtipoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="MedidaSubtipo"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="MedidaSubtipo"/>.</returns>
        public MedidaSubtipo Adapt(object[] obj)
        {
            try
            {
                return new MedidaSubtipo()
                {
                    IdMedidaSubtipo = Guid.Parse(obj[(int)MEDIDASUBTIPOCOLUMNA.idmedidasubtipo].ToString()),
                    MedidaTipo = MedidaTipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MEDIDASUBTIPOCOLUMNA.idmedidatipo].ToString())),
                    Descripcion = obj[(int)MEDIDASUBTIPOCOLUMNA.descripcion].ToString(),
                    Control = obj[(int)MEDIDASUBTIPOCOLUMNA.control].ToString()
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del subtipo de medida dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MEDIDASUBTIPOCOLUMNA
        {
            idmedidasubtipo,
            idmedidatipo,
            descripcion,
            control
        }
    }

}
