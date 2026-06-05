using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Runtime.Caching;
using System.Text;

using Microsoft.Data.SqlClient;

//using System.Transactions;

namespace Mozo.Comun.Data
{

    public class BaseData : IDisposable
    {


        public static Dictionary<string, string> Operators;

        private readonly bool _clearInjection;
        private bool _disposed;
        private string _schema;



        public string ConnectionString(string connectionStringsKey)
        {
            ObjectCache cacheName = MemoryCache.Default;
            CacheItemPolicy policy = new CacheItemPolicy();
            // Indicamos la prioridad de la politica.
            policy.Priority = CacheItemPriority.Default;
            policy.AbsoluteExpiration = DateTimeOffset.Now.AddHours(5);

            string? txConexion = cacheName[connectionStringsKey] as string;

            //string? txConexion = cacheName[connectionStringsKey] as string;
            if (txConexion == null)
            {
                txConexion = ConfigurationManager.ConnectionStrings[connectionStringsKey].ToString();
                cacheName.Set(connectionStringsKey, txConexion, policy);
                //HttpRuntime.Cache.Insert(esquema, tx_conexion, null, DateTime.Now.AddHours(12), TimeSpan.Zero, System.Web.Caching.CacheItemPriority.High, null);
            }
            //else
            //{
            //    tx_conexion = HttpRuntime.Cache[esquema].ToString();
            //}

            return txConexion;

        }
        public BaseData(string schema = null, bool clearInjection = true)
        {
            this._disposed = false;
            this._clearInjection = clearInjection;
            if (schema != null)
            {
                this._schema = schema + ".";
            }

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

        public SqlConnection Connection()
        {
            //string connectionString = _connectionString; // ConfigurationManager.ConnectionStrings["DefaultConnectionString"].ConnectionString;
            SqlConnection connection = new SqlConnection(ConnectionString("Logistica"));
            connection.Open();
            return connection;
        }
        //protected IDbConnection Connection
        //{
        //    get { return RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database); }
        //}

        //protected IDbTransaction Transaction
        //{
        //    get
        //    {
        //        IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
        //        if (currentTransaction == null)
        //        {
        //            return null;
        //        }

        //        return DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
        //    }
        //}

        //public void BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        //{
        //    if (RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).State != ConnectionState.Open)
        //    {
        //        RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).Open();
        //    }

        //    this._transaction = RelationalDatabaseFacadeExtensions.BeginTransaction(this._ctx.Database, isolationLevel);
        //}

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }


        private string CommandText(string commandText)
        {
            if (commandText.IndexOf(".") > -1)
            {
                return commandText;
            }
            else
            {
                return _schema + commandText;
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

            return this.MultipleReplace(value.ToString());
        }
        protected virtual void Dispose(bool disposing)
        {
            if (this._disposed)
            {
                return;
            }

            if (disposing)
            {
            }

            this._disposed = true;
        }
        protected int ExecuteNonQuery(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteNonQuery(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }
        protected int ExecuteNonQuery(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            int num;
            using (SqlConnection connection = Connection())
            {
                using (SqlCommand sqlCommand = new SqlCommand(sqlText, connection))
                {

                    sqlCommand.Parameters.Clear();
                    sqlCommand.CommandText = this.CommandText(sqlText);
                    sqlCommand.CommandType = commandType;
                    //DbCommand dbCommand2 = dbCommand;
                    //int? nullable = commandTimeout;
                    //dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                    if (parameters != null && parameters.Length != 0)
                    {
                        Parameter[] parameterArray = parameters;
                        for (int i = 0; i < parameterArray.Length; i++)
                        {
                            Parameter parameter = parameterArray[i];
                            SqlParameter name = sqlCommand.CreateParameter();
                            name.ParameterName = parameter.Name;
                            name.Value = this.CustomValue(parameter.Value);
                            name.Direction = parameter.Direction;
                            name.Size = parameter.Size;
                            sqlCommand.Parameters.Add(name);
                        }
                    }

                    num = sqlCommand.ExecuteNonQuery();
                    parameters = this.OutParameters(sqlCommand.Parameters, parameters);
                    sqlCommand.Parameters.Clear();
                }
            }

            return num;
        }
        public IEnumerable<T> ExecuteReader<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteReader<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }

        protected T ExecuteReaderOne<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            IEnumerable<T> r = this.ExecuteReader<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
            return r.FirstOrDefault();
        }

