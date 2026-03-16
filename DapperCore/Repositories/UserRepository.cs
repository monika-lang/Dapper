using Dapper;
using EFP48.DapperCore.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EFP48.DapperCore.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private string ConnectionString = @"
Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\vs 2026 projects\EFP48\db_dapper.mdf"";Integrated Security=True
";
        private IDbConnection connection;

        public UserRepository() { 
            connection = new SqlConnection(ConnectionString);
            connection.Close();
        }

        public void CreateEntity(User entity)
        {
            connection.Open();
            string query = @"INSERT INTO Users(Id, Name, Surname, Age) VALUES(@Id, @Name, @Surname, @Age)";

            connection.Execute(query, entity);
            connection.Close();
        }

        public void DeleteEntity(Guid Id)
        {
            connection.Open();
            string query = @"DELETE From Users WHERE Id = @Id";

            connection.Execute(query, new {Id = Id});
            connection.Close();
        }

        public List<User> GetAll()
        {
            connection.Open();

            string query = @"SELECT * FROM Users";

            var list = connection.Query<User>(query).ToList();

            connection.Close();

            return list;
        }

        public User GetById(Guid Id)
        {
            connection.Open();

            string query = @"SELECT * FROM Users u WHERE Id = @Id";

            var user = connection.QuerySingleOrDefault<User>(query, new { Id = Id });

            connection.Close();

            return user;
        }

        public void UpdateEntity(User entity)
        {
            Console.WriteLine(@$"Old name: {entity.Name}
Enter the new name: ");

            string? name = Console.ReadLine();

            Console.WriteLine(@$"Old surname: {entity.Surname}
Enter the new surname: ");

            string? surname = Console.ReadLine();

            Console.WriteLine(@$"Old age: {entity.Age}
Enter the new age: ");

            int age = Convert.ToInt32(Console.ReadLine());

            connection.Open();

            string query = @"UPDATE Users
SET Name = @Name,
    Surname = @Surname,
    Age = @Age
WHERE Id = @Id";

            connection.Execute(query, new { Name = name, Surname = surname, Age = age, Id = entity.Id });
            connection.Close();
        }
    }
}
