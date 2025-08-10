using log4net;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace KEMicroservices.Database
{
    public class sql_transaction
    {
        static ILog log = LogManager.GetLogger(typeof(sql_transaction));
        public SqlConnection MYConnection;
        public SqlDataAdapter MYAdapter;
        public DataSet MYDataSet;
        public SqlCommand MYcommand;

        #region CONSTRUCTOR()
        
        public sql_transaction(string conn)
        {
            try
            {
                string ConnectionString = conn;
                MYConnection = new SqlConnection(ConnectionString);
                MYAdapter = new SqlDataAdapter("", MYConnection);
                MYcommand = new SqlCommand();
                MYcommand.Connection = MYConnection;
                MYDataSet = new DataSet();
                MYDataSet.Clear();

            }
            catch (Exception exp)
            {
                log.Error("SQL Connection Constructor Error: " + exp.ToString());
            }
        
           
        }
        #endregion

        #region Transaction()
        public int Transaction(string Quer, int flg)
        {
            int flag = flg;
            this.MYConnection.Open();
            this.MYcommand = new SqlCommand(Quer, this.MYConnection);

            //Insert 
            if (flag == 0)
            {
                this.MYAdapter.InsertCommand = this.MYcommand;
                int result = this.MYAdapter.InsertCommand.ExecuteNonQuery();
                MYConnection.Close();
                return result;
            }
            //update
            else if (flag == 1)
            {
                this.MYAdapter.UpdateCommand = this.MYcommand;
                int result = this.MYAdapter.UpdateCommand.ExecuteNonQuery();
                MYConnection.Close();
                return result;
            }
            //delete
            else if (flag == 2)
            {
                this.MYAdapter.DeleteCommand = this.MYcommand;
                int result = this.MYAdapter.DeleteCommand.ExecuteNonQuery();
                MYConnection.Close();
                return result;
            }
            return 0;
        }
        #endregion
        #region CheckIntegrity()
        public bool IntegrityCheck(string query)
        {
            try
            {
                DataTable _Table = new DataTable();
                this.MYConnection.Open();
                this.MYcommand.CommandText = query;
                this.MYAdapter.SelectCommand = this.MYcommand;
                this.MYAdapter.SelectCommand.ExecuteNonQuery();
                int res = this.MYAdapter.Fill(_Table);
                if (res == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception exp)
            {
                log.Error("IntegrityCheck Error: " + exp.ToString());
            }
            finally
            {
                this.MYConnection.Close();
            }
            return false;
        }
        #endregion
        #region serverDATE()
        public string GetServerDate()
        {
            try
            {
                if (this.MYConnection.State != ConnectionState.Open)
                {
                    this.MYConnection.Open();
                }

                this.MYcommand = new SqlCommand("select GetDate()", this.MYConnection);
                this.MYAdapter.SelectCommand = this.MYcommand;
                DateTime obj = (DateTime)this.MYAdapter.SelectCommand.ExecuteScalar();
                return obj.ToString();
            }
            catch (SqlException exp)
            {
                log.Error("GetServerDate Error: " + exp.ToString());
                return "";
            }
            finally
            {
                if (this.MYConnection.State == ConnectionState.Open)
                {
                    this.MYConnection.Close();
                    this.MYAdapter.Dispose();
                }
            }
        }
        #endregion
        #region Display()
        public DataTable Display(string quer)
        {
            DataTable Table = new DataTable();
            try
            {
                this.MYcommand = new SqlCommand(quer, this.MYConnection);
                this.MYAdapter.SelectCommand = this.MYcommand;
                Table = new DataTable();
                this.MYAdapter.Fill(Table);
            }
            catch (Exception ex)
            {
                log.Error("Display Error: " + ex.ToString());
            }
            return Table;
        }
        #endregion
        #region sDisplay()
        public string sDisplay(string quer)
        {
            string result = string.Empty;
            try
            {
                this.MYConnection.Open();
                this.MYcommand = new SqlCommand(quer, this.MYConnection);
                this.MYAdapter.SelectCommand = this.MYcommand;
                DataTable Table = new DataTable();
                this.MYAdapter.Fill(Table);
                this.MYConnection.Close();


                if (Table.Rows.Count > 0)
                {
                    foreach (DataRow row in Table.Rows) // Loop over the rows.
                    {
                        foreach (var item in row.ItemArray) // Loop over the items.
                        {
                            result += item;
                            result += "|";
                        }
                        result = result.Remove(result.Length - 1, 1);
                        result += ";";
                    }
                    if (!string.IsNullOrEmpty(result))
                        result = result.Remove(result.Length - 1, 1);
                }
                else
                {
                    result += "-1";
                }
            }
            catch (Exception ex)
            {
                log.Error("sDisplay Error: " + ex.ToString());
            }
            finally
            {
                this.MYConnection.Close();
                this.MYcommand.Dispose();
                this.MYAdapter.Dispose();
            }
            return result;
        }
        #endregion
        #region getTOTALRECORDS()
        public int max_rec(string query)
        {

            this.MYConnection.Open();
            this.MYcommand = new SqlCommand(query, this.MYConnection);
            this.MYAdapter.SelectCommand = this.MYcommand;
            DataTable table = new DataTable();
            int a = this.MYAdapter.Fill(table);
            this.MYConnection.Close();
            return a;

        }
        #endregion
        #region getCurrentUser()
        public int ActiveUser(string userName)
        {
            try
            {
                //returns ID of the Active User
                string getID = "select UserID from UserTable where UserName='" + userName + "'";
                this.MYConnection.Open();
                this.MYcommand = new SqlCommand(getID, this.MYConnection);
                this.MYAdapter.SelectCommand = this.MYcommand;
                DataTable Table = new DataTable();
                this.MYAdapter.Fill(Table);
                this.MYConnection.Close();
                int ID = Convert.ToInt32(Table.Rows[0][0].ToString());
                return ID;
            }
            catch (Exception exp)
            {
                log.Error("ActiveUser Error: " + exp.ToString());
            }
            finally
            {
                MYConnection.Close();
            }
            return 0;
        }
        #endregion
        #region SqlDataReader()
        public SqlDataReader Reader(string quer)
        {
            this.MYConnection.Open();
            this.MYcommand = new SqlCommand(quer, this.MYConnection);
            this.MYAdapter.SelectCommand = this.MYcommand;
            SqlDataReader myReader = this.MYAdapter.SelectCommand.ExecuteReader();
            //this.ERPConnection.Close();
            return myReader;
        }
        #endregion

        public void Dispose()
        {
            try
            {
                this.MYConnection.Close();
                this.MYcommand.Dispose();
                this.MYAdapter.Dispose();
            }
            catch (Exception exp)
            {
                log.Error("Dispose Error: " + exp.ToString());
            }
        }
    }
}
