using System;
using System.Data;
using System.Data.SqlClient;

using System.Configuration;

namespace GRDrugHouse.DB
{
    public class DBConnector
    {
        SqlCommand cmd;
        SqlDataAdapter da;

        private string _connectionString;
        private SqlConnection _sqlConnection;
        private SqlTransaction _sqlTransaction;
        private SqlCommand _sqlCommand;


        public void BeginTransaction()
        {
            _sqlTransaction = _sqlConnection.BeginTransaction();

        }

        public void Commit()
        {
            _sqlTransaction.Commit();
            _sqlTransaction = null;
            CloseConnection();
        }

        public void Rollback()
        {
            _sqlTransaction.Rollback();
            _sqlTransaction = null;
            CloseConnection();
        }

        public DBConnector(string ConnectionString)
        {
            _connectionString = ConnectionString;
            _sqlConnection = new SqlConnection(_connectionString);
            //_sqlConnection.Open();
        }

        public DBConnector()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["dbConfig"].ConnectionString;
            _sqlConnection = new SqlConnection(_connectionString);
            
        }
        public SqlParameter MakeInParams(string paramName, SqlDbType paramType, int size, object obj)
        {
            return MakeParameter(paramName, paramType, size, ParameterDirection.Input, obj);
        }

        public SqlParameter MakeOutParams(string paramName, SqlDbType paramType, int size)
        {
            return MakeParameter(paramName, paramType, size, ParameterDirection.Output, null);
        }

        private SqlParameter MakeParameter(string paramName, SqlDbType paramType, int size, ParameterDirection paramDirection, object obj)
        {
            SqlParameter sqlParam = null;
            if (size > 0)
            {
                sqlParam = new SqlParameter(paramName, paramType, size);
            }
            else
            {
                sqlParam = new SqlParameter(paramName, paramType);
            }
            sqlParam.Direction = paramDirection;
            if (!(sqlParam.Direction == paramDirection & obj == null))
            {
                sqlParam.Value = obj;
            }
            return sqlParam;
        }

        private void CloseConnection()
        {
            if (_sqlTransaction == null)
            {
                if (_sqlCommand != null)
                {
                    _sqlCommand.Dispose();
                    _sqlCommand.Connection.Close();

                }

            }
        }

        private SqlCommand GetCommand()
        {

            if (_sqlCommand == null || _sqlCommand != null)
            {
                _sqlCommand = new SqlCommand();
            }
            _sqlCommand.Connection = _sqlConnection;
            if (_sqlTransaction != null)
            {
                _sqlCommand.Transaction = _sqlTransaction;
            }
            _sqlCommand.CommandTimeout = 500;
            return _sqlCommand;
        }

        public DataTable ExecuteSql(string SqlStatement)
        {
            SqlCommand sqlCommand = GetCommand();
            sqlCommand.CommandType = System.Data.CommandType.Text;
            sqlCommand.CommandText = SqlStatement;

            SqlDataAdapter dtAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            dtAdapter.Fill(dataTable);

            CloseConnection();
            return dataTable;
        }

        public DataTable ExecuteSqlSet(string SqlStatement)
        {
            SqlCommand sqlCommand = GetCommand();
            sqlCommand.CommandType = System.Data.CommandType.Text;
            sqlCommand.CommandText = SqlStatement;

            SqlDataAdapter dtAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            dtAdapter.Fill(dataTable);

            CloseConnection();
            return dataTable;
        }

        public DataTable ExecuteStoredProcedure(string ProcedureName, SqlParameter[] @params)
        {
            SqlCommand sqlCommand = GetCommand();
            sqlCommand.CommandText = ProcedureName;
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

            foreach (SqlParameter param in @params)
            {
                sqlCommand.Parameters.Add(param);
            }

            SqlDataAdapter dtAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dtObject = new DataTable();
            dtAdapter.Fill(dtObject);

            CloseConnection();

            return dtObject;

        }

