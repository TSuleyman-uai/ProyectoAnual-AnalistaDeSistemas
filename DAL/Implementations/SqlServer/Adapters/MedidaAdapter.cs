using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using static Domain.Medida;
using DAL.Implementations.SqlServer.Enums;
using Domain.Enums;
using static DAL.Implementations.SqlServer.Adapters.MateriaPrimaAdapter;

namespace DAL.Implementations.SqlServer.Adapters
{
    /// <summary>
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="Medida"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class MedidaAdapter : IGenericAdapter<Medida>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MedidaAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MedidaAdapter _instance = new MedidaAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de medidas.
        /// </summary>
        public static MedidaAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MedidaAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="Medida"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="Medida"/>.</returns>
        public Medida Adapt(object[] obj)
        {
            try
            {
                MedidaSubtipo mpsubtipo = MedidaSubtipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MEDIDACOLUMNA.idmedidasubtipo].ToString()));

                return new Medida()
                {
                    IdMedida = Guid.Parse(obj[(int)MEDIDACOLUMNA.idmedida].ToString()),
                    Codigo = obj[(int)MEDIDACOLUMNA.codigo].ToString(),
                    Subtipo = mpsubtipo,
                    Descripcion = obj[(int)MEDIDACOLUMNA.descripcion].ToString(),
                    Unidad = (EnumUnidad)Enum.Parse(typeof(EnumUnidad), obj[(int)MEDIDACOLUMNA.unidad].ToString()),
                    Numero = Convert.ToDecimal(obj[(int)MEDIDACOLUMNA.numero].ToString())       
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del medida dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MEDIDACOLUMNA
        {
            idmedida,
            codigo,
            idmedidasubtipo,
            descripcion,
            unidad,
            numero
        }
    }


}
