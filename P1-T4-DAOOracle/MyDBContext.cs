using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class MyDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            String connectionString = "User Id=Alumne;Password=alumne;Data Source=10.2.28.173:1521/XEPDB1;";
            optionBuilder.UseOracle(connectionString);
        }
    }
}
