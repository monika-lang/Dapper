using Dapper;
using EFP48.DapperCore.Entity;
using EFP48.DapperCore.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace EFP48
{
    public class Program
    {


        public static void Main(string[] args)
        {
            // TODO: Відокремити логіку створення таблиць та данних в окремі методи
            string connectionString = @"
Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\vs 2026 projects\EFP48\db_dapper.mdf"";Integrated Security=True
";
            IDbConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string query = @"
DROP TABLE IF EXISTS Posts;
DROP TABLE IF EXISTS Users;
CREATE TABLE Users
(
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Surname NVARCHAR(255) NOT NULL,
    Age INT NOT NULL
);
CREATE TABLE Posts
(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    Title NVARCHAR(200),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    DeletedAt DATETIME DEFAULT NULL,
    CONSTRAINT fk_post_user FOREIGN KEY (UserId) REFERENCES Users(Id)
);
            ";
            connection.Execute(query);
            connection.Close();

            List<User> users = new List<User> {
                new User { Name = "Bob", Surname = "BobbingTon", Age = 21, Id = Guid.Parse("4C0396D9-1F13-44C5-9EAA-0D164A98DC6D")},
                new User { Name = "John", Surname = "Grace", Age = 26, Id = Guid.Parse("7142BE77-6472-4DBF-9CDF-24303CC0CC11")}
                };

            UserRepository userRepository = new UserRepository();

            foreach (User user in users)
            {
                userRepository.CreateEntity(user);
            }

            Console.WriteLine(userRepository.GetById(Guid.Parse("4C0396D9-1F13-44C5-9EAA-0D164A98DC6D")));

            var queried_users = userRepository.GetAll();

            foreach(User user in queried_users)
            {
                Console.WriteLine(user);
            }

            userRepository.DeleteEntity(Guid.Parse("4C0396D9-1F13-44C5-9EAA-0D164A98DC6D"));

            foreach (User user in userRepository.GetAll())
            {
                Console.WriteLine(user);
            }

            userRepository.CreateEntity(new User { Name = "Bob", Surname = "BobbingTon", Age = 21, Id = Guid.Parse("4C0396D9-1F13-44C5-9EAA-0D164A98DC6D") });

            userRepository.UpdateEntity(users[1]);

            List<Post> posts = new List<Post> {
                new Post { Title = "THE ROCKS ARE GAY!", Id = Guid.Parse("D93E51F6-3079-40C5-8593-B438F132662F"), UserId = Guid.Parse("4C0396D9-1F13-44C5-9EAA-0D164A98DC6D")},
                new Post { Title = "THE ROCKS ARE STRAIGHT", Id = Guid.Parse("54BE0141-5CD0-4D59-81A7-439B0ADA65CD"), UserId = Guid.Parse("7142BE77-6472-4DBF-9CDF-24303CC0CC11")}
                };

            PostRepository postRepository = new PostRepository();

            foreach (Post post in posts)
            {
                postRepository.CreateEntity(post);
            }

            Console.WriteLine(postRepository.GetById(Guid.Parse("D93E51F6-3079-40C5-8593-B438F132662F")));

            var queried_posts = postRepository.GetAll();

            foreach (Post post in queried_posts)
            {
                Console.WriteLine(post);
            }

            postRepository.DeleteEntity(Guid.Parse("D93E51F6-3079-40C5-8593-B438F132662F"));

            foreach (Post post in postRepository.GetAll())
            {
                Console.WriteLine(post);
            }

            postRepository.UpdateEntity(posts[1]);


            //            string query = @"
            //DROP TABLE IF EXISTS Users;
            //CREATE TABLE Users
            //(
            //    Id UNIQUEIDENTIFIER PRIMARY KEY,
            //    Name NVARCHAR(255) NOT NULL,
            //    Surname NVARCHAR(255) NOT NULL,
            //    Age INT NOT NULL
            //);
            //";
            //            //connection.Execute(query);

            //            var users = new List<User>
            //            {
            //                new User{ Id = Guid.NewGuid(), Name="Tom", Surname= "Due", Age= 25},
            //                new User{ Id = Guid.NewGuid(), Name="Alex", Surname="Jackson", Age= 25},
            //                new User{ Id = Guid.NewGuid(), Name="Bill", Surname="White", Age= 25},
            //            };

            //            query = @"INSERT INTO Users(Id, Name, Surname, Age) VALUES(@Id, @Name, @Surname, @Age)";
            //            //connection.Execute(query, users);

            //            query = @"SELECT * FROM Users as u ORDER BY u.Age DESC";

            //            var q_users = connection.Query<User>(query).ToList();

            //            if(q_users != null)
            //            {
            //                foreach (var item in q_users)
            //                {
            //                    Console.WriteLine(item);
            //                }
            //            }

            //            Guid searchId = Guid.Parse("53650437-bf01-459f-88ac-4da60f0e00ff");


            //            query = @"SELECT u.Name, u.Surname FROM Users as u WHERE u.Id = @Id";
            //            var user = connection.QueryFirstOrDefault<UserCard>(query, new { Id = searchId });



            //            if(user != null) Console.WriteLine(user);

            //            query = @"
            //DROP TABLE IF EXISTS Posts;
            //CREATE TABLE Posts
            //(
            //    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
            //    UserId UNIQUEIDENTIFIER NOT NULL,
            //    Title NVARCHAR(200),
            //    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
            //    DeletedAt DATETIME DEFAULT NULL,
            //    CONSTRAINT fk_post_user FOREIGN KEY (UserId) REFERENCES Users(Id)
            //);
            //";

            //            //connection.Execute(query);

            //            query = @"INSERT INTO Posts(UserId, Title) VALUES(@UserId, @Title)";

            //            var list = new[]
            //            {
            //                new {UserId = Guid.Parse("53650437-bf01-459f-88ac-4da60f0e00ff"), Title= "Oh this a great day"},
            //                new {UserId = Guid.Parse("ccfca5d4-9084-4edf-9e1f-17bb36f23b81"), Title= "Hello world"}
            //            }.ToList();

            //            connection.Execute(query, list);

            // використовуємо тільки якщо не використовуємо using. Connection це некерованний ресурс.
            //connection.Close();
        }
    }
    class UserCard
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public override string ToString()
        {
            return $@"
----------------------
Name -> {Name}
Surname -> {Surname}
----------------------
";
        }
    }
}
