using Microsoft.Data.SqlClient;
using System.Data;


namespace Mozo.Comun.Data
{
    public class SqlEntity : IDisposable
    {
        public string NO_CADENA_CONEXION { get; set; }
        // public string NO_ESQUEMA { get; set; }

        public string NOMBRE_PROCEDIMIENTO { get; set; }
        //  <AutoComplete()> _
        public SqlDataReader ObtenerDR(SqlConnection cn, string nombreSP, params SqlParameter[] parametros)
        {
            try
            {
                NOMBRE_PROCEDIMIENTO = nombreSP;
                SqlDataReader result = SqlHelper.ExecuteReader(cn, CommandType.StoredProcedure, nombreSP, parametros);
                return result;
            }
            catch (SqlException ex)
            {
                ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
                //ex.Data.Add("BD_CONSULTA_ORIGEN", Funciones.GET_SENTENCIA_SQL(nombreSP, parametros));
                throw ex;
            }
            catch (Exception e)
            {
                e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
                e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
                throw e;
            }
        }

        // <AutoComplete()> _
        //public DataTable I_Entity_SQL_Server.ObtenerDT(string nombreSP, params SqlParameter[] parametros)
        //{
        //    NOMBRE_PROCEDIMIENTO_ = nombreSP;
        //    SqlConnection cn = new SqlConnection(NO_CADENA_CONEXION);
        //    try {
        //        DataTable result = SQL_Helper.ExecuteDataTable(cn, CommandType.StoredProcedure, NO_ESQUEMA + "." + nombreSP, parametros);
        //        return result;
        //    } catch (SqlException ex) {
        //        ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
        //        ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
        //        throw ex;
        //    } catch (Exception e) {
        //        e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
        //        e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
        //        throw e;
        //    } finally {
        //        cn.Close();
        //        cn.Dispose();
        //        cn = null;
        //    }
        //}

        //<AutoComplete()> _
        //public DataSet I_Entity_SQL_Server.ObtenerDS(string nombreSP, params SqlParameter[] parametros)
        //{
        //    NOMBRE_PROCEDIMIENTO_ = nombreSP;
        //    SqlConnection cn = new SqlConnection(NO_CADENA_CONEXION);
        //    try {
        //        DataSet result = SQL_Helper.ExecuteDataset(cn, CommandType.StoredProcedure, NO_ESQUEMA + "." + nombreSP, parametros);
        //        return result;
        //    } catch (SqlException ex) {
        //        ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
        //        ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
        //        throw ex;
        //    } catch (Exception e) {
        //        e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
        //        e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
        //        throw e;
        //    } finally {
        //        cn.Close();
        //        cn.Dispose();
        //        cn = null;
        //    }
        //}

        //    <AutoComplete()> _

        public int EjecutarQR(string nombreSP, params SqlParameter[] parametros)
        {
            NOMBRE_PROCEDIMIENTO = nombreSP;
            SqlConnection cn = new SqlConnection(NO_CADENA_CONEXION);
            try
            {
                int result = SqlHelper.ExecuteNonQuery(cn, CommandType.StoredProcedure, nombreSP, parametros);
                return result;
            }
            catch (SqlException ex)
            {
                ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
                //ex.Data.Add("BD_CONSULTA_ORIGEN", Funciones.GET_SENTENCIA_SQL(nombreSP, parametros));
                throw ex;
            }
            catch (Exception e)
            {
                e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
                e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
                throw e;
            }
            finally
            {
                cn.Close();
                cn.Dispose();
                cn = null;
            }
        }
        //public int EjecutarQRTx(SqlCeTransaction objTransaction, string nombreSP, params SqlParameter[] parametros)
        //{
        //	//Implements IEntity.EjecutarQR
        //	NOMBRE_PROCEDIMIENTO = nombreSP;
        //	int result = SqlHelper.ExecuteNonQuery(objTransaction, CommandType.StoredProcedure, NO_ESQUEMA + "." + nombreSP, parametros);
        //	return result;
        //}

        public int EjecutarQRTx(SqlConnection objConection, string nombreSP, params SqlParameter[] parametros)
        {
            //Implements IEntity.EjecutarQR
            NOMBRE_PROCEDIMIENTO = nombreSP;
            int result = SqlHelper.ExecuteNonQuery(objConection, CommandType.StoredProcedure, nombreSP, parametros);
            return result;
        }

        //   <AutoComplete()> _
        public object EjecutarESstr(string nombreSP, params SqlParameter[] parametros)
        {
            NOMBRE_PROCEDIMIENTO = nombreSP;
            SqlConnection cn = new SqlConnection(NO_CADENA_CONEXION);
            try
            {
                object result = SqlHelper.ExecuteScalar(cn, CommandType.StoredProcedure, nombreSP, parametros);
                return result;
            }
            catch (SqlException ex)
            {
                ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
                //ex.Data.Add("BD_CONSULTA_ORIGEN", Funciones.GET_SENTENCIA_SQL(nombreSP, parametros));
                throw ex;
            }
            catch (Exception e)
            {
                e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
                e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
                throw e;
            }
            finally
            {
                cn.Close();
                cn.Dispose();
                cn = null;
            }
        }

        public SqlEntity()
        {
            NO_CADENA_CONEXION = Cripto.Cn("Recaudacion", "dddd");
        }


        //Destruir objetos
        private bool disposed = false;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        public virtual void Dispose(bool disposing)
        {
            if (disposed) return;

            if (disposing)
            {
                //Objetos Administrados

            }
            //Objetos No Administrados, Establecer campos grandes como Null.
            NO_CADENA_CONEXION = null;
            NOMBRE_PROCEDIMIENTO = null;
            NOMBRE_PROCEDIMIENTO = null;
            this.disposed = true;
        }

        ~SqlEntity() { Dispose(false); }
        //Fin Destruir objetos


    }
}