        protected IEnumerable<T> ExecuteReader<T>(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            bool encontrado = false;
            DbTransaction dbTransaction;
            List<T> ts = new();
            using (SqlConnection connection = Connection())
            {
                using (SqlCommand sqlCommand = new SqlCommand(sqlText, connection))
                {
                    sqlCommand.Parameters.Clear();
                    sqlCommand.CommandText = this.CommandText(sqlText);
                    sqlCommand.CommandType = commandType;
                    //DbCommand dbCommand2 = dbCommand;
                    //int? nullable = commandTimeout;
                    //dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                    if (parameters != null && parameters.Length != 0)
                    {
                        Parameter[] parameterArray = parameters;
                        for (int i = 0; i < parameterArray.Length; i++)
                        {
                            Parameter parameter = parameterArray[i];
                            SqlParameter name = sqlCommand.CreateParameter();
                            name.ParameterName = parameter.Name;
                            name.Value = this.CustomValue(parameter.Value);
                            name.Direction = parameter.Direction;
                            name.Size = parameter.Size;
                            sqlCommand.Parameters.Add(name);
                        }
                    }

                    using (DbDataReader dbDataReaders = sqlCommand.ExecuteReader())
                    {
                        if (dbDataReaders.HasRows)
                        {
                            int fieldCount = dbDataReaders.FieldCount;

                            List<FieldParentModel> FieldParentLst = new();

                            for (int j = 0; j < fieldCount; j++)
                            {
                                string nameField = dbDataReaders.GetName(j);
                                string[] nameFieldLst = nameField.Split(".");
                                if (nameFieldLst.Count() == 1)
                                {
                                    FieldParentLst.Add(new() { Index = j, NameField = nameField });
                                }
                                else if (nameFieldLst.Count() == 2)
                                {
                                    string nameFieldParent = nameFieldLst[0];
                                    string nameFieldChild = nameFieldLst[1];
                                    FieldParentModel FieldParent = FieldParentLst.Find(x => x.NameEntity == nameFieldParent);
                                    if (FieldParent == null)
                                    {
                                        FieldParent = new() { Index = j, NameEntity = nameFieldParent };
                                        FieldParentLst.Add(FieldParent);
                                    }
                                    FieldParent.FieldChildLst.Add(new() { Index = j, NameEntity = nameFieldParent, NameField = nameFieldChild });
                                }
                                // nums[j] = dbDataReaders.GetName(j);
                            }
                            //nums = nums.OrderBy(x => x).ToArray();

                            object[] objArray = new Object[fieldCount];
                            while (dbDataReaders.Read())
                            {
                                dbDataReaders.GetValues(objArray);
                                T t = Activator.CreateInstance<T>();
                                foreach (PropertyInfo runtimeProperty in t.GetType().GetRuntimeProperties())
                                {
                                    //foreach (KeyValuePair<int, string> num in nums)
                                    int Length = FieldParentLst.Count();
                                    for (int k = 0; k < Length; k++)
                                    {
                                        //dbDataReaders.GetValue("");
                                        FieldParentModel FieldParent = FieldParentLst[k];
                                        //string field = nums[k];
                                        //string[] fieldLst = field.Split(".");
                                        if (FieldParent.FieldChildLst.Count() == 0)
                                        {
                                            //field = fieldLst[0];
                                            object obj = null;

                                            if (runtimeProperty.Name == "CoEstadoPagina")
                                            {
                                                // continue;
                                                obj = 2;

                                            }
                                            else if (runtimeProperty.Name.ToUpper() != FieldParent.NameField.ToUpper())
                                            {
                                                continue;
                                            }
                                            else
                                            {
                                                obj = dbDataReaders.GetValue(FieldParent.NameField);
                                            }

                                            //object obj = objArray[num.Key];
                                            //object obj = objArray[k];



                                            if (obj.GetType() == typeof(DBNull))
                                            {
                                                continue;
                                            }

                                            Type propertyType = runtimeProperty.PropertyType;
                                            var targetType = IsNullableType(propertyType)
                                                ? Nullable.GetUnderlyingType(propertyType)
                                                : propertyType;
                                            obj = Convert.ChangeType(obj, targetType);
                                            runtimeProperty.SetValue(t, obj, null);

                                            if (encontrado == false)
                                            {

                                                encontrado = true;
                                            }


                                            break;
                                        }
                                        else if (FieldParent.FieldChildLst.Count() > 0)
                                        {
                                            //field = fieldLst[1];

                                            if (runtimeProperty.Name.ToUpper() != FieldParent.NameEntity.ToUpper())
                                            {
                                                continue;
                                            }


                                            //PropertyInfo runtimeSubProperty = runtimeProperty.GetType().GetProperty(FieldParent.NameEntity);
                                            bool flCreoNested = false;
                                            object t2 = null;


                                            List<FieldChildModel> FieldChildLst = FieldParent.FieldChildLst;
                                            foreach (FieldChildModel FieldChild in FieldChildLst)
                                            {
                                                object obj = dbDataReaders.GetValue(FieldChild.NameFieldTotal);
                                                if (obj.GetType() == typeof(DBNull))
                                                {
                                                    continue;
                                                }

                                                if (flCreoNested == false)
                                                {
                                                    t2 = Activator.CreateInstance(runtimeProperty.PropertyType);
                                                    runtimeProperty.SetValue(t, t2, null);
                                                    flCreoNested = true;
                                                }


                                                PropertyInfo nested = t2.GetType().GetProperty(FieldChild.NameField);
                                                if (nested != null)
                                                {
                                                    Type propertyType = nested.PropertyType;
                                                    var targetType = IsNullableType(propertyType)
                                                        ? Nullable.GetUnderlyingType(propertyType)
                                                        : propertyType;
                                                    obj = Convert.ChangeType(obj, targetType);
                                                    //runtimeProperty.SetValue(t, obj, null);

                                                    nested.SetValue(t2, obj, null);
                                                }
                                            }


                                            //object obj = objArray[num.Key];

                                            //runtimeProperty.SetValue(t, runtimeSubProperty);

                                            //runtimeProperty.SetValue(t, obj, null);
                                            break;
                                        }
                                    }
                                }

                                ts.Add(t);
                            }
                        }
                    }

                    parameters = this.OutParameters(sqlCommand.Parameters, parameters);
                    sqlCommand.Parameters.Clear();
                }
            }

            return ts;

        }

