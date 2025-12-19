using Microsoft.EntityFrameworkCore;
using P1_T4_IDAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class UnitOfWork : IDisposable
    {
        private readonly MyDBContext _context;
        public IDAOProducte DAOProducte { get; }
        public IDAOComponente DAOComponent { get; }
        public IDAOProveidor DAOProveidor { get; }

        public UnitOfWork(MyDBContext context)
        {
            _context = context;
            DAOProducte = new DAOProducte(_context);
            DAOComponent = new DAOComponente(_context);
            DAOProveidor = new DAOProveidor(_context);
        }

        /// <summary>
        /// Inicia una transacció
        /// </summary>
        public void BeginTransaction()
        {
            _context.Database.BeginTransaction();
        }

        /// <summary>
        /// Confirma la transacció
        /// </summary>
        public void Commit()
        {
            try
            {
                _context.Database.CurrentTransaction?.Commit();
            }
            catch (Exception ex)
            {
                Rollback();
                throw new Exception("Error al hacer commit: " + ex.Message);
            }
        }

        /// <summary>
        /// Rollback de la transacció
        /// </summary>
        public void Rollback()
        {
            _context.Database.CurrentTransaction?.Rollback();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