        public DataSet ExecuteDataSetStoredProcedure(string ProcedureName, SqlParameter[] @params)
        {

            SqlCommand sqlCommand = GetCommand();
            sqlCommand.CommandText = ProcedureName;
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

            foreach (SqlParameter param in @params)
            {
                sqlCommand.Parameters.Add(param);
            }

            SqlDataAdapter dtAdapter = new SqlDataAdapter(sqlCommand);
            DataSet dtObject = new DataSet();
            dtAdapter.Fill(dtObject);

            CloseConnection();

            return dtObject;
        }



        public int ExecuteInsertQuery(String ProcedureName, SqlParameter[] @params)
        {
            try
            {
                int rowsaffected = 0;

                SqlCommand sqlCommand = GetCommand();
                sqlCommand.Connection = openConnection();
                sqlCommand.CommandText = ProcedureName;
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (SqlParameter param in @params)
                {
                    sqlCommand.Parameters.Add(param);
                }

                SqlDataAdapter dtAdapter = new SqlDataAdapter();
                dtAdapter.InsertCommand = sqlCommand;

                //rowsaffected = Convert.ToInt32(sqlCommand.ExecuteScalar());
                rowsaffected = sqlCommand.ExecuteNonQuery();
                // CloseConnection();

                return rowsaffected;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CloseConnection();
            }
        }

        public string strExecuteInsertQuery(String ProcedureName, SqlParameter[] @params)
        {
            try
            {
                string rowsaffected = "FAILED";

                SqlCommand sqlCommand = GetCommand();
                sqlCommand.Connection = openConnection();
                sqlCommand.CommandText = ProcedureName;
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (SqlParameter param in @params)
                {
                    sqlCommand.Parameters.Add(param);
                }

                SqlDataAdapter dtAdapter = new SqlDataAdapter();
                dtAdapter.InsertCommand = sqlCommand;

                rowsaffected = sqlCommand.ExecuteScalar().ToString();
                return rowsaffected;
            }
            catch (SqlException e)
            {
                throw e;
            }
            finally
            {
                CloseConnection();
            }
        }

        private SqlConnection openConnection()
        {
            if (_sqlConnection.State == ConnectionState.Closed || _sqlConnection.State == ConnectionState.Broken)
            {
                _sqlConnection.Open();
            }
            return _sqlConnection;
        }

        public int ExecuteNonQuery(String ProcedureName, SqlParameter[] @params)
        {
            try
            {
                int rowsaffected = 0;

                SqlCommand sqlCommand = new SqlCommand();
                sqlCommand.Connection = openConnection();
                sqlCommand.CommandText = ProcedureName;
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (SqlParameter param in @params)
                {
                    sqlCommand.Parameters.Add(param);
                }

                SqlDataAdapter dtAdapter = new SqlDataAdapter();
                dtAdapter.InsertCommand = sqlCommand;

                rowsaffected = sqlCommand.ExecuteNonQuery();
                // CloseConnection();

                return rowsaffected;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CloseConnection();
            }
        }


        public int ExecuteUpdateQuery(String ProcedureName, SqlParameter[] @params)
        {
            int rowsaffected;

            SqlCommand sqlCommand = GetCommand();
            sqlCommand.Connection = openConnection();
            sqlCommand.CommandText = ProcedureName;
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

            foreach (SqlParameter param in @params)
            {
                sqlCommand.Parameters.Add(param);
            }

            SqlDataAdapter dtAdapter = new SqlDataAdapter();
            dtAdapter.UpdateCommand = sqlCommand;


            rowsaffected = sqlCommand.ExecuteNonQuery();

            CloseConnection();

            return rowsaffected;
            
        }
        //old pattern to fetch with direct query

        public static SqlConnection connect()
        {
            string connection = ConfigurationManager.ConnectionStrings["dbconfig"].ConnectionString;
            SqlConnection con = new SqlConnection(connection);
            if (con.State == ConnectionState.Open)
            {
                con.Close();

            }
            else
            {
                con.Open();
            }


            return con;

        }

    }
}
