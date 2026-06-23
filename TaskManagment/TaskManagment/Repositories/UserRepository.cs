using Microsoft.Data.SqlClient;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public List<User> GetAll()
        {
            var users = new List<User>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT UserId, UserName, Email FROM Users", conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = (int)reader["UserId"],
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString()
                });
            }

            return users;
        }

        public User GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT UserId, UserName, Email FROM Users WHERE UserId=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    UserId = (int)reader["UserId"],
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString()
                };
            }

            return null;
        }

        public int Add(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                INSERT INTO Users (UserName, Email)
                OUTPUT INSERTED.UserId
                VALUES (@name, @email)", conn);

            cmd.Parameters.AddWithValue("@name", user.UserName);
            cmd.Parameters.AddWithValue("@email", user.Email);

            return (int)cmd.ExecuteScalar();
        }

        public bool ExistsByEmail(string email)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email=@e", conn);
            cmd.Parameters.AddWithValue("@e", email);

            return (int)cmd.ExecuteScalar() > 0;
        }

        public bool Exists(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserId=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            return (int)cmd.ExecuteScalar() > 0;
        }

        // ✅ USER + TASKS (LEFT JOIN)
        public UserWithTasksDto GetUserWithTasks(int id)
        {
            UserWithTasksDto user = null;

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(@"
                SELECT u.UserId, u.UserName, u.Email,
                       t.TaskId, t.Title, t.Description, t.Status, t.CreatedDate
                FROM Users u
                LEFT JOIN Tasks t ON u.UserId = t.UserId
                WHERE u.UserId = @id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (user == null)
                {
                    user = new UserWithTasksDto
                    {
                        UserId = (int)reader["UserId"],
                        UserName = reader["UserName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Tasks = new List<TaskItemResponseDto>()
                    };
                }

                if (reader["TaskId"] != DBNull.Value)
                {
                    user.Tasks.Add(new TaskItemResponseDto
                    {
                        TaskId = (int)reader["TaskId"],
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        Status = reader["Status"].ToString(),
                        CreatedDate = (DateTime)reader["CreatedDate"]
                    });
                }
            }

            return user;
        }
    }
}