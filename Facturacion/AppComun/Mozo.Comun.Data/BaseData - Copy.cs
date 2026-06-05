using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Reflection.Metadata;

namespace Mozo.Comun.Data
{
    public class BaseData
    {
        static BaseData()
        {
            Operators = new Dictionary<string, string>()
            {
                { "SELECT ", "--SELECT--" },
                { "WHERE ", "--WHERE--" },
                { "DROP ", "--DROP--" },
                { "EXECUTE ", "--EXECUTE--" },
                { "EXEC ", "--EXEC--" },
                { "dbo.", "--dbo.--" },
                { "sys.", "--sys.--" },
                { "DELETE ", "--DELETE--" },
                { "TRUNCATE ", "--TRUNCATE--" },
                { "FROM ", "--FROM--" },
                { "HAVING ", "--HAVING--" },
                { "INSERT ", "--INSERT--" },
                { "UPDATE ", "--UPDATE--" },
                { "CREATE ", "--CREATE--" },
                { "GRANT ", "--GRANT--" }
            };
        }
        private string _connectionString="";
        private readonly bool _clearInjection;

        public  SqlConnection Connection()
        {
            //string connectionString = _connectionString; // ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
        private SqlParameterCollection ParameterCollection(ref Parameter[] parameters)
        {

            if (parameters != null && parameters.Length != 0)
            {
                Parameter[] parameterArray = parameters;
                for (int i = 0; i < parameterArray.Length; i++)
                {
                    Parameter parameter = parameterArray[i];
                    SqlParameter name = new SqlParameter();
                    name.ParameterName = parameter.Name;
                    name.Value = this.CustomValue(parameter.Value);
                    name.Direction = parameter.Direction;
                    name.Size = parameter.Size;
                    dbCommand.Parameters.Add(name);
                }
            }
        }

        private object CustomValue(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }

            if (!this._clearInjection || !(value is String))
            {

                return value;
            }

            return MultipleReplace(value.ToString());
        }

        public static Dictionary<string, string> Operators;
        private string MultipleReplace(string text)
        {
            return Operators.Keys.Where<string>(new Func<string, bool>(text.Contains)).Aggregate<string, string>(text,
                (string current, string textToReplace) => current.Replace(textToReplace, Operators[textToReplace]));
        }
        public int ExecuteScalar(string commandText, CommandType commandType, ref Parameter[] parameters)//params SqlParameter[] commandParameters)
        {
            int affectedRows = 0;
            using (SqlConnection connection = Connection())
            {
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = commandType;
                    command.Parameters.AddRange(commandParameters);
                    affectedRows = command.ExecuteNonQuery();
                }
            }
            return affectedRows;
        }

        public T ExecuteScalar<T>(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            if (_connectionString == null || _connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (sqlText == null || sqlText.Length == 0)
                throw new ArgumentNullException("sqlText");


            T t;
            DbTransaction dbTransaction;
            using (DbCommand dbCommand =
                   RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
            {
                if (dbCommand.Connection.State != ConnectionState.Open)
                {
                    RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
                }

                if (this._transaction != null)
                {
                    DbCommand dbCommand1 = dbCommand;
                    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    if (currentTransaction != null)
                    {
                        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    }
                    else
                    {
                        dbTransaction = null;
                    }

                    dbCommand1.Transaction = dbTransaction;
                }

                dbCommand.Parameters.Clear();
                dbCommand.CommandText = this.CommandText(sqlText);
                dbCommand.CommandType = commandType;
                DbCommand dbCommand2 = dbCommand;
                int? nullable = commandTimeout;
                dbCommand2.CommandTimeout =
                    (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                if (parameters != null && parameters.Length != 0)
                {
                    Parameter[] parameterArray = parameters;
                    for (int i = 0; i < parameterArray.Length; i++)
                    {
                        Parameter parameter = parameterArray[i];
                        IDbDataParameter name = dbCommand.CreateParameter();
                        name.ParameterName = parameter.Name;
                        name.Value = this.CustomValue(parameter.Value);
                        name.Direction = parameter.Direction;
                        name.Size = parameter.Size;
                        dbCommand.Parameters.Add(name);
                    }
                }

                t = (T)dbCommand.ExecuteScalar();
                parameters = this.OutParameters(dbCommand.Parameters, parameters);
                dbCommand.Parameters.Clear();
            }

            return t;
        }


    }
}
