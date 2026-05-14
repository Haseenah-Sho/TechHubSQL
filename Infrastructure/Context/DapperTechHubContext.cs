// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Dapper;
// using MySql.Data.MySqlClient;
// using Org.BouncyCastle.Tls;
// using TechHubSql.Application.Interfaces.EServices;
// using TechHubSql.Presentation;

// namespace TechHubSql.Infrastructure.Context
// {
//     public class DapperTechHubContext : ITechHubContext
//     {
//         ITechHubContext context = new DapperTechHubContext();
//         public MySqlConnection CreateConnection()
//         {
//             using (var connection = new MySqlConnection(AppSettings.connectionString2))
//             {
//                 connection.Open();
//                 return connection;
//             }
//         }

//         public void CreateSchema()
//         {
//             using (var connection = context.CreateConnection())
//             {
//                 connection.Open();
//                 var query = File.ReadAllText(@"Querries\Tables\createSchema.sql");
//                 connection.Execute(query);
//             }
//         }

//         public void CreateTable(string query)
//         {
//             using (var connection = context.CreateConnection())
//             {
//                 connection.Open();
//                 connection.Execute(query);
//             }
//         }
//     }
// }