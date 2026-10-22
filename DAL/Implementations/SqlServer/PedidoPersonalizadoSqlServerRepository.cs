using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los pedidos personalizados en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class PedidoPersonalizadoSqlServerRepository : IPedidoPersonalizadoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PedidoPersonalizadoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PedidoPersonalizadoSqlServerRepository _instance = new PedidoPersonalizadoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los pedidos personalizados.
        /// </summary>
        public static PedidoPersonalizadoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PedidoPersonalizadoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "PedidoPersonalizadoInsert";
        }

        private string UpdateStatement
        {
            get => "PedidoPersonalizadoUpdate";
        }

        private string DisableStatement
        {
            get => "PedidoPersonalizadoDisable";
        }

        private string DisableByIdClienteStatement
        {
            get => "PedidoPersonalizadoDisableByIdCliente";
        }

        private string EnableStatement
        {
            get => "PedidoPersonalizadoEnable";
        }

        private string EnableByIdClienteStatement
        {
            get => "PedidoPersonalizadoEnableByIdCliente";
        }

        private string SelectOneStatement
        {
            get => "PedidoPersonalizadoSelect";
        }

        private string SelectAllStatement
        {
            get => "PedidoPersonalizadoSelectAll";
        }

        private string SelectByIdClienteStatement
        {
            get => "PedidoPersonalizadoSelectByIdCliente";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo pedido personalizado.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos del nuevo pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(PedidoPersonalizado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", obj.IdPedidoPersonalizado);
                parametros[1] = new SqlParameter("@IdCliente", obj.Cliente.IdCliente);
                parametros[2] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[3] = new SqlParameter("@Estado", obj.Estado.ToString());

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un pedido personalizado existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="PedidoPersonalizado"/>> cargado con los nuevos datos del pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(PedidoPersonalizado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", obj.IdPedidoPersonalizado);
                parametros[1] = new SqlParameter("@IdCliente", obj.Cliente.IdCliente);
                parametros[2] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[3] = new SqlParameter("@Estado", obj.Estado.ToString());

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un pedido personalizado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los pedidos personalizados habilitados asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdCliente(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(DisableByIdClienteStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un pedido personalizado deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los pedidos personalizados deshabilitados asociados a un cliente.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdCliente(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(EnableByIdClienteStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los pedidos personalizados habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas. Si no existen pedidos personalizados habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PedidoPersonalizado> GetAll()
        {
            try
            {
                List<PedidoPersonalizado> pedidospersonalizados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidospersonalizados.Add(PedidoPersonalizadoAdapter.Current.Adapt(campos));
                    }

                }

                return pedidospersonalizados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un pedido personalizado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="PedidoPersonalizado"/>> cargado con sus respectivos datos. Si no existe el pedido personalizado habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public PedidoPersonalizado GetById(Guid id)
        {
            try
            {
                PedidoPersonalizado pedidopersonalizado = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPedidoPersonalizado", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidopersonalizado = PedidoPersonalizadoAdapter.Current.Adapt(campos);
                    }

                }

                return pedidopersonalizado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los pedidos personalizados habilitados asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas. Si no existen pedidos personalizados habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PedidoPersonalizado> GetListByIdCliente(Guid id)
        {
            try
            {
                List<PedidoPersonalizado> pedidospersonalizados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdClienteStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdCliente", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidospersonalizados.Add(PedidoPersonalizadoAdapter.Current.Adapt(campos));
                    }

                }

                return pedidospersonalizados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los pedidos personalizados, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas. Si no existen pedidos personalizados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PedidoPersonalizado> GetAllIncludingDisabled()
        {
            try
            {
                List<PedidoPersonalizado> pedidospersonalizados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidospersonalizados.Add(PedidoPersonalizadoAdapter.Current.Adapt(campos));
                    }

                }

                return pedidospersonalizados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un pedido personalizado, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del pedido personalizado.</param>
        /// <returns>Un objeto de tipo <see cref="PedidoPersonalizado"/>> cargado con sus respectivos datos. Si no existe el pedido personalizado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public PedidoPersonalizado GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                PedidoPersonalizado pedidopersonalizado = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidopersonalizado = PedidoPersonalizadoAdapter.Current.Adapt(campos);
                    }

                }

                return pedidopersonalizado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los pedidos personalizados, independientemente de su estado de habilitación, asociados a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PedidoPersonalizado"/>> cargado con los datos de los pedidos personalizados encontradas. Si no existen pedidos personalizados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PedidoPersonalizado> GetListByIdClienteIncludingDisabled(Guid id)
        {
            try
            {
                List<PedidoPersonalizado> pedidospersonalizados = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizado", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdClienteStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto PedidoPersonalizado
                        pedidospersonalizados.Add(PedidoPersonalizadoAdapter.Current.Adapt(campos));
                    }

                }

                return pedidospersonalizados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }
    }
}
