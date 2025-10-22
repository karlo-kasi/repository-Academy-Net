using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;
using StartAcademy8.DataModels;
using System.Data;

namespace StartAcademy8.BLogic
{
    internal class SqlDbHandler
    {
        private readonly SqlConnection _connetion = new();
        private readonly SqlCommand _command = new();
        public bool IsDbConnected = false;
        List<Employee> employees = [];

        public SqlDbHandler(string cnnString)
        {
            try
            {
                _connetion = new SqlConnection(cnnString);
                _connetion.Open();
                IsDbConnected = true;

            }
            catch (Exception ex)
            {
                throw new Exception($"Errore connessione DB: {ex.Message}");
            }
            finally
            {
                _connetion.Close();
            }
        }

        public void GetEmployeeByID(string enrollment)
        {
            try
            {
                // _command.CommandText = "SELECT * FROM Employees" + 
                //                "FROM Employee INNER JOIN " +
                //                "WorkDays ON Employees.Enrollment = WorkDays.Enrollment";
                _command.CommandText = $"SELECT * FROM Employee WHERE Enrollment = @Enrollment";
                _command.Parameters.AddWithValue("@Enrollment", enrollment);

                _command.Connection = _connetion;

                if (_connetion.State == System.Data.ConnectionState.Closed)
                    _connetion.Open();

                SqlDataReader reader = _command.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"Matricola: {reader.GetSqlString(0)}");
                    Console.WriteLine($"Nominativo: {reader["FullName"]}");
                    Console.WriteLine("---------------------------------------------");
                    employees.Add(new Employee()
                    {
                        Enrollment = reader["Enrollment"].ToString(),
                        FullName = reader["FullName"].ToString(),
                    });
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore esecuzione comando SQL: {ex.Message}");
            }
            finally
            {
                _connetion.Close();
            }
        }

