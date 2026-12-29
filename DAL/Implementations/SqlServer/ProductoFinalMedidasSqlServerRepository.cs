using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Tablas_intermedias;
using DAL.Interfaces.RepositoryInterfaces;
using System.Data.SqlClient;
using DAL.Tools;
using DAL.Implementations.SqlServer.Adapters;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las medidas de los productos finales en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ProductoFinalMedidasSqlServerRepository : IProductoFinalMedidasRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProductoFinalMedidasSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProductoFinalMedidasSqlServerRepository _instance = new ProductoFinalMedidasSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las medidas de un producto final.
        /// </summary>
        public static ProductoFinalMedidasSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProductoFinalMedidasSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProductoFinalMedidasInsert";
        }

        private string DisableStatement
        {
            get => "ProductoFinalMedidasDisable";
        }

        private string DisableByIdProductoFinalStatement
        {
            get => "ProductoFinalMedidasDisableByIdProductoFinal";
        }

        private string DisableByIdMedidaStatement
        {
            get => "ProductoFinalMedidasDisableByIdMedida";
        }

        private string EnableStatement
        {
            get => "ProductoFinalMedidasEnable";
        }

        private string EnableByIdProductoFinalStatement
        {
            get => "ProductoFinalMedidasEnableByIdProductoFinal";
        }

        private string EnableByIdMedidaStatement
        {
            get => "ProductoFinalMedidasEnableByIdMedida";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva medida utilizada en un producto final.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProductoFinalMedidas"/>> cargado con los datos de la nueva medida utilizada en un producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(ProductoFinalMedidas obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdProductoFinalMedidas", obj.IdProductoFinalMedidas);
                parametros[1] = new SqlParameter("@IdProductoFinal", obj.Producto.IdProductoFinal);
                parametros[2] = new SqlParameter("@IdMedida", obj.Medida.IdMedida);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita el detalle de medidas habilitado asociado al producto final y a la medida.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid idproductofinal, Guid idmedida)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinal", idproductofinal);
                parametros[1] = new SqlParameter("@IdMedidas", idmedida);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles de medidas habilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles de medidas habilitados asociados a una medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMedida(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedida", id);

                SqlHelper.ExecuteNonQuery(DisableByIdMedidaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita el detalle de medidas deshabilitado asociado al producto final y a la medida.
        /// </summary>
        /// <param name="idproductofinal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <param name="idmedida">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid idproductofinal, Guid idmedida)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinal", idproductofinal);
                parametros[1] = new SqlParameter("@IdMedidas", idmedida);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todos los detalles de medidas deshabilitados asociados a un producto final.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdProductoFinal(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todos los detalles de medidas deshabilitados asociados a una medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMedida(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedida", id);

                SqlHelper.ExecuteNonQuery(EnableByIdMedidaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
