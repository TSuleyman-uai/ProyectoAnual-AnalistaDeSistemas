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
    /// Esta clase provee los métodos necesarios para gestionar la información de los detalles de los presupuestos en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class PresupuestoDetalleSqlServerRepository : IPresupuestoDetalleRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="PresupuestoDetalleSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static PresupuestoDetalleSqlServerRepository _instance = new PresupuestoDetalleSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los detalles de los presupuestos.
        /// </summary>
        public static PresupuestoDetalleSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private PresupuestoDetalleSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "PresupuestoDetalleInsert";
        }

        private string AsignarPresupuestoStatement
        {
            get => "PresupuestoDetalleAsignarPresupuesto";
        }

        private string UpdateStatement
        {
            get => "PresupuestoDetalleUpdate";
        }

        private string DisableStatement
        {
            get => "PresupuestoDetalleDisable";
        }

        private string DisableByIdPresupuestoStatement
        {
            get => "PresupuestoDetalleDisableByIdPresupuesto";
        }
        private string DisableByIdProveedorMercaderiaStatement
        {
            get => "PresupuestoDetalleDisableByIdProveedorMercaderia";
        }

        private string EnableStatement
        {
            get => "PresupuestoDetalleEnable";
        }

        private string EnableByIdPresupuestoStatement
        {
            get => "PresupuestoDetalleEnableByIdPresupuesto";
        }
        private string EnableByIdProveedorMercaderiaStatement
        {
            get => "PresupuestoDetalleEnableByIdProveedorMercaderia";
        }

        private string SelectOneStatement
        {
            get => "PresupuestoDetalleSelect";
        }

        private string SelectAllStatement
        {
            get => "PresupuestoDetalleSelectAll";
        }

        private string SelectByIdPresupuestoStatement
        {
            get => "PresupuestoDetalleSelectByIdPresupuesto";
        }

        private string SelectByIdProveedorMercaderiaStatement
        {
            get => "PresupuestoDetalleSelectByIdProveedorMercaderia";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo detalle de presupuesto.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos del nuevo detalle de presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(PresupuestoDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                parametros[0] = new SqlParameter("@IdPresupuestoDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdPresupuesto", obj.IdPresupuestoAsignado);
                parametros[2] = new SqlParameter("@IdProveedorMercaderia", obj.Mercaderia.IdProveedorMercaderia);
                parametros[3] = new SqlParameter("@PrecioUnitarioAproximado", obj.PrecioUnitarioAproximado);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@SubtotalAproximado", obj.SubtotalDetalle);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el detalle de presupuesto a un presupuesto existente.
        ///// </summary>
        ///// <param name="idpresupuestodetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle del presupuesto.</param>
        ///// <param name="idpresupuesto">Objeto de tipo <see cref="Guid"/>> cargado con el ID del presupuesto.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarPresupuesto(Guid idpresupuestodetalle, Guid idpresupuesto)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdPresupuestoDetalle", idpresupuestodetalle);
        //        parametros[1] = new SqlParameter("@IdPresupuesto", idpresupuesto);

        //        SqlHelper.ExecuteNonQuery(AsignarPresupuestoStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un detalle de un presupuesto existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="PresupuestoDetalle"/>> cargado con los nuevos datos del detalle del presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(PresupuestoDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[6];
                parametros[0] = new SqlParameter("@IdPresupuestoDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdPresupuesto", obj.IdPresupuestoAsignado);
                parametros[2] = new SqlParameter("@IdProveedorMercaderia", obj.Mercaderia.IdProveedorMercaderia);
                parametros[3] = new SqlParameter("@PrecioUnitarioAproximado", obj.PrecioUnitarioAproximado);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@SubtotalAproximado", obj.SubtotalDetalle);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un detalle de presupuesto habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de presupuesto habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuestoDetalle", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles habilitados asociados a un presupuesto.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdPresupuesto(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);

                SqlHelper.ExecuteNonQuery(DisableByIdPresupuestoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un detalle deshabilitado de un presupuesto.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de presupuesto deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuestoDetalle", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los detalles deshabilitados asociados a un presupuesto.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdPresupuesto(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);

                SqlHelper.ExecuteNonQuery(EnableByIdPresupuestoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados. Si no existen detalles de presupuestos habilitados, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetAll()
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de un detalle de presupuesto habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de presupuesto.</param>
        /// <returns>Un objeto de tipo <see cref="PresupuestoDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de presupuesto habilitado, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public PresupuestoDetalle GetById(Guid id)
        {
            try
            {
                PresupuestoDetalle presupuestodetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPresupuestoDetalle", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestodetalle = PresupuestoDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return presupuestodetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles habilitados asociados a un presupuesto.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuesto encontrados. Si no existen detalles habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetListByIdPresupuesto(Guid id)
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPresupuestoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdPresupuesto", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos asociados a una mercadería de un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados. Si no existen detalles habilitados, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetListByIdProveedorMercaderia(Guid id)
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorMercaderiaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedorMercaderia", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados. Si no existen detalles de presupuestos, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetAllIncludingDisabled()
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un detalle de presupuesto, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de presupuesto.</param>
        /// <returns>Un objeto de tipo <see cref="PresupuestoDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de presupuesto, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public PresupuestoDetalle GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                PresupuestoDetalle presupuestodetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPresupuestoDetalle", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestodetalle = PresupuestoDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return presupuestodetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, asociados a un presupuesto.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuesto encontrados. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del presupuesto.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetListByIdPresupuestoIncludingDisabled(Guid id)
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdPresupuesto", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdPresupuestoStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de presupuestos, independientemente de su estado de habilitación, asociados a una mercadería de un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="PresupuestoDetalle"/>> cargado con los datos de los detalles de presupuestos encontrados. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la mercadería del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<PresupuestoDetalle> GetListByIdProveedorMercaderiaIncludingDisabled(Guid id)
        {
            try
            {
                List<PresupuestoDetalle> presupuestosdetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdProveedorMercaderia", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorMercaderiaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto Presupuesto
                        presupuestosdetalle.Add(PresupuestoDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return presupuestosdetalle;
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
