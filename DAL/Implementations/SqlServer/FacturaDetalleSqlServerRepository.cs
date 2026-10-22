using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Interfaces.RepositoryInterfaces;
using DAL.Tools;
using Domain;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de los detalles de facturas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class FacturaDetalleSqlServerRepository : IFacturaDetalleRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="FacturaDetalleSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static FacturaDetalleSqlServerRepository _instance = new FacturaDetalleSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de los detalles de las facturas.
        /// </summary>
        public static FacturaDetalleSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private FacturaDetalleSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "FacturaDetalleInsert";
        }

        private string AsignarFacturaStatement
        {
            get => "FacturaDetalleAsignarFactura";
        }

        private string UpdateStatement
        {
            get => "FacturaDetalleUpdate";
        }

        private string DisableStatement
        {
            get => "FacturaDetalleDisable";
        }

        private string DisableByIdFacturaStatement
        {
            get => "FacturaDetalleDisableByIdFactura";
        }

        private string EnableStatement
        {
            get => "FacturaDetalleEnable";
        }

        private string EnableByIdFacturaStatement
        {
            get => "FacturaDetalleEnableByIdFactura";
        }

        private string DisableByIdProductoFinalStatement
        {
            get => "FacturaDetalleDisableByIdProductoFinal";
        }

        private string SelectOneStatement
        {
            get => "FacturaDetalleSelect";
        }

        private string SelectAllStatement
        {
            get => "FacturaDetalleSelectAll";
        }

        private string SelectByIdFacturaStatement
        {
            get => "FacturaDetalleSelectByIdFactura";
        }

        private string SelectByIdProductoFinalStatement
        {
            get => "FacturaDetalleSelectByIdProductoFinal";
        }
        #endregion

        /// <summary>
        /// Inserta un nuevo detalle de factura.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="FacturaDetalle"/>> cargado con los datos del nuevo detalle de factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(FacturaDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdFacturaDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdFactura", obj.IdFacturaAsignado);
                parametros[2] = new SqlParameter("@IdProductoFinal", obj.ProductoVendido.IdProductoFinal);
                parametros[3] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@PorcentajeBonif", obj.PorcenBonifProd);
                parametros[6] = new SqlParameter("@Bonificacion", obj.BonifProd);
                parametros[7] = new SqlParameter("@SubtotalDetalle", obj.SubtotalDetalle);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        ///// <summary>
        ///// Asigna el detalle de factura a una factura existente.
        ///// </summary>
        ///// <param name="idfacturadetalle">Objeto de tipo <see cref="Guid"/>> cargado con el ID del detalle de la factura.</param>
        ///// <param name="idfactura">Objeto de tipo <see cref="Guid"/>> cargado con el ID de la factura.</param>
        ///// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        ///// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        //public void AsignarFactura(Guid idfacturadetalle, Guid idfactura)
        //{
        //    try
        //    {
        //        SqlParameter[] parametros = new SqlParameter[2];
        //        parametros[0] = new SqlParameter("@IdFacturaDetalle", idfacturadetalle);
        //        parametros[1] = new SqlParameter("@IdFactura", idfactura);

        //        SqlHelper.ExecuteNonQuery(AsignarFacturaStatement, System.Data.CommandType.StoredProcedure, parametros);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        /// <summary>
        /// Actualiza los datos de un detalle de factura existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="FacturaDetalle"/>> cargado con los nuevos datos del detalle de la factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(FacturaDetalle obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdFacturaDetalle", obj.IdDetalleComp);
                parametros[1] = new SqlParameter("@IdFactura", obj.IdFacturaAsignado);
                parametros[2] = new SqlParameter("@IdProductoFinal", obj.ProductoVendido.IdProductoFinal);
                parametros[3] = new SqlParameter("@PrecioUnitario", obj.PrecioUnitario);
                parametros[4] = new SqlParameter("@Cantidad", obj.Cantidad);
                parametros[5] = new SqlParameter("@PorcentajeBonif", obj.PorcenBonifProd);
                parametros[6] = new SqlParameter("@Bonificacion", obj.BonifProd);
                parametros[7] = new SqlParameter("@SubtotalDetalle", obj.SubtotalDetalle);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita un detalle de una factura habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de factura habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFacturaDetalle", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todos los detalles habilitados asociados a una factura.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdFactura(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFactura", id);

                SqlHelper.ExecuteNonQuery(DisableByIdFacturaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita un detalle de una factura deshabilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de factura deshabilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFacturaDetalle", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todos los detalles deshabilitados asociados a una factura.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdFactura(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdFactura", id);

                SqlHelper.ExecuteNonQuery(EnableByIdFacturaStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de facturas habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles de facturas habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetAll()
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando. 
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un detalle de factura habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de factura habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="FacturaDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de factura habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public FacturaDetalle GetById(Guid id)
        {
            try
            {
                FacturaDetalle facturadetalle = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdFacturaDetalle", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalle = FacturaDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return facturadetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles habilitados asociados a una factura.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetListByIdFactura(Guid id)
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdFacturaStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdFactura", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de facturas habilitados asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetListByIdProductoFinal(Guid id)
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProductoFinalStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProductoFinal", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de facturas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles de facturas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetAllIncludingDisabled()
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    // Siempre y cuando encuentre clientes, el while seguira iterando. 
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de un detalle de factura, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del detalle de factura.</param>
        /// <returns>Un objeto de tipo <see cref="FacturaDetalle"/>> cargado con sus respectivos datos. Si no existe el detalle de factura, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public FacturaDetalle GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                FacturaDetalle facturadetalle = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdFacturaDetalle", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalle = FacturaDetalleAdapter.Current.Adapt(campos);
                    }

                }

                return facturadetalle;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles, independientemente de su estado de habilitación, asociados a una factura.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la factura habilitado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetListByIdFacturaIncludingDisabled(Guid id)
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdFactura", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdFacturaStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todos los detalles de facturas, independientemente de su estado de habilitación, asociados a un producto final.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="FacturaDetalle"/>> cargado con los datos de los detalles de factura encontrados. Si no existen detalles, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del producto final.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<FacturaDetalle> GetListByIdProductoFinalIncludingDisabled(Guid id)
        {
            try
            {
                List<FacturaDetalle> facturadetalles = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto FacturaDetalle
                        facturadetalles.Add(FacturaDetalleAdapter.Current.Adapt(campos));
                    }

                }

                return facturadetalles;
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
