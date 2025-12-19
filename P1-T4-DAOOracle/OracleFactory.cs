using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class OracleFactory
    {
        public static void getUOW(Action<UnitOfWork> action)
        {
            using (var uow = new UnitOfWork(new MyDBContext()))
            {
                try
                {
                    uow.BeginTransaction();
                    action(uow);
                    uow.Commit();
                }
                catch
                {
                    uow.Rollback();
                    throw;
                }
            }
        }
    }
}
