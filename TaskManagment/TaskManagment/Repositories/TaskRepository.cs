using Microsoft.Data.SqlClient;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public List<TaskItem> GetAll()
        {
            var list = new List<TaskItem>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u ON t.UserId = u.UserId", conn);

            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(Map(reader));
            }

            return list;
        }

        public TaskItem GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u ON t.UserId = u.UserId
                WHERE t.TaskId=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return null;
        }

        public List<TaskItem> Search(string name)
        {
            var list = new List<TaskItem>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                SELECT t.*, u.UserName
                FROM Tasks t
                INNER JOIN Users u ON t.UserId = u.UserId
                WHERE t.Title LIKE @name", conn);

            cmd.Parameters.AddWithValue("@name", "%" + name + "%");

            var reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public int Add(TaskItem task)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                INSERT INTO Tasks (Title, Description, Status, UserId)
                OUTPUT INSERTED.TaskId
                VALUES (@t,@d,@s,@u)", conn);

            cmd.Parameters.AddWithValue("@t", task.Title);
            cmd.Parameters.AddWithValue("@d", task.Description ?? "");
            cmd.Parameters.AddWithValue("@s", task.Status);
            cmd.Parameters.AddWithValue("@u", task.UserId);

            return (int)cmd.ExecuteScalar();
        }

        public bool Update(TaskItem task)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                UPDATE Tasks
                SET Title=@t, Description=@d, Status=@s, UserId=@u
                WHERE TaskId=@id", conn);

            cmd.Parameters.AddWithValue("@t", task.Title);
            cmd.Parameters.AddWithValue("@d", task.Description ?? "");
            cmd.Parameters.AddWithValue("@s", task.Status);
            cmd.Parameters.AddWithValue("@u", task.UserId);
            cmd.Parameters.AddWithValue("@id", task.TaskId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("DELETE FROM Tasks WHERE TaskId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateStatus(int id, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("UPDATE Tasks SET Status=@s WHERE TaskId=@id", conn);
            cmd.Parameters.AddWithValue("@s", status);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Exists(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT COUNT(*) FROM Tasks WHERE TaskId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            return (int)cmd.ExecuteScalar() > 0;
        }

        private TaskItem Map(SqlDataReader reader)
        {
            return new TaskItem
            {
                TaskId = (int)reader["TaskId"],
                Title = reader["Title"].ToString(),
                Description = reader["Description"].ToString(),
                Status = reader["Status"].ToString(),
                CreatedDate = (DateTime)reader["CreatedDate"],
                UserId = (int)reader["UserId"],
                UserName = reader["UserName"].ToString()
            };
        }
    }
}