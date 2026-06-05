using System.Data;

using Microsoft.Data.SqlClient;

using Mozo.Comun.Data;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadBusiness.Login;
public class BackupBusiness : IDisposable
{
    BaseData data;
    public BackupBusiness()
    {
        data = new BaseData();
    }

    public void Dispose() => data.Dispose();

    public void Save(string fileName)
    {
        string connectionString = data.ConnectionString("Logistica");// ConfigurationManager.ConnectionStrings["MyConnString"].ConnectionString;

        // read backup folder from config file ("C:/temp/")
        //var backupFolder = ConfigurationManager.AppSettings["BackupFolder"];

        SqlConnectionStringBuilder sqlConStrBuilder = new SqlConnectionStringBuilder(connectionString);

        // set backupfilename (you will get something like: "C:/temp/MyDatabase-2013-12-07.bak")
        //var backupFileName = String.Format("{0}{1}-{2}.bak",
        //    backupFolder, sqlConStrBuilder.InitialCatalog,
        //    DateTime.Now.ToString("yyyy-MM-dd"));

        const string query = @"BACKUP DATABASE @db TO DISK = @file;";
        using (var connection = new SqlConnection(sqlConStrBuilder.ConnectionString))
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@db", SqlDbType.NVarChar, 128).Value = sqlConStrBuilder.InitialCatalog;
            command.Parameters.Add("@file", SqlDbType.NVarChar, 255).Value = fileName;

            connection.Open();
            command.ExecuteNonQuery();
        }
    }


}