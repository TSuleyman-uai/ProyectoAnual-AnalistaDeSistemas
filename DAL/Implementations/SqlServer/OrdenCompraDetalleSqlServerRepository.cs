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
    /// Esta clase provee los métodos necesarios para gestionar la información de los detalles de órdenes de compra en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class OrdenCompraDetalleSqlServerRepository : IOrdenCompraDetalleRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="OrdenCompraDetalleSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static OrdenCompraDetalleSqlServerRepository _instance = new OrdenCompraDetalleSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los detalles de las órdenes de compra.
        /// </summary>
        public static OrdenCompraDetalleSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private OrdenCompraDetalleSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "OrdenCompraDetalleInsert";
        }

        private string AsignarOrdenCompraStatement
        {
            get => "OrdenCompraDetalleAsignarOrdenCompra";
        }

        private string UpdateStatement
        {
            get => "OrdenCompraDetalleUpdate";
        }

        private string DisableStatement
        {
            get => "OrdenCompraDetalleDisable";
        }

        private string DisableByIdOrdenCompraStatement
        {
            get => "OrdenCompraDetalleDisableByIdOrdenCompra";
        }

        private string DisableByIdProveedorMercaderiaStatement
        {
            get => "OrdenCompraDetalleDisableByIdProveedorMercaderia";
        }

        private string EnableStatement
        {
            get => "OrdenCompraDetalleEnable";
        }

        private string EnableByIdOrdenCompraStatement
        {
            get => "OrdenCompraDetalleEnableByIdOrdenCompra";
        }

        private string EnableByIdProveedorMercaderiaStatement
        {
            get => "OrdenCompraDetalleEnableByIdProveedorMercaderia";
        }

        private string SelectOneStatement
        {
            get => "OrdenCompraDetalleSelect";
        }

        private string SelectAllStatement
        {
            get => "OrdenCompraDetalleSelectAll";
        }

        private string SelectByIdOrdenCompraStatement
        {
            get => "OrdenCompraDetalleSelectByIdOrdenCompra";
        }

        private string SelectByIdProveedorMercaderiaStatement
        {
            get => "OrdenCompraDetalleSelectByIdProveedorMercaderia";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo detalle de orden de compra.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos del nuevo detalle de orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(OrdenCompraDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdOrdenCompra", obj.IdOrdenCompraAsignada);
                parametros[2] = new SqlParameter("@IdProveedorMercaderia", obj.Producto.IdProveedorMercaderia);
                parametros[3] = new SqlParameter("@Codigo", obj.Codigo);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[6] = new SqlParameter("@Subtotal", obj.SubtotalDetalle);
                parametros[7] = new SqlParameter("@FechaEntrega", obj.FechaEntrega);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el detalle de orden de compra a una orden de compra existente.
        ///// </summary>
        ///// <param name="idocdetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle de la orden de compra.</param>
        ///// <param name="idoc">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la orden de compra.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarOrdenCompra(Guid idocdetalle, Guid idoc)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", idocdetalle);
        //        parametros[1] = new SqlParameter("@IdOrdenCompra", idoc);

        //        SqlHelper.ExecuteNonQuery(AsignarOrdenCompraStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un detalle de orden de compra existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="OrdenCompraDetalle"/>> cargado con los nuevos datos del detalle de la orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(OrdenCompraDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdOrdenCompra", obj.IdOrdenCompraAsignada);
                parametros[2] = new SqlParameter("@IdProveedorMercaderia", obj.Producto.IdProveedorMercaderia);
                parametros[3] = new SqlParameter("@Codigo", obj.Codigo);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[6] = new SqlParameter("@Subtotal", obj.SubtotalDetalle);
                parametros[7] = new SqlParameter("@FechaEntrega", obj.FechaEntrega);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un detalle de una orden de compra habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de orden de compra habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles habilitados asociadas a una orden de compra.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdOrdenCompra(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);

                SqlHelper.ExecuteNonQuery(DisableByIdOrdenCompraStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un detalle de una orden de compra deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de orden de compra deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los detalles deshabilitados asociadas a una orden de compra.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdOrdenCompra(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);

                SqlHelper.ExecuteNonQuery(EnableByIdOrdenCompraStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de órdenes de compra habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de orden de compra encontrados. Si no existen detalles de orden de compra habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetAll()
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un detalle de orden de compra habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de orden de compra.</param>
        /// <returns>Un objeto de tipo <see cref="OrdenCompraDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de orden de compra habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public OrdenCompraDetalle GetById(Guid id)
        {
            try
            {
                OrdenCompraDetalle ordencompradetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdOrdenCompraDetalle", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordencompradetalle = OrdenCompraDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return ordencompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles habilitados asociadas a una orden de compra.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de la orden de compra encontrados. Si no existen detalles habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetListByIdOrdenCompra(Guid id)
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdOrdenCompraStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdOrdenCompra", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles habilitados de órdenes de compra asociadas a una mercadería de un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de las órdenes de compra encontradas. Si no existen detalles habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetListByIdProveedorMercaderia(Guid id)
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorMercaderiaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedorMercaderia", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de órdenes de compra, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de orden de compra encontrados. Si no existen detalles de orden de compra, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetAllIncludingDisabled()
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un detalle de orden de compra, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de orden de compra habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="OrdenCompraDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de orden de compra, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public OrdenCompraDetalle GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                OrdenCompraDetalle ordencompradetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdOrdenCompraDetalle", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordencompradetalle = OrdenCompraDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return ordencompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, asociadas a una orden de compra.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de la orden de compra encontrados. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetListByIdOrdenCompraIncludingDisabled(Guid id)
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdOrdenCompraStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de órdenes de compra, independientemente de su estado de habilitación, asociadas a una mercadería de un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompraDetalle"/>> cargado con los datos de los detalles de las órdenes de compra encontradas. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompraDetalle> GetListByIdProveedorMercaderiaIncludingDisabled(Guid id)
        {
            try
            {
                List<OrdenCompraDetalle> ordenescompradetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMedida", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorMercaderiaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompraDetalle
                        ordenescompradetalle.Add(OrdenCompraDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompradetalle;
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
