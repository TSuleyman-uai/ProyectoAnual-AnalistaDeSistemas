using DAL.Implementations.SqlServer.Adapters.EnumAdapters;
using DAL.Interfaces.RepositoryInterfaces.Enums;
using DAL.Tools;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations.SqlServer.Enums
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los subtipos de medida en SQL Server mediante stored procedures.
    /// </summary>
    public sealed class MedidaSubtipoSqlServerRepository : IMedidaSubtipoRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MedidaSubtipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MedidaSubtipoSqlServerRepository _instance = new MedidaSubtipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los subtipos de medida.
        /// </summary>
        public static MedidaSubtipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MedidaSubtipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MedidaSubtipoInsert";
        }

        private string UpdateStatement
        {
            get => "MedidaSubtipoUpdate";
        }

        private string DisableStatement
        {
            get => "MedidaSubtipoDisable";
        }

        private string DisableByIdMedidaTipoStatement
        {
            get => "MedidaSubtipoDisableByIdMedidaTipo";
        }

        private string EnableStatement
        {
            get => "MedidaSubtipoEnable";
        }

        private string EnableByIdMedidaTipoStatement
        {
            get => "MedidaSubtipoEnableByIdMedidaTipo";
        }

        private string SelectOneStatement
        {
            get => "MedidaSubtipoSelect";
        }

        private string SelectAllStatement
        {
            get => "MedidaSubtipoSelectAll";
        }

        private string SelectByIdMedidaTipoStatement
        {
            get => "MedidaSubtipoSelectByIdMedidaTipo";
        }

        private string SelectByIdProductoFinalSubtipoStatement
        {
            get => "MedidaSubtipoSelectByIdProductoFinalSubtipo";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo subtipo de medida.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MedidaSubtipo"/>> cargado con los datos del nuevo subtipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MedidaSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[4];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", obj.IdMedidaSubtipo);
                parametros[1] = new SqlParameter("@IdMedidaTipo", obj.MedidaTipo.IdMedidaTipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[3] = new SqlParameter("@Habilitado", 1);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un subtipo de medida existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MedidaSubtipo"/>> cargado con los nuevos datos del subtipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MedidaSubtipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", obj.IdMedidaSubtipo);
                parametros[1] = new SqlParameter("@IdMedidaTipo", obj.MedidaTipo.IdMedidaTipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un subtipo de medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los subtipos habilitados asociados a un tipo de medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMedidaTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);

                SqlHelper.ExecuteNonQuery(DisableByIdMedidaTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un subtipo de medida deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los subtipos deshabilitados asociados a un tipo de medida.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMedidaTipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);

                SqlHelper.ExecuteNonQuery(EnableByIdMedidaTipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos de medida habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetAll()
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaSubtipo
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un subtipo de medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MedidaSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de medida habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MedidaSubtipo GetById(Guid id)
        {
            try
            {
                MedidaSubtipo medidast = new MedidaSubtipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedidaSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaSubtipo
                        medidast = MedidaSubtipoAdapter.Current.Adapt(campos);
                    }

                }

                return medidast;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetListByIdMedidaTipo(Guid id)
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedidaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos habilitados asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <remarks>
        /// <para>Este método consultará la tabla MedidaPredeterminada para obtener esta información.</para>
        /// <para>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</para>  ?????????????????????????????????????????????
        /// </remarks>  
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetListByIdProductoFinalSubtipo(Guid id)
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinalSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos de medida, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos de medida, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetAllIncludingDisabled()
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaSubtipo
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un subtipo de medida, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida.</param>
        /// <returns>Un objeto de tipo <see cref="MedidaSubtipo"/>> cargado con sus respectivos datos. Si no existe el subtipo de medida, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MedidaSubtipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MedidaSubtipo medidast = new MedidaSubtipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaSubtipo
                        medidast = MedidaSubtipoAdapter.Current.Adapt(campos);
                    }

                }

                return medidast;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetListByIdMedidaTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaTipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los subtipos, independientemente de su estado de habilitación, asociados a un subtipo de producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaSubtipo"/>> cargado con los datos de los subtipos de medida encontrados. Si no existen subtipos, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de producto final.</param>
        /// <remarks>
        /// <para>Este método consultará la tabla MedidaPredeterminada para obtener esta información.</para>
        /// <para>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</para>  ?????????????????????????????????????????????
        /// </remarks>  
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaSubtipo> GetListByIdProductoFinalSubtipoIncludingDisabled(Guid id)
        {
            try
            {
                List<MedidaSubtipo> medidasst = new List<MedidaSubtipo>();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinalSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Sucursal
                        medidasst.Add(MedidaSubtipoAdapter.Current.Adapt(campos));
                    }

                }

                return medidasst;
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
