using APUPrintingServiceApplication.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace APUPrintingServiceApplication.Data
{
    internal class DBManager
    {
        private readonly string _connectionString;
        public DBManager()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["APUSystemDB"].ConnectionString;
        }

        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }

        public User AuthenticateUser(string username, string password, string role)
        {
            User authenticatedUser = null;

            string commandText = @"
            SELECT *
            FROM Users
            WHERE Username = @Username AND Password = @Password AND Role = @Role";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {

                _ = command.Parameters.AddWithValue("@Username", username);
                _ = command.Parameters.AddWithValue("@Password", password);
                _ = command.Parameters.AddWithValue("@Role", role);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        authenticatedUser = new User
                        {

                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),

                        };
                    }
                }
            }

            return authenticatedUser;
        }

        public DataTable GetAllRequests()
        {
            string commandText = @"
                SELECT Requests.*, Transactions.PaymentStatus
                FROM Requests
                LEFT JOIN Transactions ON Requests.RequestId = Transactions.RequestId";

            using (SqlCommand command = new SqlCommand(commandText))
            {
                using (SqlConnection connection = OpenConnection())
                {
                    command.Connection = connection;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable result = new DataTable();
                        _ = adapter.Fill(result);
                        return result;
                    }
                }
            }
        }

        public int AssignRequestToWorker(int requestId, string workerUsername)
        {
            string commandText = "INSERT INTO RequestAssignments (RequestId, WorkerId, AssignmentDate) VALUES (@RequestId, @WorkerId, GETDATE())";
            using (SqlCommand command = new SqlCommand(commandText))
            {
                _ = command.Parameters.AddWithValue("@RequestId", requestId);
                _ = command.Parameters.AddWithValue("@WorkerId", workerUsername);
                int affectedRows = 0;
                using (SqlConnection connection = OpenConnection())
                {
                    command.Connection = connection;
                    affectedRows = command.ExecuteNonQuery();
                }
                if (affectedRows > 0)
                {
                    _ = UpdateRequestStatus(requestId, "InProgress");
                }

                return affectedRows;
            }

        }

        public int UpdateRequestStatus(int requestId, string newStatus)
        {
            string commandText;

            if (newStatus == "Completed")
            {
                commandText = @"UPDATE Requests 
                        SET Status = @Status, 
                            CompletionDate = GETDATE()
                        WHERE RequestId = @RequestId";
            }
            else
            {
                commandText = @"UPDATE Requests 
                        SET Status = @Status
                        WHERE RequestId = @RequestId";
            }

            using (SqlCommand command = new SqlCommand(commandText))
            {
                command.Parameters.AddWithValue("@Status", newStatus);
                command.Parameters.AddWithValue("@RequestId", requestId);

                int affectedRows = 0;

                using (SqlConnection connection = OpenConnection())
                {
                    command.Connection = connection;
                    affectedRows = command.ExecuteNonQuery();
                }

                return affectedRows;
            }
        }
        /// <summary>
        /// Retrieves all requests from the database.
        /// </summary>
        /// <returns>A DataTable containing all the requests.</returns>

        public List<User> GetAllWorkers()
        {
            List<User> workers = new List<User>();
            string query = "SELECT * FROM Users WHERE Role = 'Worker'";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        User worker = new User
                        {
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),

                        };
                        workers.Add(worker);
                    }
                }
            }
            return workers;
        }
        public DataTable GetCustomerPayments(string username)
        {
            DataTable paymentTable = new DataTable();

            string query = @"SELECT 
                t.TransactionId,
                r.RequestId,
                s.ServiceType,
                r.Quantity,
                r.TotalCost,
                t.PaymentStatus,
                r.RequestDate
            FROM Requests r
            JOIN Services s ON r.ServiceId = s.ServiceId
            JOIN Transactions t ON r.RequestId = t.RequestId
            WHERE r.UserId = @username";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(paymentTable);
                }
            }

            return paymentTable;
        }
        public bool PayTransaction(int transactionId)
        {
            string query = @"UPDATE Transactions 
                     SET PaymentStatus = 'Paid',
                         PaymentDate = GETDATE()
                     WHERE TransactionId = @id";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id", transactionId);
                int rows = command.ExecuteNonQuery();
                return rows > 0;
            }
           
        }
        public int UpdatePaymentStatus(int requestId, string newPaymentStatus)
        {

            // SQL command text to update PaymentStatus and set PaymentDate to the current date
            string commandText = @"
                UPDATE Transactions
                SET PaymentStatus = @PaymentStatus,
                    PaymentDate = GETDATE()
                WHERE RequestId = @RequestId";

            // Using statement for managing the database connection
            using (SqlConnection connection = OpenConnection())
            {
                // Using statement for the SQL command
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    // Adding parameters to avoid SQL injection
                    _ = command.Parameters.AddWithValue("@PaymentStatus", newPaymentStatus);
                    _ = command.Parameters.AddWithValue("@RequestId", requestId);

                    // Executing the command and returning the number of affected rows
                    return command.ExecuteNonQuery();
                }
            }
        }

        public int AddRequest(Request newRequest)
        {
            int requestId = 0;
            string commandText = @"
            INSERT INTO Requests (UserId, ServiceId, Quantity, Urgent, Status, TotalCost, RequestDate, CompletionDate)
            OUTPUT INSERTED.RequestId
            VALUES (@UserId, @ServiceId, @Quantity, @Urgent, @Status, @TotalCost, @RequestDate, @CompletionDate)";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                _ = command.Parameters.AddWithValue("@UserId", newRequest.UserId);
                _ = command.Parameters.AddWithValue("@ServiceId", newRequest.ServiceId);
                _ = command.Parameters.AddWithValue("@Quantity", newRequest.Quantity);
                _ = command.Parameters.AddWithValue("@Urgent", newRequest.Urgent);
                _ = command.Parameters.AddWithValue("@Status", "New"); // Status is always "New" when creating a request
                _ = command.Parameters.AddWithValue("@TotalCost", newRequest.TotalCost);
                _ = command.Parameters.AddWithValue("@RequestDate", newRequest.RequestDate);
                _ = command.Parameters.AddWithValue("@CompletionDate", DBNull.Value); // CompletionDate is null when creating a request

                requestId = (int)command.ExecuteScalar();
            }

            return requestId;
        }

        public bool AddTransaction(Transaction newTransaction)
        {
            string commandText = @"
            INSERT INTO Transactions (RequestId, PaymentStatus, PaymentDate)
            VALUES (@RequestId, @PaymentStatus, @PaymentDate)";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                _ = command.Parameters.AddWithValue("@RequestId", newTransaction.RequestId);
                _ = command.Parameters.AddWithValue("@PaymentStatus", newTransaction.PaymentStatus ?? "Pending"); // Default to "Pending" if not set
                _ = command.Parameters.AddWithValue("@PaymentDate", (object)newTransaction.PaymentDate ?? DBNull.Value); // NULL if PaymentDate is not set

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public DataTable GetAllServices()
        {
            DataTable servicesTable = new DataTable();

            string query = "SELECT * FROM Services";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                // Fill the DataTable with the results of the query
                _ = adapter.Fill(servicesTable);
            }

            return servicesTable;
        }

        public DataTable GetUserRequests(string username)
        {
            DataTable requestsTable = new DataTable();

            string commandText = @"
            SELECT S.ServiceType, R.Quantity, R.Urgent, R.Status, R.TotalCost, R.RequestDate, R.CompletionDate
            FROM Requests R
            INNER JOIN Services S ON R.ServiceId = S.ServiceId
            WHERE R.UserId = @UserId";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                _ = command.Parameters.AddWithValue("@UserId", username);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    _ = adapter.Fill(requestsTable);
                }
            }

            return requestsTable;
        }

        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        /// <param name="newUser">The User object containing information about the new user.</param>
        /// <returns>A boolean value indicating whether the operation was successful.</returns>

        public bool AddUser(User newUser)
        {
            // Define the SQL command to insert a new user
            string commandText = @"
            INSERT INTO Users (Username, Password, Role, Email, ContactNumber)
            VALUES (@Username, @Password, @Role, @Email, @ContactNumber)";

            using (SqlConnection connection = OpenConnection())
            {
                // Create a SQL command object to run the query
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    // Add parameters to the command to prevent SQL injection
                    _ = command.Parameters.AddWithValue("@Username", newUser.Username);
                    _ = command.Parameters.AddWithValue("@Password", newUser.Password);
                    _ = command.Parameters.AddWithValue("@Role", newUser.Role);
                    _ = command.Parameters.AddWithValue("@Email", newUser.Email ?? (object)DBNull.Value); // Use DBNull for null values
                    _ = command.Parameters.AddWithValue("@ContactNumber", newUser.ContactNumber ?? (object)DBNull.Value);

                    // Execute the command and check the number of affected rows
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// Retrieves the total income earned for each service between the specified start and end dates.
        /// </summary>
        /// <param name="startDate">The start date for the income calculation.</param>
        /// <param name="endDate">The end date for the income calculation.</param>
        /// <returns>A DataTable containing the total income for each service.</returns>
        public DataTable GetTotalIncomeByService(DateTime startDate, DateTime endDate)
        {
            DataTable incomeTable = new DataTable();

            // Define the SQL command to calculate total income per service
            string commandText = @"
            SELECT 
    S.ServiceType, 
    SUM(R.TotalCost) AS TotalIncome
FROM Requests R
JOIN Services S ON R.ServiceId = S.ServiceId
JOIN Transactions T ON R.RequestId = T.RequestId
WHERE 
    R.RequestDate >= @StartDate 
    AND R.RequestDate <= @EndDate
    AND T.PaymentStatus = 'Paid'
GROUP BY S.ServiceType";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                // Add parameters to the command to prevent SQL injection
                _ = command.Parameters.AddWithValue("@StartDate", startDate);
                _ = command.Parameters.AddWithValue("@EndDate", endDate);

                // Use SqlDataAdapter to execute the query and fill the DataTable
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    _ = adapter.Fill(incomeTable);
                }
            }

            return incomeTable;
        }

        public DataTable GenerateMonthlyRequestReport(DateTime startDate, DateTime endDate)
        {
            DataTable reportTable = new DataTable();

            string commandText = @"
        SELECT *
        FROM Requests
        WHERE RequestDate >= @StartDate AND RequestDate <= @EndDate";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                _ = command.Parameters.AddWithValue("@StartDate", startDate);
                _ = command.Parameters.AddWithValue("@EndDate", endDate);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    _ = adapter.Fill(reportTable);
                }
            }

            return reportTable;
        }

        /// <summary>
        /// Updates the status of a request to "Completed".
        /// </summary>
        /// <param name="requestId">The ID of the request to update.</param>
        /// <returns>A boolean value indicating whether the operation was successful.</returns>
        public bool CompleteRequest(int requestId)
        {
            // Define the SQL command to update the request status
            string commandText = @"
            UPDATE Requests
            SET Status = 'Completed', CompletionDate = @CompletionDate
            WHERE RequestId = @RequestId";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                // Set the command parameters
                _ = command.Parameters.AddWithValue("@RequestId", requestId);
                _ = command.Parameters.AddWithValue("@CompletionDate", DateTime.Now); // Set the completion date to now

                // Execute the command and check if the number of affected rows is one
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected == 1;
            }
        }

        internal DataTable GetWorkerRequests(string workerId)
        {
            DataTable requestsTable = new DataTable();

            string commandText = @"
            SELECT R.RequestId, S.ServiceType, R.Quantity, R.Urgent, R.Status, R.RequestDate, R.CompletionDate
            FROM Requests R
            INNER JOIN Services S ON R.ServiceId = S.ServiceId
            INNER JOIN RequestAssignments RA ON R.RequestId = RA.RequestId
            WHERE RA.WorkerId = @workerId";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(commandText, connection))
            {
                _ = command.Parameters.AddWithValue("@WorkerId", workerId);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    _ = adapter.Fill(requestsTable);
                }
            }

            return requestsTable;

        }
    }
}
