using DAL.Implementations.SqlServer.Adapters;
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
    /// Esta clase provee los métodos necesarios para gestionar la información de las medidas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class MedidaSqlServerRepository : IMedidaRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MedidaSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MedidaSqlServerRepository _instance = new MedidaSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de medidas.
        /// </summary>
        public static MedidaSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MedidaSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MedidaInsert";
        }

        private string UpdateStatement
        {
            get => "MedidaUpdate";
        }

        private string DisableStatement
        {
            get => "MedidaDisable";
        }

        private string EnableStatement
        {
            get => "MedidaEnable";
        }

        private string SelectOneStatement
        {
            get => "MedidaSelect";
        }

        private string SelectAllStatement
        {
            get => "MedidaSelectAll";
        }

        private string SelectByIdProductoFinalStatement
        {
            get => "MedidaSelectByIdProductoFinal";
        }

        private string SelectByIdPedidoPersonalizadoDetalleStatement
        {
            get => "MedidaSelectByIdPedidoPersonalizadoDetalle";
        }

        private string SelectByIdMedidaTipoStatement
        {
            get => "MedidaSelectByIdMedidaTipo";
        }

        private string SelectByIdMedidaSubtipoStatement
        {
            get => "MedidaSelectByIdMedidaSubtipo";
        }

        #endregion

        /// <summary>
        /// Inserta una nueva medida.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Medida"/>> cargado con los datos de la nueva medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(Medida obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdMedida", obj.IdMedida);
                parametros[1] = new SqlParameter("@IdMedidaSubtipo", obj.Subtipo.IdMedidaSubtipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[3] = new SqlParameter("@Unidad", obj.Unidad.ToString());
                parametros[4] = new SqlParameter("@Numero", obj.Numero.ToString());

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una medida existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="Medida"/>> cargado con los nuevos datos de la medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(Medida obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[5];
                parametros[0] = new SqlParameter("@IdMedida", obj.IdMedida);
                parametros[1] = new SqlParameter("@IdMedidaSubtipo", obj.Subtipo.IdMedidaSubtipo);
                parametros[2] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[3] = new SqlParameter("@Unidad", obj.Unidad.ToString());
                parametros[4] = new SqlParameter("@Numero", obj.Numero.ToString());

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedida", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una medida deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMedida", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontradas. Si no existen medidas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetAll()
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Medida
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una medida habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <returns>Un objeto de tipo <see cref="Medida"/>> cargado con sus respectivos datos. Si no existe la medida, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Medida GetById(Guid id)
        {
            try
            {
                Medida medida = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedida", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Medida
                        medida = MedidaAdapter.Current.Adapt(campos);
                    }

                }

                return medida;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas habilitados asociadas a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas habilitados asociadas a un detalle de pedido personalizado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de pedido personalizado habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdPedidoPersonalizadoDetalle(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPedidoPersonalizadoDetalleStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPedidoPersonalizadoDetalle", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas habilitados asociadas a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdMedidaTipo(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedidaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas habilitados asociadas a un subtipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdMedidaSubtipo(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMedidaSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }


        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontradas. Si no existen medidas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetAllIncludingDisabled()
        {
            try
            {
                List<Medida> medidas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Medida
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una medida, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la medida.</param>
        /// <returns>Un objeto de tipo <see cref="Medida"/>> cargado con sus respectivos datos. Si no existe la medida, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public Medida GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                Medida medida = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedida", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Medida
                        medida = MedidaAdapter.Current.Adapt(campos);
                    }

                }

                return medida;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, asociadas a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdProductoFinalIncludingDisabled(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProductoFinal", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, asociadas a un detalle de pedido personalizado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de pedido personalizado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdPedidoPersonalizadoDetalleIncludingDisabled(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPedidoPersonalizadoDetalle", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPedidoPersonalizadoDetalleStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, asociadas a un tipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de medida.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdMedidaTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las medidas, independientemente de su estado de habilitación, asociadas a un subtipo de medida.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="Medida"/>> cargado con los datos de las medidas encontrados. Si no existen medidas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de medida habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<Medida> GetListByIdMedidaSubtipoIncludingDisabled(Guid id)
        {
            try
            {
                List<Medida> medidas = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedidaSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMedidaSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProductoFinalMedidas
                        medidas.Add(MedidaAdapter.Current.Adapt(campos));
                    }

                }

                return medidas;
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
