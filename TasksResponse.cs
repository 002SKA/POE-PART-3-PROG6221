using System;
using System.Collections.Generic;
using System.Data.SqlClient;



namespace POE_PART_2
{
    public class TasksResponse
    {
        public readonly string connection =
    @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=mockTaskdb;Integrated Security=True";

        public void AddTask(string title, string username, string decription, DateTime? reminderDate)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = @"INSERT INTO TASKs(Title, Description,ReminderDate, Username)
                                  VALUES(@Title, @Description, @ReminderDate, @Username)";  

                SqlCommand cmd =  new SqlCommand(query, conn); //cmd alllows to run the commands 

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Description", decription);  

                if(reminderDate == null)
                {
                    cmd.Parameters.AddWithValue("@ReminderDate",DBNull.Value);
                }
                else
                {

                    cmd.Parameters.AddWithValue("@ReminderDate",
                        reminderDate ?? (object)DBNull.Value);
                }
                cmd.ExecuteNonQuery();
            }
        }

        public List<CyberTask> GetTasks(string username)
        {

            List<CyberTask> tasks = new List<CyberTask>();

             using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                string query = "SELECT TaskId, Title, Description, ReminderDate,IsCompleted FROM Tasks WHERE Username = @Username";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Username", username);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new CyberTask
                    {
                        TaskId = Convert.ToInt32(reader["TaskId"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),

                        ReminderDate =
                        reader["ReminderDate"] == DBNull.Value
                         ? (DateTime?)null
        :               Convert.ToDateTime(reader["ReminderDate"])

                    });

                }

            }

            return tasks;
        }

        public void CompleteTask(int taskId)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query =
                    @"UPDATE Tasks
                      SET IsCompleted  = 1
                      WHERE TaskId = @TaskId";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@TaskId", taskId);

                cmd.ExecuteNonQuery();

            }
        }

        public void DeleteTask(int taskId)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = "DELETE FROM Tasks WHERE TaskId = @TaskId";

                SqlCommand command = new SqlCommand(query, conn);

                command.Parameters.AddWithValue("@TaskId", taskId);
                command.ExecuteNonQuery();
            }
        }
    } 
}