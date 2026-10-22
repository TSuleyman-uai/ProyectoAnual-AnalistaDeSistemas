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
    /// Implementación del patrón Adapter encargada de construir objetos de tipo <see cref="MaterialUsado"/> a partir de la información obtenida de la base de datos.
    /// </summary>
    internal sealed class MaterialUsadoAdapter : IGenericAdapter<MaterialUsado>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del adaptador.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MaterialUsadoAdapter"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MaterialUsadoAdapter _instance = new MaterialUsadoAdapter();

        /// <summary>
        /// Obtiene la instancia única del adaptador de materiales usados.
        /// </summary>
        public static MaterialUsadoAdapter Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MaterialUsadoAdapter()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        /// <summary>
        /// Adapta la información obtenida de la base de datos a un objeto de tipo <see cref="MaterialUsado"/>.
        /// </summary>
        /// <param name="obj">Datos recuperados de la consulta SQL.</param>
        /// <returns> Un objeto de tipo <see cref="MaterialUsado"/>.</returns>
        public MaterialUsado Adapt(object[] obj)
        {
            try
            {
                return new MaterialUsado()
                {
                    IdMaterialUsado = Guid.Parse(obj[(int)MATERIALUSADOCOLUMNA.idmaterialusado].ToString()),
                    IdProductoFinalAsignado = Guid.Parse(obj[(int)MATERIALUSADOCOLUMNA.idproductofinal].ToString()),
                    MateriaPrima = MateriaPrimaSqlServerRepository.Current.GetById(Guid.Parse(obj[(int)MATERIALUSADOCOLUMNA.idmateriaprima].ToString())),
                    CantidadMP = Int32.Parse(obj[(int)MATERIALUSADOCOLUMNA.cantidad].ToString())
                };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Representa la posición de cada dato del material usado dentro del vector de datos obtenido de la base de datos.
        /// </summary>
        /// <remarks>El orden de los elementos debe coincidir con el orden de las columnas devueltas por el stored procedure correspondiente.</remarks>
        public enum MATERIALUSADOCOLUMNA
        {
            idmaterialusado,
            idproductofinal,
            idmateriaprima,
            cantidad
        }
    }


}
