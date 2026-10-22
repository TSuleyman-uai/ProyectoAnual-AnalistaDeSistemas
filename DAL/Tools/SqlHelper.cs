using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL.Tools
{
    /// <summary>
    /// Proporciona métodos auxiliares para ejecutar comandos y consultas en SQL Server, simplificando el acceso a la base de datos desde los repositorios.
    /// </summary>
    /// <remarks>
    /// Centraliza la creación de conexiones, la ejecución de comandos y el envío de parámetros, evitando repetir el mismo código en cada repositorio.
    /// </remarks>
    internal static class SqlHelper
    {
        /// <summary>
        /// Cadena de conexión utilizada para establecer la comunicación con la base de datos SQL Server.
        /// </summary>
        readonly static string connectionString;

        /// <summary>
        /// Inicializa la cadena de conexión utilizada por la aplicación.
        /// </summary>
        static SqlHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["MainConnectionString"].ConnectionString;
        }

        /// <summary>
        /// Reemplaza los valores nulos por <see cref="DBNull.Value"/> antes de enviar los parámetros a SQL Server.
        /// </summary>
        /// <param name="parameters">Colección de parámetros que serán enviados al comando SQL.</param>
        private static void CheckNullables(SqlParameter[] parameters)
        {
            foreach (SqlParameter item in parameters)
            {
                if (item.SqlValue == null)
                {
                    item.SqlValue = DBNull.Value;
                }
            }
        }

        /// <summary>
        /// Ejecuta un comando que no devuelve registros.
        /// </summary>
        /// <param name="commandText">Nombre del stored procedure o comando SQL a ejecutar.</param>
        /// <param name="commandType">Tipo de comando que se ejecutará.</param>
        /// <param name="parameters">Parámetros enviados al comando.</param>
        /// <returns>Cantidad de registros afectados por la operación.</returns>
        /// <remarks>Se utiliza para operaciones como altas, modificaciones, habilitaciones y deshabilitaciones.</remarks>
        public static Int32 ExecuteNonQuery(String commandText,
            CommandType commandType, params SqlParameter[] parameters)
        {
            CheckNullables(parameters);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(commandText, conn))
                {
                    // There're three command types: StoredProcedure, Text, TableDirect. The TableDirect 
                    // type is only for OLE DB.  
                    cmd.CommandType = commandType;
                    cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Ejecuta una consulta que devuelve un único valor.
        /// </summary>
        /// <param name="commandText">Nombre del stored procedure o comando SQL a ejecutar.</param>
        /// <param name="commandType">Tipo de comando que se ejecutará.</param>
        /// <param name="parameters">Parámetros enviados al comando.</param>
        /// <returns>Valor obtenido como resultado de la consulta.</returns>
        /// <remarks>Se utiliza en consultas que devuelven un único dato, como cantidades, sumatorias o valores máximos.</remarks>
        public static Object ExecuteScalar(String commandText,
            CommandType commandType, params SqlParameter[] parameters)
        {
            CheckNullables(parameters);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(commandText, conn))
                {
                    cmd.CommandType = commandType;
                    cmd.Parameters.AddRange(parameters);

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }


        /// <summary>
        /// Ejecuta una consulta y devuelve los registros obtenidos.
        /// </summary>
        /// <param name="commandText">Nombre del stored procedure o comando SQL a ejecutar.</param>
        /// <param name="commandType">Tipo de comando que se ejecutará.</param>
        /// <param name="parameters">Parámetros enviados al comando.</param>
        /// <returns>Un objeto <see cref="SqlDataReader"/> con los registros obtenidos.</returns>
        /// <remarks>Se utiliza para recuperar información de la base de datos.</remarks>
        public static SqlDataReader ExecuteReader(String commandText,
            CommandType commandType, params SqlParameter[] parameters)
        {
            CheckNullables(parameters);

            SqlConnection conn = new SqlConnection(connectionString);

            using (SqlCommand cmd = new SqlCommand(commandText, conn))
            {
                cmd.CommandType = commandType;
                cmd.Parameters.AddRange(parameters);

                conn.Open();
                // When using CommandBehavior.CloseConnection, the connection will be closed when the 
                // IDataReader is closed.
                SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                return reader;
            }
        }
    }
}
