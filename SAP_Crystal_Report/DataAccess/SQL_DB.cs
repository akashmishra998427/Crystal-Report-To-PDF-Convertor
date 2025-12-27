using Sap.Data.Hana;
using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace SAP_Crystal_Report.DataAccess
{
    public class SQL_DB
    {

        /// <summary>
        /// Executes SAP HANA query with dynamic database name replacement
        /// Replaces **DB** placeholder with actual SAP database name from configuration
        /// Includes comprehensive error handling for various database exception types
        /// </summary>
        /// <param name="sapQuery">SAP HANA query with **DB** placeholder for database name</param>
        /// <returns>DataTable containing query results, empty table on error</returns>

        string Conn = ConfigurationManager.ConnectionStrings["HanaConnection"].ConnectionString;
        string SapDB = ConfigurationManager.AppSettings["SapDB"];

        public DataTable SapExecuteQryDataTable(string sapQuery)
        {
            DataTable dt = new DataTable();

            try
            {
 
                string finalQuery = sapQuery.Replace("**DB**", SapDB);
                using (HanaConnection conn = new HanaConnection(Conn))
                {
                    conn.Open();
                    using (HanaCommand cmd = new HanaCommand(finalQuery, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        using (HanaDataAdapter adapter = new HanaDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                return dt;
            }
            catch (HanaException hanaEx)
            {
                string errorMsg = $"SAP HANA Database Error: {hanaEx.Message} | Error Code: {hanaEx.ErrorCode}";
            
                return dt;
            }
            catch (SqlException sqlEx)
            {
                string errorMsg = $"SQL Database Error: {sqlEx.Message} | Error Number: {sqlEx.Number} | Severity: {sqlEx.Class}";
               
                return dt;
            }
            catch (InvalidOperationException invOpEx)
            {
                string errorMsg = $"Database Operation Error: {invOpEx.Message}";
                 return dt;
            }
            catch (TimeoutException timeoutEx)
            {
                string errorMsg = $"Database Timeout Error: {timeoutEx.Message}";
                 return dt;
            }
            catch (Exception ex)
            {
                string errorMsg = $"General Error in SapExecuteQryDataTable: {ex.Message} | Inner Exception: {ex.InnerException?.Message}";
                 return dt;
            }
        }

        /// <summary>
        /// Executes SAP HANA stored procedure and returns results as DataTable
        /// Uses SAP HANA connection with SQL parameters (legacy compatibility)
        /// </summary>
        /// <param name="parameters">List of SQL parameters</param>
        /// <param name="procedure">SAP HANA stored procedure name</param>
        /// <returns>DataTable containing procedure results</returns>

        public DataTable SapExecuteProcDataTable(List<SqlParameter> parameters, string procedure)
        {
            try
            {
                using (HanaConnection conn = new HanaConnection(Conn))
                using (HanaCommand cmd = new HanaCommand(procedure, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add non-null parameters
                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            if (p.Value != null)
                            {
                                cmd.Parameters.Add(p);
                            }
                        }
                    }

                    HanaDataAdapter adapter = new HanaDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (HanaException Hnex)
            {
                throw new ApplicationException($"Error while executing procedure: {procedure}", Hnex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Unexpected error while executing procedure: {procedure}", ex);
            }
        }

        /// <summary>
        /// Executes SAP HANA stored procedure and returns results as DataSet
        /// Supports multiple result sets from SAP HANA procedures
        /// </summary>
        /// <param name="parameters">List of SQL parameters</param>
        /// <param name="procedure">SAP HANA stored procedure name</param>
        /// <returns>DataSet containing multiple result tables</returns>
         
        public DataSet SapExecuteProcDataset(Dictionary<string, object> parameters,string procedure)
        {
            try
            {
                string FinalQuey =  procedure.Replace("**DB**", SapDB);
                using (HanaConnection conn = new HanaConnection(Conn))
                using (HanaCommand cmd = new HanaCommand(procedure, conn))
                {
                    cmd.CommandText = FinalQuey;

                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            cmd.Parameters.AddWithValue(p.Key, p.Value);
                        }
                    }

                    HanaDataAdapter adapter = new HanaDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    conn.Open();
                    adapter.Fill(ds);

                    return ds;
                }
            }
            catch (HanaException ex)
            {
                throw new ApplicationException( $"SAP HANA error while executing procedure: {procedure}", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException( $"Unexpected error while executing procedure: {procedure}", ex);
            }
        }

    }
}