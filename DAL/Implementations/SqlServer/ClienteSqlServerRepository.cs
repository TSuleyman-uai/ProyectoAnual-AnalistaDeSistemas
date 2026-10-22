using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Tools;
using Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los clientes en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ClienteSqlServerRepository : IClienteRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ClienteSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ClienteSqlServerRepository _instance = new ClienteSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de clientes.
        /// </summary>
        public static ClienteSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ClienteSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ClienteInsert";
        }

        private string UpdateStatement
        {
            get => "ClienteUpdate";
        }

        private string DisableStatement
        {
            get => "ClienteDisable";
        }

        private string EnableStatement
        {
            get => "ClienteEnable";
        }

        // No hay ningún método que implemente este Statement ya que nuestro negocio aún no lo necesita.
        private string DisableByIdPersonaStatement
        {
            get => "ClienteDisableByIdPersona";
        }

        private string SelectOneStatement
        {
            get => "ClienteSelect";
        }

        private string SelectAllStatement
        {
            get => "ClienteSelectAll";
        }

        private string SelectByIdPersonaStatement
        {
            get => "ClienteSelectByIdPersona";
        }

        private string SelectByIdCondicionFiscalStatement
        {
            get => "ClienteSelectByIdCondicionFiscal";
        }

        private string SelectByIdLocalidadStatement
        {
            get => "ClienteSelectByIdLocalidad";
        }

        #endregion

        /// <summary>
        /// Inserta un nuevo cliente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Cliente"/>> cargado con los datos del nuevo cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Cliente obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];

                // Es importante que los SqlParameter tengan los mismos nombres que los parámetros del StoredProcedure.
                parametros[0] = new SqlParameter("@IdCliente", obj.IdCliente);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@IdCondicionFiscal", obj.CondicionFiscal.IdCondicionFiscal);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Cliente"/>> cargado con los nuevos datos del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Cliente obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];

                // Es importante que los SqlParameter tengan los mismos nombres que los parámetros del StoredProcedure.
                parametros[0] = new SqlParameter("@IdCliente", obj.IdCliente);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@IdCondicionFiscal", obj.CondicionFiscal.IdCondicionFiscal);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Deshabilita un cliente habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un cliente deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock del cliente deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdCliente", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        /// <summary>
        /// Trae la información de todos los clientes habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetAll()
        {
            try
            {
                List<Cliente> clientes = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando. 
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }

                }

                return clientes;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del cliente habilitados.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <returns>Un objeto de tipo <see cref="Cliente"/>> cargado con sus respectivos datos. Si no existe cliente habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Cliente GetById(Guid id)
        {
            try
            {
                Cliente cliente = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure, 
                    new SqlParameter("@IdCliente", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        cliente = ClienteAdapter.Current.Adapt(campos);
                    }
                }
                return cliente;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }


        /// <summary>
        /// Trae la información completa del cliente habilitados asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Cliente"/>> cargado con sus respectivos datos. Si no existen cliente habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Cliente GetByIdPersona(Guid id)
        {
            try
            {
                Cliente cliente = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPersona", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        cliente = ClienteAdapter.Current.Adapt(campos);
                    }
                }
                return cliente;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los clientes habilitados asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condicion fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetListByIdCondicionFiscal(Guid id)
        {
            try
            {
                List<Cliente> clientes = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdCondicionFiscalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdCondicionFiscal", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }
                }
                return clientes;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los clientes habilitados asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Cliente> clientes = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }
                }
                return clientes;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los clientes, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetAllIncludingDisabled()
        {
            try
            {
                List<Cliente> clientes = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando. 
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }

                }

                return clientes;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del cliente, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <returns>Un objeto de tipo <see cref="Cliente"/>> cargado con sus respectivos datos. Si no existen cliente, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception> ?????????????????????????
        public Cliente GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Cliente cliente = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdCliente", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        cliente = ClienteAdapter.Current.Adapt(campos);
                    }
                }
                return cliente;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del cliente, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Cliente"/>> cargado con sus respectivos datos. Si no existe el cliente, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Cliente GetByIdPersonaIncludingDisabled(Guid id)
        {
            try
            {
                Cliente cliente = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPersona", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        cliente = ClienteAdapter.Current.Adapt(campos);
                    }
                }
                return cliente;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los clientes, independientemente de su estado de habilitación, asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetListByIdCondicionFiscalIncludingDisabled(Guid id)
        {
            try
            {
                List<Cliente> clientes = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdCondicionFiscal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdCondicionFiscal", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }
                }
                return clientes;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los clientes, independientemente de su estado de habilitación, asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Cliente"/>> cargado con los datos de los clientes encontrados. Si no existen clientes, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Cliente> GetListByIdLocalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<Cliente> clientes = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Cliente.
                        clientes.Add(ClienteAdapter.Current.Adapt(campos));
                    }
                }
                return clientes;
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
