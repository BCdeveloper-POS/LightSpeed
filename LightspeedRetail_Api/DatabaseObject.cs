using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LightspeedRetail_Api
{
    class DatabaseObject
    {
        string constr = ConfigurationManager.AppSettings.Get("LiquorAppsConnectionString");

        public DataTable GetDataTable(string StoredProcedure, List<SqlParameter> sqlParams)
        {
            DataTable dtResult = new DataTable();

            try
            {
                
                // Console.WriteLine("constr-from-Appconfig " + constr);
                // If App.config doesn't have the connection string, use dbsettings.json
                if (string.IsNullOrWhiteSpace(constr))
                {
                    string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbsettings.json");

                    if (File.Exists(filePath))
                {
                    try
                    {
                        DbSettings dbcon = JsonConvert.DeserializeObject<DbSettings>(
                            File.ReadAllText(filePath));

                        if (dbcon?.liquorappsconnectionstring != null &&
                            dbcon.liquorappsconnectionstring.Count > 0)
                        {
                            //  connection string  and donot use [0] for this project 
                            constr = dbcon.liquorappsconnectionstring[1]; // [1] for live db 

                           Console.WriteLine(new SqlConnectionStringBuilder(constr).IntegratedSecurity ? "localdb" : "live db");
                        }
                    }
                    catch
                    {
                        // Ignore and handle if constr is still null
                    }
                }

            }

                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = StoredProcedure;
                        cmd.CommandTimeout = 3600;
                        foreach (SqlParameter par in sqlParams)
                        {
                            cmd.Parameters.Add(par);
                        }
                        using (SqlDataAdapter da = new SqlDataAdapter())
                        {
                            da.SelectCommand = cmd;
                            da.Fill(dtResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtResult;
        }
    }
}
