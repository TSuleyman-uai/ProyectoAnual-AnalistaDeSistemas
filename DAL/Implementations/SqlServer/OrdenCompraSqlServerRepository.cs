using DAL.Implementations.SqlServer.Adapters;
using DAL.Interfaces;
using DAL.Tools;
using Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces.RepositoryInterfaces;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Esta clase provee los métodos necesarios para gestionar la información de las órdenes de compras en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class OrdenCompraSqlServerRepository : IOrdenCompraRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="OrdenCompraSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static OrdenCompraSqlServerRepository _instance = new OrdenCompraSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las órdenes de compra.
        /// </summary>
        public static OrdenCompraSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private OrdenCompraSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion

        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "OrdenCompraInsert";
        }

        private string UpdateStatement
        {
            get => "OrdenCompraUpdate";
        }

        private string DisableStatement
        {
            get => "OrdenCompraDisable";
        }

        private string DisableByIdEmpleadoStatement
        {
            get => "OrdenCompraDisableByIdEmpleado";
        }

        private string DisableByIdProveedorStatement
        {
            get => "OrdenCompraDisableByIdProveedor";
        }

        private string EnableStatement
        {
            get => "OrdenCompraEnable";
        }

        private string EnableByIdEmpleadoStatement
        {
            get => "OrdenCompraEnableByIdEmpleado";
        }

        private string EnableByIdProveedorStatement
        {
            get => "OrdenCompraEnableByIdProveedor";
        }

        private string SelectOneStatement
        {
            get => "OrdenCompraSelect";
        }

        private string SelectAllStatement
        {
            get => "OrdenCompraSelectAll";
        }

        private string SelectByIdEmpleadoStatement
        {
            get => "OrdenCompraSelectByIdEmpleado";
        }

        private string SelectByIdProveedorStatement
        {
            get => "OrdenCompraSelectByIdProveedor";
        }

        private string GetDescripcionStatement
        {
            get => "OrdenCompraDescripcion";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva orden de compra.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="OrdenCompra"/>> cargado con los datos de la nueva orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(OrdenCompra obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[11];
                parametros[0] = new SqlParameter("@IdOrdenCompra", obj.IdOrdenCompra);
                parametros[1] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[2] = new SqlParameter("@IdEmpresaDatosHistoricos", obj.EmpresaDatos.IdEmpresaDatosHistoricos);
                parametros[3] = new SqlParameter("@IdProveedor", obj.Proveedor.IdProveedor);
                parametros[4] = new SqlParameter("@IdEmpleado", obj.EmpleadoSolicitante.IdEmpleado);
                parametros[5] = new SqlParameter("@CondVenta", obj.CondVenta);
                parametros[6] = new SqlParameter("@SubtotalOC", obj.SubtotalOC);
                parametros[7] = new SqlParameter("@IVA", obj.IVA);
                parametros[8] = new SqlParameter("@Total", obj.Total);
                parametros[9] = new SqlParameter("@Moneda", obj.Moneda);
                parametros[10] = new SqlParameter("@Observaciones", obj.Observaciones);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una orden de compra existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="OrdenCompra"/>> cargado con los nuevos datos de la orden de compra.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(OrdenCompra obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[11];
                parametros[0] = new SqlParameter("@IdOrdenCompra", obj.IdOrdenCompra);
                parametros[1] = new SqlParameter("@FechaEmision", obj.FechaEmision);
                parametros[2] = new SqlParameter("@IdProveedor", obj.Proveedor.IdProveedor);
                parametros[3] = new SqlParameter("@IdEmpleado", obj.EmpleadoSolicitante.IdEmpleado);
                parametros[4] = new SqlParameter("@CondVenta", obj.CondVenta);
                parametros[5] = new SqlParameter("@SubtotalOC", obj.SubtotalOC);
                parametros[6] = new SqlParameter("@IVA", obj.IVA);
                parametros[7] = new SqlParameter("@Total", obj.Total);
                parametros[8] = new SqlParameter("@Moneda", obj.Moneda);
                parametros[9] = new SqlParameter("@Observaciones", obj.Observaciones);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una orden de compra habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra habilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una orden de compra deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos de las órdenes de compra encontradas. Si no existen órdenes de compra habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetAll()
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una orden de compra habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra.</param>
        /// <returns>Un objeto de tipo <see cref="OrdenCompra"/>> cargado con sus respectivos datos. Si no existe la orden de compra habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public OrdenCompra GetById(Guid id)
        {
            try
            {
                OrdenCompra ordencompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdOrdenCompra", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordencompra = OrdenCompraAdapter.Current.Adapt(campos);
                    }

                }

                return ordencompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas asociadas a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdEmpleado(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdEmpleado", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdProveedor(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedor", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra habilitadas asociadas a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdCliente(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdEmpleadoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdEmpleado", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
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
                   new SqlParameter("@IdOrdenCompra", id)))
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
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos de las órdenes de compra encontradas. Si no existen órdenes de compra, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetAllIncludingDisabled()
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de una orden de compra, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la orden de compra habilitada.</param>
        /// <returns>Un objeto de tipo <see cref="OrdenCompra"/>> cargado con sus respectivos datos. Si no existe la orden de compra, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public OrdenCompra GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                OrdenCompra ordencompra = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordencompra = OrdenCompraAdapter.Current.Adapt(campos);
                    }

                }

                return ordencompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, asociadas a un empleado.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del empleado.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdEmpleadoIncludingDisabled(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdProveedorIncludingDisabled(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las órdenes de compra, independientemente de su estado de habilitación, asociadas a un cliente.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="OrdenCompra"/>> cargado con los datos las órdenes de compra encontradas. Si no existen órdenes de compra, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del cliente.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<OrdenCompra> GetListByIdClienteIncludingDisabled(Guid id)
        {
            try
            {
                List<OrdenCompra> ordenescompra = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto OrdenCompra
                        ordenescompra.Add(OrdenCompraAdapter.Current.Adapt(campos));
                    }

                }

                return ordenescompra;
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
                parametros[0] = new SqlParameter("@IdOrdenCompra", id);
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
