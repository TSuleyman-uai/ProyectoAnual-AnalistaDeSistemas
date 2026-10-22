using Services.DAL.Tools;
using Services.DAL.Implementations.SqlServer.Adapters;
using Services.DAL.Interfaces;
using Services.Domain.Composite;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DAL.Implementations.SqlServer
{

    internal sealed class PatenteSqlServerRepository : IGenericRepository<Patente>
    {
        #region Singleton
        private readonly static PatenteSqlServerRepository _instance = new PatenteSqlServerRepository();

        public static PatenteSqlServerRepository Current
        {
            get
            {
                return _instance;
            }
        }

        private PatenteSqlServerRepository()
        {
            //Implement here the initialization code
        }


        #endregion


        #region Statements
        private string InsertStatement
        {
            get => "Patente_Insert";
        }

        private string UpdateStatement
        {
            get => "Patente_Update";
        }

        private string DisableStatement
        {
            get => "Patente_Delete";
        }

        private string SelectOneStatement
        {
            get => "Patente_Select";
        }

        private string SelectAllStatement
        {
            get => "Patente_SelectAll";
        }
        #endregion


        public void Add(Patente obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdPatente", obj.Id);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[2] = new SqlParameter("@MenuNombre", obj.MenuName);
                parametros[2] = new SqlParameter("@Vista", obj.FormName);

                SqlHelper.ExecuteNonQuery(InsertStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Update(Patente obj)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[3];
                parametros[0] = new SqlParameter("@IdPatente", obj.Id);
                parametros[1] = new SqlParameter("@Descripcion", obj.Descripcion);
                parametros[2] = new SqlParameter("@MenuNombre", obj.MenuName);
                parametros[2] = new SqlParameter("@Vista", obj.FormName);

                SqlHelper.ExecuteNonQuery(UpdateStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void Delete(Guid id)
        {
            try
            {
                SqlParameter[] parametros = new SqlParameter[1];
                parametros[0] = new SqlParameter("@IdPatente", id);

                SqlHelper.ExecuteNonQuery(DisableStatement, System.Data.CommandType.StoredProcedure, parametros);
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public List<Patente> GetAll()
        {
            try
            {
                List<Patente> patentes = new List<Patente>();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectAllStatement, System.Data.CommandType.StoredProcedure,
                    new SqlParameter[] { }))
                {
                    while (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptor para HIDRATAR el objeto Patente
                        patentes.Add(PatenteAdapter.Current.Adapt(campos));
                    }

                }
                return patentes;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public Patente GetById(Guid id)
        {
            try
            {
                Patente patente = new Patente();

                using (SqlDataReader dr = SqlHelper.ExecuteReader(SelectOneStatement, System.Data.CommandType.StoredProcedure,
                  new SqlParameter[] { new SqlParameter("@IdPatente", id) }))
                {
                    if (dr.Read())
                    {
                        object[] campos = new object[dr.FieldCount];
                        dr.GetSqlValues(campos);

                        //Usamos el adaptor para HIDRATAR el objeto Patente
                        patente = PatenteAdapter.Current.Adapt(campos);
                    }
                }
                return patente;
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }
    }

}
