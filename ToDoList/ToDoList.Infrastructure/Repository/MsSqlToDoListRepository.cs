using System.Data;
using Microsoft.Data.SqlClient;
using ToDoList.Domain;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ToDoList.Infrastructure.Repository
{
    public class MsSqlToDoListRepository : IToDoListRepository
    {
        private readonly string connectionString;

        public MsSqlToDoListRepository(string cs)
        {
            connectionString = cs;
        }
        public bool Create(ToDoTask task)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            var insertCommand = connection.CreateCommand();

            insertCommand.CommandText =
            "INSERT INTO tasks (nazwa, priority) VALUES (@nazwa, @priority); ";

            insertCommand.Parameters.AddWithValue("@nazwa", task.Title);

            object priorityDbValue = task.Priority.HasValue
        ? task.Priority.Value.ToString()
        : DBNull.Value;

            insertCommand.Parameters.Add("@priority", SqlDbType.VarChar, 50).Value = priorityDbValue;
       

            insertCommand.ExecuteNonQuery();

            return true;
        }

        public bool Delete(int id)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM tasks WHERE id = @ID;";
            cmd.Parameters.AddWithValue("@ID", id);

            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public bool DeleteAllTasks()
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();


            var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM tasks;";
            int rowsAffected = cmd.ExecuteNonQuery();



            return rowsAffected > 0;
        }

        public List<ToDoTask> Get()
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmd = connection.CreateCommand();
            string query =
    """
    SELECT id, nazwa, isCompleted,  priority
    FROM tasks;
    """;



            cmd.CommandText = query;
            using SqlDataReader reader = cmd.ExecuteReader();
            List<ToDoTask> tasks = new List<ToDoTask>();

            int isCompletedOrdinal = reader.GetOrdinal("isCompleted");
            int priorityOrdinal = reader.GetOrdinal("priority");

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nazwa = reader.GetString(1);
                bool isCompleted = !reader.IsDBNull(isCompletedOrdinal) && reader.GetBoolean(isCompletedOrdinal);

                string? priorityRaw = reader.IsDBNull(priorityOrdinal) ? null : reader.GetString(priorityOrdinal);
                Priority? priority = null; 

                if (!string.IsNullOrWhiteSpace(priorityRaw) &&
                    Enum.TryParse<Priority>(priorityRaw.Trim(), ignoreCase: true, out Priority parsedPriority))
                {
                    priority = parsedPriority;
                }

                var task = new ToDoTask(id, nazwa, isCompleted, priority);
                tasks.Add(task);
            }

            return tasks;
        }
        public ToDoTask? GetById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            SELECT id, nazwa, isCompleted, priority
            FROM tasks
            WHERE id = @IDENTYFIKATOR;
        """;

            cmd.Parameters.AddWithValue("@IDENTYFIKATOR", id);

            using SqlDataReader reader = cmd.ExecuteReader();

            ToDoTask? task = null;


            while (reader.Read())
            {
                int idOrdinal = reader.GetOrdinal("id");
                int nazwaOrdinal = reader.GetOrdinal("nazwa");
                int isCompletedOrdinal = reader.GetOrdinal("isCompleted");
                int priorityOrdinal = reader.GetOrdinal("priority");

                int Id = reader.GetInt32(idOrdinal);
                string nazwa = reader.GetString(nazwaOrdinal);
                bool isCompleted = !reader.IsDBNull(isCompletedOrdinal) && reader.GetBoolean(isCompletedOrdinal);

                string? priorityRaw = reader.IsDBNull(3) ? null : reader.GetString(3);
                Priority? priority = null;

                if (!string.IsNullOrWhiteSpace(priorityRaw) &&
                    Enum.TryParse<Priority>(priorityRaw.Trim(), ignoreCase: true, out Priority parsedPriority))
                {
                    priority = parsedPriority;
                }


                task = new ToDoTask(Id, nazwa, isCompleted, priority);
            }


            return task;
        }

        public List<ToDoTask> Sort(string? sortBy = null)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmd = connection.CreateCommand();
            string query =
            """
            SELECT id, nazwa, isCompleted, priority
            FROM tasks
        """;

            //sortowanie - wybór

            if (sortBy == "alphabetical")
            {
                query += " ORDER BY nazwa ASC;"; //alfabytycznie od A do Z
            }
            else if (sortBy == "completed-first")
            {
                query += " ORDER BY isCompleted DESC;";

            }
            else if (sortBy == "uncompleted-first")
            {
                query += " ORDER BY isCompleted ASC;";

            }
            else
            {
                query += ";"; //domyślnie, bez sortowania
            }

            System.Diagnostics.Debug.WriteLine($"Wykonuję SQL: {query}");

            cmd.CommandText = query;


            using SqlDataReader reader = cmd.ExecuteReader();
            List<ToDoTask> tasks = new List<ToDoTask>();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string nazwa = reader.GetString(1);
                bool isCompleted = reader.GetBoolean(2);
                string? priorityRaw = reader.IsDBNull(3) ? null : reader.GetString(3);
                Priority? priority = null; 

                if (!string.IsNullOrWhiteSpace(priorityRaw) &&
                    Enum.TryParse<Priority>(priorityRaw.Trim(), ignoreCase: true, out Priority parsedPriority))
                {
                    priority = parsedPriority;
                }

                var task = new ToDoTask(id, nazwa, isCompleted, priority);
                tasks.Add(task);
            }

            return tasks;
        }

        public ToDoTask Update(ToDoTask task)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            object priorityDbValue = task.Priority.HasValue
    ? task.Priority.Value.ToString()
    : DBNull.Value;

       
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText =
            """
            UPDATE tasks 
            SET nazwa = @nazwa,
        isCompleted = @isCompleted,
        priority = @priority
            WHERE id = @id;
        """;

            cmd.Parameters.AddWithValue("@nazwa", task.Title);
            cmd.Parameters.AddWithValue("@isCompleted", task.isCompleted);
            cmd.Parameters.AddWithValue("@id", task.Id);
            cmd.Parameters.Add("@priority", SqlDbType.VarChar, 50).Value = priorityDbValue;


            int rowsAffected = cmd.ExecuteNonQuery();
            return task;
        }

        public List<ToDoTask> Filters(bool? completed = null, string? sortBy = null)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmd = connection.CreateCommand();
            string query =
                """
        SELECT id, nazwa, isCompleted, priority
        FROM tasks
        """;

            if (completed.HasValue)
            {
                query += " WHERE isCompleted = @COMPLETED";
                cmd.Parameters.Add("@COMPLETED", SqlDbType.Bit).Value = completed.Value;
            }

            if (sortBy == "alphabetical")
            {
                query += " ORDER BY nazwa ASC";
            }
            else if (sortBy == "completed-first")
            {
                query += " ORDER BY isCompleted DESC";
            }
            else if (sortBy == "uncompleted-first")
            {
                query += " ORDER BY isCompleted ASC";
            }

            query += ";";
            cmd.CommandText = query;

            using SqlDataReader reader = cmd.ExecuteReader();
            List<ToDoTask> tasks = new List<ToDoTask>();

            int idOrdinal = reader.GetOrdinal("id");
            int nazwaOrdinal = reader.GetOrdinal("nazwa");
            int isCompletedOrdinal = reader.GetOrdinal("isCompleted");
            int priorityOrdinal = reader.GetOrdinal("priority");

            while (reader.Read())
            {
                int id = reader.GetInt32(idOrdinal);
                string nazwa = reader.GetString(nazwaOrdinal);
                bool isCompleted = !reader.IsDBNull(isCompletedOrdinal) && reader.GetBoolean(isCompletedOrdinal);

                string? priorityRaw = reader.IsDBNull(priorityOrdinal) ? null : reader.GetString(priorityOrdinal);
                Priority? priority = null;

                if (!string.IsNullOrWhiteSpace(priorityRaw) &&
                    Enum.TryParse<Priority>(priorityRaw.Trim(), ignoreCase: true, out Priority parsedPriority))
                {
                    priority = parsedPriority;
                }

                tasks.Add(new ToDoTask(id, nazwa, isCompleted, priority));
            }

            return tasks;
        }

    }
}
