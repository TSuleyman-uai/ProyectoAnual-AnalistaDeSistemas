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
    /// Esta clase provee los métodos necesarios para gestionar la información de las materias primas en SQL Server mediante stored procedures.
    /// </summary>
    internal sealed class MateriaPrimaSqlServerRepository : IMateriaPrimaRepository
    {
        #region Singleton
        /// <summary>
        /// Instancia única del repositorio.
        /// </summary>
        /// <remarks>
        /// Implementa el patrón de diseño Singleton para garantizar que exista una única instancia de <see cref="MateriaPrimaSqlServerRepository"/> durante todo el ciclo de vida de la aplicación.
        /// </remarks>
        private readonly static MateriaPrimaSqlServerRepository _instance = new MateriaPrimaSqlServerRepository();

        /// <summary>
        /// Obtiene la instancia única del repositorio de las materias primas.
        /// </summary>
        public static MateriaPrimaSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        /// <summary>
        /// Constructor privado para evitar la creación de instancias externas.
        /// </summary>
        private MateriaPrimaSqlServerRepository()
        {
            //Implent here the initialization of your singleton
        }
        #endregion


        #region Statements
        // Nombres de los stored procedures utilizados por este repositorio.
        // Cada propiedad retorna el nombre exacto del stored procedure en la base de datos SQL correspondiente a cada operación.

        private string InsertStatement
        {
            get => "MateriaPrimaInsert";
        }

        private string UpdateStatement
        {
            get => "MateriaPrimaUpdate";
        }

        private string DisableStatement
        {
            get => "MateriaPrimaDisable";
        }

        private string DisableByIdProveedorStatement
        {
            get => "MateriaPrimaDisableByIdProveedor";
        }

        private string DisableByIdMateriaPrimaSubtipoStatement
        {
            get => "MateriaPrimaDisableByIdMateriaPrimaSubtipo";
        }

        private string EnableStatement
        {
            get => "MateriaPrimaEnable";
        }

        private string EnableByIdProveedorStatement
        {
            get => "MateriaPrimaEnableByIdProveedor";
        }

        private string EnableByIdMateriaPrimaSubtipoStatement
        {
            get => "MateriaPrimaEnableByIdMateriaPrimaSubtipo";
        }

        private string SelectOneStatement
        {
            get => "MateriaPrimaSelect";
        }

        private string SelectAllStatement
        {
            get => "MateriaPrimaSelectAll";
        }

        private string SelectByIdProveedorStatement
        {
            get => "MateriaPrimaSelectByIdProveedor";
        }

        private string SelectByIdMateriaPrimaTipoStatement
        {
            get => "MateriaPrimaSelectByIdMateriaPrimaTipo";
        }

        private string SelectByIdMateriaPrimaSubtipoStatement
        {
            get => "MateriaPrimaSelectByIdMateriaPrimaSubtipo";
        }
        #endregion

        /// <summary>
        /// Inserta una nueva materia prima.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrima"/>> cargado con los datos del nuevo detalle de factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Add(MateriaPrima obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdMateriaPrima", obj.IdMateriaPrima);
                parametros[1] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.Subtipo.IdMateriaPrimaSubtipo);
                parametros[2] = new SqlParameter("@UnidadMedida", obj.UnidadMedida.ToString());
                parametros[3] = new SqlParameter("@IdProveedor", obj.ProveedorComprado.IdProveedor);
                parametros[4] = new SqlParameter("@PrecioHistorico", obj.PrecioHistorico);
                parametros[5] = new SqlParameter("@PrecioActual", obj.PrecioActual);
                parametros[6] = new SqlParameter("@StockRecomendado", obj.StockRecomendado);
                parametros[7] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Actualiza los datos de una materia prima existente.
        /// </summary>
        /// <param name="obj">Objeto de tipo <see cref="MateriaPrima"/>> cargado con los nuevos datos del detalle de la factura.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Update(MateriaPrima obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[8];
                parametros[0] = new SqlParameter("@IdMateriaPrima", obj.IdMateriaPrima);
                parametros[1] = new SqlParameter("@IdMateriaPrimaSubtipo", obj.Subtipo.IdMateriaPrimaSubtipo);
                parametros[2] = new SqlParameter("@UnidadMedida", obj.UnidadMedida.ToString());
                parametros[3] = new SqlParameter("@IdProveedor", obj.ProveedorComprado.IdProveedor);
                parametros[4] = new SqlParameter("@PrecioHistorico", obj.PrecioHistorico);
                parametros[5] = new SqlParameter("@PrecioActual", obj.PrecioActual);
                parametros[6] = new SqlParameter("@StockRecomendado", obj.StockRecomendado);
                parametros[7] = new SqlParameter("@Extra", obj.Extra);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita una materia prima habilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima habilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Disable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Deshabilita todas las materias primas habilitadas asociadas a un proveedor.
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
        /// Deshabilita todas las materias primas habilitadas asociadas a un subtipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void DisableByIdMateriaPrimaSubtipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);

                SqlHelper.ExecuteNonQuery(DisableByIdMateriaPrimaSubtipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita una materia prima deshabilitada.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima deshabilitada.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void Enable(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);

                SqlHelper.ExecuteNonQuery(EnableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Habilita todas las materias primas deshabilitadas asociadas a un proveedor.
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
        /// Habilita todas las materias primas deshabilitadas asociadas a un subtipo de materia prima.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public void EnableByIdMateriaPrimaSubtipo(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdMateriaPrimaSubtipo", id);

                SqlHelper.ExecuteNonQuery(EnableByIdMateriaPrimaSubtipoStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas habilitados.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de los detalles de factura encontrados. Si no existen materias primas habilitadas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetAll()
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de materia prima habilitado.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima habilitado.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrima"/>> cargado con sus respectivos datos. Si no existe la materia prima habilitada, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrima GetById(Guid id)
        {
            try
            {
                MateriaPrima materiaprima = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrima", id)))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiaprima = MateriaPrimaAdapter.Current.Adapt(campos);
                    }

                }

                return materiaprima;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas habilitados asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdProveedor(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdProveedorStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdProveedor", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas habilitados asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdMateriaPrimaTipo(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaTipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaTipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas habilitados asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas habilitadas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdMateriaPrimaSubtipo(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectByIdMateriaPrimaSubtipoStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IdMateriaPrimaSubtipo", id)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de los detalles de factura encontrados. Si no existen materias primas, retorna un null.</returns>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetAllIncludingDisabled()
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter("@IncluirDeshabilitados", true)))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información completa de materia prima, independientemente de su estado de habilitación.
        /// </summary>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID de la materia prima.</param>
        /// <returns>Un objeto de tipo <see cref="MateriaPrima"/>> cargado con sus respectivos datos. Si no existe la materia prima, retorna un null.</returns> ??????????? HACER EXCEPCIÓN
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public MateriaPrima GetByIdIncludingDisabled(Guid id)
        {
            try
            {
                MateriaPrima materiaprima = null;

                SqlParameter[] parametros = new SqlParameter[2];
                parametros[0] = new SqlParameter("@IdMateriaPrima", id);
                parametros[1] = new SqlParameter("@IncluirDeshabilitados", true);

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                    parametros))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiaprima = MateriaPrimaAdapter.Current.Adapt(campos);
                    }

                }

                return materiaprima;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, asociadas a un proveedor.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del proveedor/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdProveedorIncludingDisabled(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, asociadas a un tipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del tipo de materia prima/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdMateriaPrimaTipoIncludingDisabled(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
            }
            catch (Exception ex)
            {
                //ex.HandleException();
                //ExceptionService.Current.HandleException(new DALException(ex));
                throw;
            }
        }

        /// <summary>
        /// Trae la información de todas las materias primas, independientemente de su estado de habilitación, asociadas a un subtipo de materia prima.
        /// </summary>
        /// <returns>Una lista de objetos de tipo <see cref="MateriaPrima"/>> cargado con los datos de las materias primas encontrados. Si no existen materias primas, retorna un null.</returns>
        /// <param name="id">Un objeto de tipo <see cref="Guid"/> el cual corresponde al ID del subtipo de materia prima/a.</param>
        /// <remarks>Los parámetros enviados al stored procedure deben respetar el orden definido en su implementación.</remarks> ?????????????????????????????????????????????
        /// <exception cref="">ACORDARSE DE ARMAR LAS EXCEPCIONES</exception>
        public List<MateriaPrima> GetListByIdMateriaPrimaSubtipoIncludingDisabled(Guid id)
        {
            try
            {
                List<MateriaPrima> materiasprimas = null;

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

                        //Usamos el adaptador para HIDRATAR el objeto MateriaPrima
                        materiasprimas.Add(MateriaPrimaAdapter.Current.Adapt(campos));
                    }

                }

                return materiasprimas;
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