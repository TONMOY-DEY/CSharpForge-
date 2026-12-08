using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace task_2_final
{
    internal class DBConnection
    {
           public static SqlConnection GetConnection()
            {
                string connectionString =@"Server= localhost\SQLEXPRESS01;

              Database=StudentDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

                SqlConnection con = new SqlConnection(connectionString);

                return con;
            }
        }
    }



