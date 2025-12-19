using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class Utils
    {
        public static void CrearParametre(
            DbCommand consulta,
            object value,
            string name,
            DbType tipus)
        {
            DbParameter p = consulta.CreateParameter();
            p.Value = value ?? DBNull.Value;
            p.ParameterName = name;
            p.DbType = tipus;
            consulta.Parameters.Add(p);
        }

        public static void CrearParametreGeneric(
            DbCommand consulta,
            object value,
            string name)
        {
            DbParameter p = consulta.CreateParameter();
            p.Value = value ?? DBNull.Value;
            p.ParameterName = name;
            consulta.Parameters.Add(p);
        }
    }
}

