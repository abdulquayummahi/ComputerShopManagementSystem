using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuantumBitsComputerShopManagementSystem
{
    /// <summary>
    /// Runs SQL commands. User input is always sent as parameters, never joined into the SQL text.
    /// </summary>
    internal class DataAccess
    {
        private SqlConnection transactionConnection;
        private SqlTransaction transaction;

        private static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["ShopDb"];
                if (settings == null)
                {
                    throw new InvalidOperationException("The \"ShopDb\" connection string is missing from connectionStrings.config.");
                }
                return settings.ConnectionString;
            }
        }

        public DataSet ExecuteQuery(string sql, params (string Name, object Value)[] parameters)
        {
            return Run(sql, parameters, command =>
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    return ds;
                }
            });
        }

        public DataTable ExecuteQueryTable(string sql, params (string Name, object Value)[] parameters)
        {
            return ExecuteQuery(sql, parameters).Tables[0];
        }

        public int ExecuteDMLQuery(string sql, params (string Name, object Value)[] parameters)
        {
            return Run(sql, parameters, command => command.ExecuteNonQuery());
        }

        /// <summary>Saves every change made inside <paramref name="work"/>, or none of them if it fails.</summary>
        public void RunInTransaction(Action work)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlTransaction newTransaction = connection.BeginTransaction())
                {
                    this.transactionConnection = connection;
                    this.transaction = newTransaction;
                    try
                    {
                        work();
                        newTransaction.Commit(); // If this is not reached, everything is undone.
                    }
                    finally
                    {
                        this.transaction = null;
                        this.transactionConnection = null;
                    }
                }
            }
        }

        private T Run<T>(string sql, (string Name, object Value)[] parameters, Func<SqlCommand, T> execute)
        {
            if (this.transaction != null)
            {
                using (SqlCommand command = new SqlCommand(sql, this.transactionConnection, this.transaction))
                {
                    AddParameters(command, parameters);
                    return execute(command);
                }
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return execute(command);
            }
        }

        private static void AddParameters(SqlCommand command, (string Name, object Value)[] parameters)
        {
            foreach ((string name, object value) in parameters)
            {
                command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
        }
    }
}
