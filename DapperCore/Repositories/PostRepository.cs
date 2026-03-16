using Dapper;
using EFP48.DapperCore.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EFP48.DapperCore.Repositories
{
    public class PostRepository : IRepository<Post>
    {
        private string ConnectionString = @"
Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\vs 2026 projects\EFP48\db_dapper.mdf"";Integrated Security=True
";
        private IDbConnection connection;

        public PostRepository()
        {
            connection = new SqlConnection(ConnectionString);
            connection.Close();
        }
        public void CreateEntity(Post entity)
        {
            connection.Open();
            string query = @"INSERT INTO Posts(Id, UserId, Title, CreatedAt, DeletedAt) VALUES(@Id, @UserId, @Title, @CreatedAt, @DeletedAt)";

            connection.Execute(query, entity);
            connection.Close();
        }

        public void DeleteEntity(Guid Id)
        {
            connection.Open();
            string query = @"UPDATE Posts
SET DeletedAt = @DeletedAt
WHERE Id = @Id";

            connection.Execute(query, new { Id = Id, DeletedAt = DateTime.Now });
            connection.Close();
        }

        public List<Post> GetAll()
        {
            connection.Open();

            string query = @"SELECT * FROM Posts";

            var list = connection.Query<Post>(query).ToList();

            connection.Close();

            return list;
        }

        public Post GetById(Guid Id)
        {
            connection.Open();

            string query = @"SELECT * FROM Posts u WHERE Id = @Id";

            var user = connection.QuerySingleOrDefault<Post>(query, new { Id = Id });

            connection.Close();

            return user;
        }

        public void UpdateEntity(Post entity)
        {
            Console.WriteLine(@$"Old name: {entity.Title}
Enter the new name: ");

            string? title = Console.ReadLine();

            string query = @"UPDATE Posts
SET Title = @Title
WHERE Id = @Id";

            connection.Execute(query, new { Title = title, Id = entity.Id });
            connection.Close();
        }
    }
}
