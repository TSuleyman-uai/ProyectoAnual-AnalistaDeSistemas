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
    /// Esta clase provee los métodos necesarios para gestionar la información de las medidas de los pedidos personalizados en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class PedidoPersonalizadoDetalleMedidasSqlServerRepository : IPedidoPersonalizadoDetalleMedidasRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PedidoPersonalizadoDetalleMedidasSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PedidoPersonalizadoDetalleMedidasSqlServerRepository _instance = new PedidoPersonalizadoDetalleMedidasSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las medidas de un detalle de pedido personalizado.
        /// </summary>
        public static PedidoPersonalizadoDetalleMedidasSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PedidoPersonalizadoDetalleMedidasSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasInsert";
        }

        private string DisableStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasDisable";
        }

        private string DisableByIdPedidoPersonalizadoStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasDisableByIdPedidoPersonalizado";
        }

        private string DisableByIdMedidaStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasDisableByIdMedida";
        }

        private string EnableStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasEnable";
        }

        private string EnableByIdPedidoPersonalizadoStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasEnableByIdPedidoPersonalizado";
        }

        private string EnableByIdMedidaStatement
        {
            get => "PedidoPersonalizadoDetalleMedidasEnableByIdMedida";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva medida utilizada en un detalle de pedido personalizado.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="PedidoPersonalizadoDetalleMedidas"/>> cargado con los datos de la nueva medida utilizada en un detalle de pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(PedidoPersonalizadoDetalleMedidas obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalleMedida", obj.IdPedidoPersonalizadoDetalleMedidas);
                parametros[1] = new SqlParameter("@IdPedidoPersonalizadoDetalle", obj.ProductoDetalle.IdPedidoPersonalizadoDetalle);
                parametros[2] = new SqlParameter("@IdMedida", obj.Medida.IdMedida);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita un detalle de medidas habilitado de un detalle de pedido personalizado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de medidas de un detalle de pedido personalizado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid idpedidopersonalizadodetalle, Guid idmedida)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalle", idpedidopersonalizadodetalle);
                parametros[1] = new SqlParameter("@IdMedidas", idmedida);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles de medidas habilitados asociados a un detalle de pedido personalizado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de pedido personalizado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdPedidoPersonalizadoDetalle(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalle", id);

                SqlHelper.ExecuteNonQuery(DisableByIdPedidoPersonalizadoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles de medidas habilitados utilizados en detalles de pedidos personalizados asociados a una medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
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
        /// Habilita un detalle de medidas deshabilitado de un detalle de pedido personalizado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de medidas de un detalle de pedido personalizado deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid idpedidopersonalizadodetalle, Guid idmedida)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalle", idpedidopersonalizadodetalle);
                parametros[1] = new SqlParameter("@IdMedidas", idmedida);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todos los detalles de medidas deshabilitados asociados a un detalle de pedido personalizado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdPedidoPersonalizadoDetalle(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalle", id);

                SqlHelper.ExecuteNonQuery(EnableByIdPedidoPersonalizadoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// Habilita todos los detalles de medidas deshabilitados utilizados en detalles de pedidos personalizados asociados a una medida.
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
