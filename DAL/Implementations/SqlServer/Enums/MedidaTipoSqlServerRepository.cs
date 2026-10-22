using DAL.Implementations.SqlServer.Adapters.EnumAdapters;
using DAL.Interfaces;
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
    /// Esta clase provee los métodos necesarios para gestionar la información de los tipos de medida en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class MedidaTipoSqlServerRepository : IGenericRepository<MedidaTipo>
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MedidaTipoSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MedidaTipoSqlServerRepository _instance = new MedidaTipoSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los tipos de medidas.
        /// </summary>
        public static MedidaTipoSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MedidaTipoSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MedidaTipoInsert";
        }

        private string UpdateStatement
        {
            get => "MedidaTipoUpdate";
        }

        private string DisableStatement
        {
            get => "MedidaTipoDisable";
        }

        private string EnableStatement
        {
            get => "MedidaTipoEnable";
        }

        private string SelectOneStatement
        {
            get => "MedidaTipoSelect";
        }

        private string SelectAllStatement
        {
            get => "MedidaTipoSelectAll";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo tipo de medida.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MedidaTipo"/>> cargado con los datos del nuevo tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MedidaTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaTipo", obj.IdMedidaTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de un tipo de medida existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MedidaTipo"/>> cargado con los nuevos datos del tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MedidaTipo obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaTipo", obj.IdMedidaTipo);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un tipo de medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un tipo de medida deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipos de medidas habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaTipo"/>> cargado con los datos de los tipos de medida encontrados. Si no existen tipos de medidas habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaTipo> GetAll()
        {
            try
            {
                List<MedidaTipo> medidast = new List<MedidaTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaTipo
                        medidast.Add(MedidaTipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un tipo de medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MedidaTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de medida habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MedidaTipo GetById(Guid id)
        {
            try
            {
                MedidaTipo medidat = new MedidaTipo();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedidaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaTipo
                        medidat = MedidaTipoAdapter.Current.Adapt(campos);
                    }

                }

                return medidat;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los tipos de medidas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MedidaTipo"/>> cargado con los datos de los tipos de medida encontrados. Si no existen tipos de medidas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MedidaTipo> GetAllIncludingDisabled()
        {
            try
            {
                List<MedidaTipo> medidast = new List<MedidaTipo>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaTipo
                        medidast.Add(MedidaTipoAdapter.Current.Adapt(campos));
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
        /// Trae la información completa de un tipo de medida, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        /// <returns>Un objeto de tipo <see cref="MedidaTipo"/>> cargado con sus respectivos datos. Si no existe el tipo de medida, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MedidaTipo GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MedidaTipo medidat = new MedidaTipo();

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MedidaTipo
                        medidat = MedidaTipoAdapter.Current.Adapt(campos);
                    }

                }

                return medidat;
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
