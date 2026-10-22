using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using System.Data.SqlClient;
using DAL.Tools;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los presupuestos en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class PresupuestoSqlServerRepository : IPresupuestoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PresupuestoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PresupuestoSqlServerRepository _instance = new PresupuestoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los presupuestos.
        /// </summary>
        public static PresupuestoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PresupuestoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "PresupuestoInsert";
        }

        private string UpdateStatement
        {
            get => "PresupuestoUpdate";
        }

        private string DisableStatement
        {
            get => "PresupuestoDisable";
        }

        private string DisableByIdEmpleadoStatement
        {
            get => "PresupuestoDisableByIdEmpleado";
        }

        private string EnableStatement
        {
            get => "PresupuestoEnable";
        }

        private string EnableByIdEmpleadoStatement
        {
            get => "PresupuestoEnableByIdEmpleado";
        }

        private string SelectOneStatement
        {
            get => "PresupuestoSelect";
        }

        private string SelectAllStatement
        {
            get => "PresupuestoSelectAll";
        }

        private string SelectByIdEmpleadoStatement
        {
            get => "PresupuestoSelectByIdEmpleado";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo presupuesto.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Presupuesto"/>> cargado con los datos del nuevo presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Presupuesto obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdPresupuesto", obj.IdPresupuesto);
                parametros[1] = new SqlParameter("@IdEmpleado", obj.EmpleadoSolicitante.IdEmpleado);
                parametros[2] = new SqlParameter("@FechaSolicitacion", obj.FechaSolicitacion);
                parametros[3] = new SqlParameter("@Asunto", obj.Asunto);
                parametros[4] = new SqlParameter("@TotalAproximado", obj.TotalAproximado);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un presupuesto existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Presupuesto"/>> cargado con los nuevos datos del presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Presupuesto obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdPresupuesto", obj.IdPresupuesto);
                parametros[1] = new SqlParameter("@IdEmpleado", obj.EmpleadoSolicitante.IdEmpleado);
                parametros[2] = new SqlParameter("@FechaSolicitacion", obj.FechaSolicitacion);
                parametros[3] = new SqlParameter("@Asunto", obj.Asunto);
                parametros[4] = new SqlParameter("@TotalAproximado", obj.TotalAproximado);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un presupuesto habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        /// <summary>
        /// Deshabilita todos los presupuestos habilitados asociados a un empleado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdEmpleado(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpleado", id);

                SqlHelper.ExecuteNonQuery(DisableByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un presupuesto habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        /// <summary>
        /// Habilita todos los presupuestos deshabilitados asociados a un empleado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdEmpleado(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdEmpleado", id);

                SqlHelper.ExecuteNonQuery(EnableByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los presupuestos habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de las presupuestos encontradas. Si no existen presupuestos habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Presupuesto> GetAll()
        {
            try
            {
                List<Presupuesto> presupuestos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestos.Add(PresupuestoAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un presupuesto habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        /// <returns>Un objeto de tipo <see cref="Presupuesto"/>> cargado con sus respectivos datos. Si no existe el presupuesto habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Presupuesto GetById(Guid id)
        {
            try
            {
                Presupuesto presupuesto = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPresupuesto", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuesto = PresupuestoAdapter.Current.Adapt(campos);
                    }

                }

                return presupuesto;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los presupuestos habilitados asociados a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de los presupuestos encontradas. Si no existen presupuestos habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Presupuesto> GetListByIdEmpleado(Guid id)
        {
            try
            {
                List<Presupuesto> presupuestos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdEmpleado", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestos.Add(PresupuestoAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los presupuestos, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de las presupuestos encontradas. Si no existen presupuestos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Presupuesto> GetAllIncludingDisabled()
        {
            try
            {
                List<Presupuesto> presupuestos = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestos.Add(PresupuestoAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestos;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un presupuesto, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        /// <returns>Un objeto de tipo <see cref="Presupuesto"/>> cargado con sus respectivos datos. Si no existe el presupuesto, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Presupuesto GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Presupuesto presupuesto = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuesto = PresupuestoAdapter.Current.Adapt(campos);
                    }

                }

                return presupuesto;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los presupuestos, independientemente de su estado de habilitación, asociados a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Presupuesto"/>> cargado con los datos de los presupuestos encontradas. Si no existen presupuestos, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Presupuesto> GetListByIdEmpleadoIncludingDisabled(Guid id)
        {
            try
            {
                List<Presupuesto> presupuestos = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdEmpleado", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestos.Add(PresupuestoAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestos;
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
