using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Data;

public class DatabaseHelper
{
    private readonly string connectionString = ConfigurationManager.ConnectionStrings["default"].ConnectionString;

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}

   