        public int GetTotalEmployees()
        {
            int totalEmployees = 0;
            try
            {
                _command.CommandText = "SELECT COUNT(*) AS TotalEmployees FROM Employee";
                _command.Connection = _connetion;


                if (_connetion.State == System.Data.ConnectionState.Closed)
                    _connetion.Open();

                totalEmployees = Convert.ToInt16(_command.ExecuteScalar());

            }
            catch (Exception ex)
            {
                throw new Exception($"Errore esecuzione comando SQL: {ex.Message}");
            }
            finally
            {
                _connetion.Close();
            }

            return totalEmployees;
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> employees = [];

            try
            {
                string query = "SELECT * FROM Employee AS A LEFT JOIN WorkDay AS W ON A.Enrollment = W.Enrollment";
                _command.CommandText = query;
                _command.Connection = _connetion;

                if (_connetion.State == ConnectionState.Closed)
                    _connetion.Open();

                Employee currentEmployee = null;
                string lastEnrollment = string.Empty;

                SqlDataReader reader = _command.ExecuteReader();
                while (reader.Read())
                {
                    string enrollment = reader["Enrollment"].ToString();

                    // Se cambia dipendente, crea un nuovo oggetto Employee
                    if (enrollment != lastEnrollment)
                    {
                        currentEmployee = new Employee
                        {
                            Enrollment = enrollment,
                            FullName = reader["FullName"].ToString(),
                            Role = reader["Role"].ToString(),
                            Department = reader["Department"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                            Address = reader["Address"].ToString(),
                            City = reader["City"].ToString(),
                            Province = reader["Province"].ToString(),
                            Cap = reader["Cap"].ToString(),
                            Phone = reader["Phone"].ToString()
                        };
                        employees.Add(currentEmployee);
                        lastEnrollment = enrollment;
                    }

                    // Aggiunge le giornate di lavoro se presenti
                    if (reader["ActivityDate"] != DBNull.Value)
                    {
                        var workDay = new WorkDay
                        {
                            ID = Convert.ToInt32(reader["ID"]),
                            ActivityDate = Convert.ToDateTime(reader["ActivityDate"]),
                            JobType = reader["JobType"]?.ToString(),
                            TotalHours = Convert.ToInt32(reader["TotalHours"]),
                            Enrollment = enrollment
                        };
                        currentEmployee.WorkDays.Add(workDay);
                    }
                }

                reader.Close();

                foreach (var emp in employees) 
                {
                    Console.WriteLine("");
                    Console.WriteLine($"Nome dipendente {emp.FullName}");
                    Console.WriteLine($"Matricola: {emp.Enrollment} | Ruolo: {emp.Role}");
                    Console.WriteLine($"Dipartimento: {emp.Department}");
                    if (emp.WorkDays.Count <= 0)
                    {
                        Console.WriteLine("Nessuna giornata lavorativa registrata");
                    }
                    else
                    {
                        foreach (var wd in emp.WorkDays)
                        {
                            Console.WriteLine($"-- Giornata lavorativa del {wd.ActivityDate.ToShortDateString()} - Tipo lavoro: {wd.JobType} - Ore totali: {wd.TotalHours}");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel caricamento dipendenti: {ex.Message}");
            }
            finally
            {
                _connetion.Close();
            }

            return employees;

        }

        public bool spInsertEmployee(Employee emp)
        {
            bool isInserted = false;
            try
            {
                using (SqlConnection connection = _connetion) // Use the existing connection
                {
                    connection.Open();
                    _command.CommandText = "SpCrudManager"; // Name of the stored procedure
                    _command.Connection = connection; // Assign the connection to the command
                    _command.CommandType = CommandType.StoredProcedure; // Specify that it's a stored procedure
                    // Input parameters
                    _command.Parameters.AddWithValue("@Enrollment", emp.Enrollment);
                    _command.Parameters.AddWithValue("@FullName", emp.FullName);
                    _command.Parameters.AddWithValue("@Role", emp.Role);
                    _command.Parameters.AddWithValue("@Department", emp.Department);

                    _command.ExecuteNonQuery(); // Execute the stored procedure
                    
                }

                isInserted = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ATTENZIONE: Errore imprevisto: {ex.StackTrace}");

            }
            return isInserted;
        }

        public string GetEmployeeDepartmentByEnrollment(string enrollment)
        {
            string dpt = string.Empty;

            try
            {
                using (SqlConnection connection = _connetion) // Use the existing connection
                {
                    connection.Open();
                    _command.CommandText = "SpCrudManager"; // Name of the stored procedure
                    _command.Connection = connection; // Assign the connection to the command
                    _command.CommandType = CommandType.StoredProcedure; // Specify that it's a stored procedure

                    // Input parameter
                    _command.Parameters.AddWithValue("@Enrollment", enrollment); 

                    // Output parameter
                    _command.Parameters.Add(
                        new SqlParameter("@Department",
                        SqlDbType.VarChar, 50)).Direction =
                        ParameterDirection.Output;

                    _command.ExecuteNonQuery(); // Execute the stored procedure
                    dpt = _command.Parameters["@Department"].Value.ToString(); // Retrieve the output parameter value
                }

                Console.WriteLine($"Reparto del dipendente con matricola numero: {enrollment} e {dpt}");
            }
            catch (Exception ex)
            {
                throw;
            }

            return dpt;
        }

        public void spDelete(string enrollment)
        {
            try
            {

                // Apri la connessione se chiusa
                if (_connetion.State == ConnectionState.Closed)
                    _connetion.Open();

                // Pulisci eventuali parametri precedenti
                _command.Parameters.Clear();
                _command.CommandText = "DeleteEmployee";
                _command.Connection = _connetion;
                _command.CommandType = CommandType.StoredProcedure;

                _command.Parameters.AddWithValue("@Enrollment", enrollment);

                // Esecuzione della SP e lettura del valore di ritorno
                var returnValue = (int)_command.ExecuteScalar();

                if (returnValue == 1)
                    Console.WriteLine($"✅ Dipendente {enrollment} eliminato correttamente.");
                else if (returnValue == 0)
                    Console.WriteLine($"⚠️ Nessun dipendente trovato con matricola {enrollment}.");
                else
                    Console.WriteLine("❌ Errore imprevisto durante l'eliminazione.");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ATTENZIONE: Errore imprevisto: {ex.Message}");
            }
            finally
            {
                if (_connetion.State == ConnectionState.Open)
                    _connetion.Close();
            }
        }
    }
}