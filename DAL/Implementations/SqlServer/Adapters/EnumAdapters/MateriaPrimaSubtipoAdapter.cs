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
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="MateriaPrimaSubtipo"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class MateriaPrimaSubtipoAdapter : IGenericAdapter<MateriaPrimaSubtipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaSubtipoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaSubtipoAdapter _instance = new MateriaPrimaSubtipoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de subtipos de materia prima.
        /// </summary>
        public static MateriaPrimaSubtipoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaSubtipoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="MateriaPrimaSubtipo"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="MateriaPrimaSubtipo"/>.</returns>
        public MateriaPrimaSubtipo Adapt(object[] obj)
        {
            try
            {
                return new MateriaPrimaSubtipo()
                {
                    IdMateriaPrimaSubtipo = Guid.Parse(obj[(int)MATERIAPRIMASUBTIPOCOLUMNA.idmateriaprimasubtipo].ToString()),
                    MPTipo = MateriaPrimaTipoSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIAPRIMASUBTIPOCOLUMNA.idmateriaprimatipo].ToString())),
                    Descripcion = obj[(int)MATERIAPRIMASUBTIPOCOLUMNA.descripcion].ToString()
                };
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Representa la posición de cada dato del subtipo de materia prima dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MATERIAPRIMASUBTIPOCOLUMNA
        {
            idmateriaprimasubtipo,
            idmateriaprimatipo,
            descripcion
        }
    }

}
