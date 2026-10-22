using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using DAL.Interfaces;
using System.Data.SqlClient;
using DAL.Tools;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las mercaderías de los proveedores en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class ProveedorMercaderiaSqlServerRepository : IProveedorMercaderiaRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="ProveedorMercaderiaSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static ProveedorMercaderiaSqlServerRepository _instance = new ProveedorMercaderiaSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las mercaderías de los proveedores.
        /// </summary>
        public static ProveedorMercaderiaSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private ProveedorMercaderiaSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "ProveedorMercaderiaInsert";
        }

        private string AsignarProveedorStatement
        {
            get => "ProveedorMercaderiaAsignarProveedor";
        }

        private string UpdateStatement
        {
            get => "ProveedorMercaderiaUpdate";
        }

        private string DisableStatement
        {
            get => "ProveedorMercaderiaDisable";
        }

        private string DisableByIdProveedorStatement
        {
            get => "ProveedorMercaderiaDisableByIdProveedor";
        }

        private string EnableStatement
        {
            get => "ProveedorMercaderiaEnable";
        }

        private string EnableByIdProveedorStatement
        {
            get => "ProveedorMercaderiaEnableByIdProveedor";
        }

        private string SelectOneStatement
        {
            get => "ProveedorMercaderiaSelect";
        }

        private string SelectAllStatement
        {
            get => "ProveedorMercaderiaSelectAll";
        }

        private string SelectByIdProveedorStatement
        {
            get => "ProveedorMercaderiaSelectByIdProveedor";
        }

        private string SelectByIdMateriaPrimaTipoStatement
        {
            get => "ProveedorMercaderiaSelectByIdMateriaPrimaTipo";
        }

        private string SelectByIdMateriaPrimaSubtipoStatement
        {
            get => "ProveedorMercaderiaSelectByIdMateriaPrimaSubtipo";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva mercadería de un proveedor.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de la nueva mercadería del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(ProveedorMercaderia obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[7];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", obj.IdProveedorMercaderia);
                parametros[1] = new SqlParameter("@IdProveedor", obj.IdProveedorAsignado);
                parametros[2] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[3] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.Subtipo.IdMateriaPrimaSubtipo);
                parametros[4] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[5] = new SqlParameter("@UnidadMedida", obj.UnidadMedida.ToString());
                parametros[6] = new SqlParameter("@FechaLista", obj.FechaLista);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna la mercadería a un proveedor existente.
        ///// </summary>
        ///// <param name="idproveedormercaderia">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la mercaderia.</param>
        ///// <param name="idproveedor">Objeto de tipo <see cref="Guid"/>> cargado con el ID del proveedor.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarProveedor(Guid idproveedormercaderia, Guid idproveedor)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdProveedorMercaderia", idproveedormercaderia);
        //        parametros[1] = new SqlParameter("@IdProveedor", idproveedor);

        //        SqlHelper.ExecuteNonQuery(AsignarProveedorStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de una mercadería de un proveedor existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="ProveedorMercaderia"/>> cargado con los nuevos datos de la mercadería del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(ProveedorMercaderia obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[7];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", obj.IdProveedorMercaderia);
                parametros[1] = new SqlParameter("@IdProveedor", obj.IdProveedorAsignado);
                parametros[2] = new SqlParameter("@Nombre", obj.Nombre);
                parametros[3] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.Subtipo.IdMateriaPrimaSubtipo);
                parametros[4] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[5] = new SqlParameter("@UnidadMedida", obj.UnidadMedida.ToString());
                parametros[6] = new SqlParameter("@FechaLista", obj.FechaLista);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una mercadería habilitada de un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todas las mercaderías habilitadas asociadas a un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdProveedor(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedor", id);

                SqlHelper.ExecuteNonQuery(DisableByIdProveedorStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una mercadería deshabilitada de un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todas las mercaderías deshabilitadas asociadas a un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdProveedor(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdProveedor", id);

                SqlHelper.ExecuteNonQuery(EnableByIdProveedorStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas de proveedores.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de proveedores encontradas. Si no existen mercaderías habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetAll()
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una mercadería habilitada ofrecida por un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        /// <returns>Un objeto de tipo <see cref="ProveedorMercaderia"/>> cargado con sus respectivos datos. Si no existe la mercadería habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProveedorMercaderia GetById(Guid id)
        {
            try
            {
                ProveedorMercaderia proveedormercaderia = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedorMercaderia", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderia = ProveedorMercaderiaAdapter.Current.Adapt(campos);
                    }

                }

                return proveedormercaderia;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías del proveedor encontrado habilitadas. Si no existen mercaderías, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdProveedor(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedor", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas de proveedores asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados. Si no existen mercaderías habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías habilitadas de proveedores asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados. Si no existen mercaderías habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdMateriaPrimaSubtipo(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, de proveedores.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de proveedores encontradas. Si no existen mercaderías, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetAllIncludingDisabled()
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una mercadería, independientemente de su estado de habilitación, de un proveedor.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        /// <returns>Un objeto de tipo <see cref="ProveedorMercaderia"/>> cargado con sus respectivos datos. Si no existe la mercadería, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public ProveedorMercaderia GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                ProveedorMercaderia proveedormercaderia = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderia = ProveedorMercaderiaAdapter.Current.Adapt(campos);
                    }

                }

                return proveedormercaderia;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías del proveedor encontrado. Si no existen mercaderías, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdProveedorIncludingDisabled(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProveedor", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, de proveedores asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados. Si no existen mercaderías, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaTipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las mercaderías, independientemente de su estado de habilitación, de proveedores asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="ProveedorMercaderia"/>> cargado con los datos de las mercaderías de los proveedores encontrados. Si no existen mercaderías, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<ProveedorMercaderia> GetListByIdMateriaPrimaSubtipoIncludingDisabled(Guid id)
        {
            try
            {
                List<ProveedorMercaderia> proveedormercaderias = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto ProveedorMercaderia
                        proveedormercaderias.Add(ProveedorMercaderiaAdapter.Current.Adapt(campos));
                    }

                }

                return proveedormercaderias;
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