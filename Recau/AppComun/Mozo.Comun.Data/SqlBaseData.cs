using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Runtime.Caching;
using System.Security.Cryptography;

namespace Mozo.Comun.Data
{
    public static class Cripto
    {
        //public static string DesencriptarCN(string _TXESQUEMA)
        //{
        //    return System.Configuration.ConfigurationManager.AppSettings[_TXESQUEMA].ToString();
        //}


        public static string Cn(string connectionStringsKey, string key)
        {
            //return ConfigurationManager.ConnectionStrings("cnx").ToString()

            //return "user id=orgpol_readd;data source=opelec;password=y21tYGq"; // tx_conexion
            // return "user id=SA2005;data source=MTDDESA5;password=desarrollo"; // tx_conexion
            //return "user id=sa2005;data source=MTDPROD;password=amos855"; // tx_conexion
            //Data Source=MTDPROD;User ID=sa2005;Password=amos855
            //return "user id=orgpolv2;data source=DEOPELEC;password=desarrollo"; // tx_conexion
            ObjectCache cacheName = MemoryCache.Default;
            CacheItemPolicy policy = new CacheItemPolicy();
            // Indicamos la prioridad de la politica.
            policy.Priority = CacheItemPriority.Default;
            policy.AbsoluteExpiration = DateTimeOffset.Now.AddHours(5);

            string? txConexion = cacheName[connectionStringsKey] as string;

            //string? txConexion = cacheName[connectionStringsKey] as string;
            if (txConexion == null)
            {
                txConexion = DecryptTripleDES(ConfigurationManager.ConnectionStrings[connectionStringsKey].ToString(), key);
                cacheName.Set(connectionStringsKey, txConexion, policy);
                //HttpRuntime.Cache.Insert(esquema, tx_conexion, null, DateTime.Now.AddHours(12), TimeSpan.Zero, System.Web.Caching.CacheItemPriority.High, null);
            }
            //else
            //{
            //    tx_conexion = HttpRuntime.Cache[esquema].ToString();
            //}

            return txConexion;

        }


        public static string EncryptTripleDES(string sIn, string key)
        {
            var DES = new TripleDESCryptoServiceProvider();
            var hashMD5 = new MD5CryptoServiceProvider();
            // Compute the MD5 hash.
            DES.Key = hashMD5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(key));
            // Set the cipher mode.
            DES.Mode = CipherMode.ECB;
            // Create the encryptor.
            var DESEncrypt = DES.CreateEncryptor();
            // Get a byte array of the string.
            var Buffer = System.Text.Encoding.ASCII.GetBytes(sIn);
            // Transform and return the string.
            return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }

        public static string DecryptTripleDES(string sOut, string key)
        {
            return sOut;

            var DES = new TripleDESCryptoServiceProvider();
            var hashMD5 = new MD5CryptoServiceProvider();

            // Compute the MD5 hash.
            DES.Key = hashMD5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(key));
            // Set the cipher mode.
            DES.Mode = CipherMode.ECB;
            // Create the decryptor.
            var DESDecrypt = DES.CreateDecryptor();
            var Buffer = Convert.FromBase64String(sOut);
            // Transform and return the string.
            return System.Text.Encoding.ASCII.GetString(DESDecrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }
    }
    public class SqlBaseData : IDisposable
    {
        private SqlEntity _SqlHelper;
        private bool disposedValue = false;

        //Por Compatibilidad, despues eliminar
        public string Esquema
        {
            get
            {
                return Cripto.Cn("Recaudacion", "dddd");
            }
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _SqlHelper.Dispose();
                    _SqlHelper = null;
                }
            }
            disposedValue = true;
        }

        // Visual Basic agregó este código para implementar correctamente el modelo descartable.
        public void Dispose()
        {
            // No cambie este código. Coloque el código de limpieza en Dispose (ByVal que se dispone como Boolean).
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        //public Oracle_Entity ORACLEHELPER
        //{
        //    get { return _OracleHelper; }
        //    set { _OracleHelper = value; }
        //}

        public SqlEntity SqlHelper
        {
            get
            {
                return _SqlHelper;
            }
            set
            {
                _SqlHelper = value;
            }
        }

        // Public Sub Cambiar_Esquema(ByVal TX_ESQUEMA__ As String)
        // TX_ESQUEMA_ = TX_ESQUEMA__
        // OracleHelper_ = New Oracle_Entity(TX_ESQUEMA_, KEY)
        // End Sub

        public SqlBaseData()
        {
            _SqlHelper = new SqlEntity();// Oracle_Entity("CnOrgPolV2", "");
        }
        public void pCerrarDR(SqlConnection cn, SqlDataReader dr)
        {
            if (!(dr == null))
            {
                if (dr.IsClosed == false)
                    dr.Close();
                dr.Dispose();
                dr = null;
            }
            cn.Close();
            cn.Dispose();
            cn = null;
        }
    }
}