        private static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }

        public T ExecuteScalar<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteScalar<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }

        protected T ExecuteScalar<T>(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            T t;
            //DbTransaction dbTransaction;
            using (SqlConnection connection = Connection())
            {
                using (SqlCommand sqlCommand = new SqlCommand(sqlText, connection))
                {
                    //if (this._transaction != null)
                    //{
                    //    DbCommand dbCommand1 = dbCommand;
                    //    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    //    if (currentTransaction != null)
                    //    {
                    //        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    //    }
                    //    else
                    //    {
                    //        dbTransaction = null;
                    //    }

                    //    dbCommand1.Transaction = dbTransaction;
                    //}

                    sqlCommand.Parameters.Clear();
                    sqlCommand.CommandText = this.CommandText(sqlText);
                    sqlCommand.CommandType = commandType;

                    //SqlCommand sqlCommand2 = sqlCommand;
                    //int? nullable = commandTimeout;
                    //sqlCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : sqlCommand.CommandTimeout);

                    if (parameters != null && parameters.Length != 0)
                    {
                        Parameter[] parameterArray = parameters;
                        for (int i = 0; i < parameterArray.Length; i++)
                        {
                            Parameter parameter = parameterArray[i];
                            SqlParameter parameterInto = sqlCommand.CreateParameter();
                            parameterInto.ParameterName = parameter.Name;
                            parameterInto.Value = this.CustomValue(parameter.Value);
                            parameterInto.Direction = parameter.Direction;
                            parameterInto.Size = parameter.Size;
                            sqlCommand.Parameters.Add(parameterInto);
                        }
                    }

                    t = (T)sqlCommand.ExecuteScalar();
                    parameters = this.OutParameters(sqlCommand.Parameters, parameters);
                    sqlCommand.Parameters.Clear();


                }
            }
            return t;
        }



        //protected string ExecuteXmlReader(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        //{
        //    return this.ExecuteXmlReader(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        //}

        //protected string ExecuteXmlReader(string sqlText, CommandType commandType, ref Parameter[] parameters,
        //    int? commandTimeout = null)
        //{
        //    string str;
        //    DbTransaction dbTransaction;
        //    StringBuilder stringBuilder = new();
        //    using (DbCommand dbCommand =
        //           RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
        //    {
        //        if (dbCommand.Connection.State != ConnectionState.Open)
        //        {
        //            RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
        //        }

        //        if (this._transaction != null)
        //        {
        //            DbCommand dbCommand1 = dbCommand;
        //            IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
        //            if (currentTransaction != null)
        //            {
        //                dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
        //            }
        //            else
        //            {
        //                dbTransaction = null;
        //            }

        //            dbCommand1.Transaction = dbTransaction;
        //        }

        //        dbCommand.Parameters.Clear();
        //        dbCommand.CommandText = this.CommandText(sqlText);
        //        dbCommand.CommandType = commandType;
        //        DbCommand dbCommand2 = dbCommand;
        //        int? nullable = commandTimeout;
        //        dbCommand2.CommandTimeout =
        //            (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
        //        if (parameters != null && parameters.Length != 0)
        //        {
        //            Parameter[] parameterArray = parameters;
        //            for (int i = 0; i < parameterArray.Length; i++)
        //            {
        //                Parameter parameter = parameterArray[i];
        //                IDbDataParameter name = dbCommand.CreateParameter();
        //                name.ParameterName = parameter.Name;
        //                name.Value = this.CustomValue(parameter.Value);
        //                name.Direction = parameter.Direction;
        //                name.Size = parameter.Size;
        //                dbCommand.Parameters.Add(name);
        //            }
        //        }

        //        using (DbDataReader dbDataReaders = dbCommand.ExecuteReader())
        //        {
        //            if (dbDataReaders.HasRows)
        //            {
        //                while (dbDataReaders.Read())
        //                {
        //                    if (dbDataReaders.GetValue(0).GetType() == typeof(DBNull))
        //                    {
        //                        continue;
        //                    }

        //                    stringBuilder.Append((String)dbDataReaders.GetValue(0));
        //                }
        //            }
        //            else
        //            {
        //                dbCommand.Parameters.Clear();
        //                str = null;
        //                return str;
        //            }
        //        }

        //        parameters = this.OutParameters(dbCommand.Parameters, parameters);
        //        dbCommand.Parameters.Clear();
        //        return stringBuilder.ToString();
        //    }

        //    return str;
        //}

        private string FormatParameters(Parameter[] para)
        {
            StringBuilder stringBuilder = new();
            Parameter[] parameterArray = para;
            for (int i = 0; i < parameterArray.Length; i++)
            {
                Parameter parameter = parameterArray[i];
                if (parameter.Value == null)
                {
                    stringBuilder.Append(String.Format("{0} = {1},", parameter.Name, "null"));
                }
                else if (parameter.Value is String)
                {
                    string str = parameter.Value.ToString();
                    string str1 = (this._clearInjection ? this.MultipleReplace(str) : str);
                    stringBuilder.Append(String.Format("{0} = N'{1}',", parameter.Name, str1.Replace("'", "''")));
                }
                else if (parameter.Value is DateTime)
                {
                    string name = parameter.Name;
                    DateTime dateTime = Convert.ToDateTime(parameter.Value);
                    stringBuilder.Append(String.Format("{0} = N'{1}',", name,
                        dateTime.ToString("yyyy-MM-dd HH:mm:ss")));
                }
                else if (parameter.Value is Int32 || parameter.Value is Int64 || parameter.Value is Int16)
                {
                    stringBuilder.Append(string.Format("{0} = {1},", parameter.Name, parameter.Value));
                }
                else if (!(parameter.Value is bool))
                {
                    string str2 = parameter.Value.ToString().Replace("'", "''");
                    stringBuilder.Append(String.Format("{0} = N'{1}',", parameter.Name, str2));
                }
                else
                {
                    bool value = (Boolean)parameter.Value;
                    stringBuilder.Append(String.Format("{0} = {1},", parameter.Name, (value ? 1 : 0)));
                }
            }

            return stringBuilder.ToString().TrimEnd(new Char[] { ',' });
        }

        private string MultipleReplace(string text)
        {
            return Operators.Keys.Where<string>(new Func<string, bool>(text.Contains)).Aggregate<string, string>(text,
                (string current, string textToReplace) => current.Replace(textToReplace, Operators[textToReplace]));
        }

        private Parameter[] OutParameters(DbParameterCollection cmdParameters, Parameter[] parameters)
        {
            if (parameters != null && parameters.Length != 0)
            {
                foreach (object cmdParameter in cmdParameters)
                {
                    IDataParameter value = (IDataParameter)cmdParameter;
                    if (value.Direction != ParameterDirection.InputOutput &&
                        value.Direction != ParameterDirection.Output)
                    {
                        continue;
                    }

                    parameters.First<Parameter>((Parameter x) => x.Name == value.ParameterName).Value = value.Value;
                }

                parameters = ((IEnumerable<Parameter>)parameters).Where<Parameter>((Parameter x) =>
                {
                    if (x.Direction == ParameterDirection.InputOutput)
                    {
                        return true;
                    }

                    return x.Direction == ParameterDirection.Output;
                }).ToArray<Parameter>();
            }

            return parameters;
        }

        public class FieldParentModel
        {
            public FieldParentModel()
            {
                FieldChildLst = new();
            }

            public int? Index { get; set; }
            public string NameEntity { get; set; }
            public string NameField { get; set; }
            public List<FieldChildModel> FieldChildLst { get; set; }
        }

        public class FieldChildModel
        {
            public int? Index { get; set; }
            public string NameEntity { get; set; }
            public string NameField { get; set; }

            public string NameFieldTotal
            {
                get { return NameEntity + "." + NameField; }
            }
        }
    }
}