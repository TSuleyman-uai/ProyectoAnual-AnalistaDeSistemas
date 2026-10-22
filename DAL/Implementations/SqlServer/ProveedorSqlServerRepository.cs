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
    /// Esta clase provee los métodos necesarios para gestionar la información de los proveedores en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ProveedorSqlServerRepository : IProveedorRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProveedorSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProveedorSqlServerRepository _instance = new ProveedorSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de proveedores.
        /// </summary>
        public static ProveedorSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProveedorSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProveedorInsert";
        }

        private string UpdateStatement
        {
            get => "ProveedorUpdate";
        }

        private string DisableStatement
        {
            get => "ProveedorDisable";
        }

        private string EnableStatement
        {
            get => "ProveedorEnable";
        }

        private string SelectOneStatement
        {
            get => "ProveedorSelect";
        }

        private string SelectAllStatement
        {
            get => "ProveedorSelectAll";
        }

        private string SelectByIdPersonaStatement
        {
            get => "ProveedorSelectByIdPersona";
        }

        private string SelectByIdCondicionFiscalStatement
        {
            get => "ProveedorSelectByIdCondicionFiscal";
        }

        private string SelectByIdLocalidadStatement
        {
            get => "ProveedorSelectByIdLocalidad";
        }

        private string GetDescripcionStatement
        {
            get => "ProveedorDescripcion";
        }


        #endregion

        /// <summary>
        /// Inserta un nuevo proveedor.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Proveedor"/>> cargado con los datos del nuevo proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Proveedor obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdProveedor", obj.IdProveedor);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@IdCondicionFiscal", obj.CondicionFiscal.IdCondicionFiscal);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);
                parametros[4] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un proveedor existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Proveedor"/>> cargado con los nuevos datos del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Proveedor obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdProveedor", obj.IdProveedor);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@IdCondicionFiscal", obj.CondicionFiscal.IdCondicionFiscal);
                parametros[3] = new SqlParameter("@RazonSocial", obj.RazonSocial);
                parametros[4] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un proveedor habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedor", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un proveedor deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedor", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los proveedores habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetAll()
        {
            try
            {
                List<Proveedor> proveedores = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del proveedor habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos. Si no existe el proveedor habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Proveedor GetById(Guid id)
        {
            try
            {
                Proveedor proveedor = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedor", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedor = ProveedorAdapter.Current.Adapt(campos);
                    }

                }

                return proveedor;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del proveedor habilitado asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos. Si no existe el proveedor habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Proveedor GetByIdPersona(Guid id)
        {
            try
            {
                Proveedor proveedor = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPersona", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedor = ProveedorAdapter.Current.Adapt(campos);
                    }

                }

                return proveedor;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los proveedores habilitados asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetListByIdCondicionFiscal(Guid id)
        {
            try
            {
                List<Proveedor> proveedores = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdCondicionFiscalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdCondicionFiscal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los proveedores habilitados asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Proveedor> proveedores = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcion(Guid id)
        {
            try
            {
                string desc = "";

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   new SqlParameter("@IdProveedor", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        /// <summary>
        /// Trae la información de todos los proveedores, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetAllIncludingDisabled()
        {
            try
            {
                List<Proveedor> proveedores = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del proveedor, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos. Si no existen proveedor, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Proveedor GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Proveedor proveedor = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProveedor", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedor = ProveedorAdapter.Current.Adapt(campos);
                    }

                }

                return proveedor;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del proveedor, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Proveedor"/>> cargado con sus respectivos datos. Si no existe el proveedor, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Proveedor GetByIdPersonaIncludingDisabled(Guid id)
        {
            try
            {
                Proveedor proveedor = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPersona", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedor = ProveedorAdapter.Current.Adapt(campos);
                    }

                }

                return proveedor;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los proveedores, independientemente de su estado de habilitación, asociados a una condición fiscal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la condición fiscal.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetListByIdCondicionFiscalIncludingDisabled(Guid id)
        {
            try
            {
                List<Proveedor> proveedores = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdCondicionFiscal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdCondicionFiscalStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los proveedores, independientemente de su estado de habilitación, asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Proveedor"/>> cargado con los datos de los proveedores encontrados. Si no existen proveedores habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Proveedor> GetListByIdLocalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<Proveedor> proveedores = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Proveedor
                        proveedores.Add(ProveedorAdapter.Current.Adapt(campos));
                    }

                }

                return proveedores;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// ????
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDescripcionIncludingDisabled(Guid id)
        {
            try
            {
                string desc = "";

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProveedor", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(GetDescripcionStatement, System.Data.CommandType.StoredProcedure,
                   parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        desc = campos[0].ToString();
                    }

                }

                return desc;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
