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
    /// Esta clase provee los métodos necesarios para gestionar la información de los empleados en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class EmpleadoSqlServerRepository : IEmpleadoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="EmpleadoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static EmpleadoSqlServerRepository _instance = new EmpleadoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de empleados.
        /// </summary>
        public static EmpleadoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private EmpleadoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "EmpleadoInsert";
        }

        private string AsignarSucursalStatement
        {
            get => "EmpleadoAsignarSucursal";
        }

        private string UpdateStatement
        {
            get => "EmpleadoUpdate";
        }

        private string DisableStatement
        {
            get => "EmpleadoDisable";
        }

        private string EnableStatement
        {
            get => "EmpleadoDisable";
        }

        private string DisableByIdSucursalStatement
        {
            get => "EmpleadoDisableByIdSucursal";
        }

        private string DisableByIdPersonaStatement
        {
            get => "EmpleadoDisableByIdPersona";
        }

        private string SelectOneStatement
        {
            get => "EmpleadoSelect";
        }

        private string SelectAllStatement
        {
            get => "EmpleadoSelectAll";
        }

        private string SelectByIdSucursalStatement
        {
            get => "EmpleadoSelectByIdSucursal";
        }
        
        private string SelectByIdPersonaStatement
        {
            get => "EmpleadoSelectByIdPersona";
        }

        private string SelectByIdLocalidadStatement
        {
            get => "EmpleadoSelectByIdLocalidad";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo empleado.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Empleado"/>> cargado con los datos del nuevo empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Empleado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                // Es importante que los SqlParameter tengan los mismos nombres que los parámetros del StoredProcedure.
                parametros[0] = new SqlParameter("@IdEmpleado", obj.IdEmpleado);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@Puesto", obj.Puesto);
                parametros[3] = new SqlParameter("@FechaIngreso", obj.FechaIngreso);
                parametros[4] = new SqlParameter("@FechaNac", obj.FechaNac);
                parametros[5] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);


                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna un empleado a una sucursal en la base de datos.
        ///// </summary>
        ///// <param name="idempleado">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        ///// <param name="idsucursal">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la sucursal.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarSucursal(Guid idempleado, Guid idsucursal)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];

        //        // Es importante que los SqlParameter tengan los mismos nombres que los parámetros del StoredProcedure.
        //        parametros[0] = new SqlParameter("@IdEmpleado", idempleado);
        //        parametros[1] = new SqlParameter("@IdSucursal", idsucursal);

        //        SqlHelper.ExecuteNonQuery(AsignarSucursalStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un empleado existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Empleado"/>> cargado con los nuevos datos del empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Empleado obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                // Es importante que los SqlParameter tengan los mismos nombres que los parámetros del StoredProcedure.
                parametros[0] = new SqlParameter("@IdEmpleado", obj.IdEmpleado);
                parametros[1] = new SqlParameter("@IdPersona", obj.IdPersona);
                parametros[2] = new SqlParameter("@Puesto", obj.Puesto);
                parametros[3] = new SqlParameter("@FechaIngreso", obj.FechaIngreso);
                parametros[4] = new SqlParameter("@FechaNac", obj.FechaNac);
                parametros[5] = new SqlParameter("@IdSucursal", obj.IdSucursalAsignada);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un empleado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpleado", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un empleado deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del stock del empleado deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpleado", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los empleados habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetAll()
        {
            try
            {
                List<Empleado> empleados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del empleado habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos. Si no existen empleado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Empleado GetById(Guid id)
        {
            try
            {
                Empleado empleado = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdEmpleado", id)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleado = EmpleadoAdapter.Current.Adapt(campos);
                    }

                }

                return empleado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae todos los empleados habilitados asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Sucursal"/> habilitado.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados habilitados, retorna null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetListByIdSucursal(Guid id)
        {
            try
            {
                List<Empleado> empleados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdSucursalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdSucursal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae todos los empleados habilitados asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados habilitados, retorna null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetListByIdLocalidad(Guid id)
        {
            try
            {
                List<Empleado> empleados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del empleado habilitado asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos. Si no existe el empleado habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Empleado GetByIdPersona(Guid id)
        {
            try
            {
                Empleado empleado = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPersonaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPersona", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleado = EmpleadoAdapter.Current.Adapt(campos);
                    }

                }

                return empleado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los empleados, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetAllIncludingDisabled()
        {
            try
            {
                List<Empleado> empleados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del empleado, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos. Si no existe el empleado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Empleado GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Empleado empleado = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdEmpleado", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando.
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleado = EmpleadoAdapter.Current.Adapt(campos);
                    }

                }

                return empleado;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae todos los empleados, independientemente de su estado de habilitación, asociados a una sucursal.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Sucursal"/>.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados, retorna null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetListByIdSucursalIncludingDisabled(Guid id)
        {
            try
            {
                List<Empleado> empleados = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdSucursal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdSucursalStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae todos los empleados, independientemente de su estado de habilitación, asociados a una localidad.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la localidad.</param>
        /// <returns>Una lista de objetos de tipo <see cref="Empleado"/>> cargado con los datos de los empleados encontrados. Si no existen empleados, retorna null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Empleado> GetListByIdLocalidadIncludingDisabled(Guid id)
        {
            try
            {
                List<Empleado> empleados = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdLocalidadStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdLocalidad", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleados.Add(EmpleadoAdapter.Current.Adapt(campos));
                    }

                }

                return empleados;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa del empleado, independientemente de su estado de habilitación, asociado al ID de una persona.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de <see cref="Persona"/>.</param>
        /// <returns>Un objeto de tipo <see cref="Empleado"/>> cargado con sus respectivos datos. Si no existe el empleado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Empleado GetByIdPersonaIncludingDisabled(Guid id)
        {
            try
            {
                Empleado empleado = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto Empleado
                        empleado = EmpleadoAdapter.Current.Adapt(campos);
                    }

                }

                return empleado;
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
