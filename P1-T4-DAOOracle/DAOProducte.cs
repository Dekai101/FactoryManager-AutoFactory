using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Oracle.ManagedDataAccess.Client;
using P1_T4_IDAO;
using P1_T4_Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class DAOProducte : IDAOProducte
    {
        private readonly MyDBContext _context;
        private readonly DAOComponente _daoComponent;

        public DAOProducte(MyDBContext context)
        {
            _context = context;
            _daoComponent = new DAOComponente(context);
        }

        public void AfegirProducte(Producte p)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            var transaccio = _context.Database.CurrentTransaction;
            if (transaccio == null) throw new Exception("NO TRANSACTION");

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"INSERT INTO Item (it_codi, it_tipus, it_nom, it_desc, it_stock, it_foto)
                                             VALUES (:CODI, 'P', :NOM, :DESCR, :STOCK, :FOTO)";

                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, p.Codi, "CODI", System.Data.DbType.String);
                Utils.CrearParametre(consulta, p.Nom, "NOM", System.Data.DbType.String);
                Utils.CrearParametre(consulta, p.Desc, "DESCR", System.Data.DbType.String);
                Utils.CrearParametre(consulta, p.Stock, "STOCK", System.Data.DbType.Int32);
                
                // CAMBIO BLOB: DbType.String a DbType.Binary (asumiendo que p.Foto es ahora byte[])
                Utils.CrearParametre(consulta, p.Foto, "FOTO", System.Data.DbType.Binary);

                consulta.ExecuteNonQuery();
            }

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"INSERT INTO Producte (pr_codi)
                                             VALUES (:CODI)";

                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, p.Codi, "CODI", System.Data.DbType.String);

                consulta.ExecuteNonQuery();
            }
        }

        public void ModificarProducte(string codi, Producte pNou)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            var transaccio = _context.Database.CurrentTransaction;
            if (transaccio == null) throw new Exception("NO TRANSACTION");

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"UPDATE Item
                                             SET it_desc = :DESCR, it_foto = :FOTO, it_nom = :NOM, it_stock = :STOCK
                                             WHERE it_codi = :CODI";

                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, pNou.Desc, "DESCR", System.Data.DbType.String);
                
                // CAMBIO BLOB: DbType.String a DbType.Binary
                Utils.CrearParametre(consulta, pNou.Foto, "FOTO", System.Data.DbType.Binary);
                
                Utils.CrearParametre(consulta, pNou.Nom, "NOM", System.Data.DbType.String);
                Utils.CrearParametre(consulta, pNou.Stock, "STOCK", System.Data.DbType.Int32);
                Utils.CrearParametre(consulta, codi, "CODI", System.Data.DbType.String);

                consulta.ExecuteNonQuery();
            }
            
            // Lógica de sincronización de composición
            EliminarTotaComposicio(codi); 
            
            foreach (var kvp in pNou.Composicio)
            {
                // Asumo que tienes un método que acepta Item, Producte.Codi, Quantitat
                AfegirItemComp(kvp.Key, codi, kvp.Value); 
            }
        }

        private void EliminarTotaComposicio(string codiProducte)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            var transaccio = _context.Database.CurrentTransaction;
            if (transaccio == null) throw new Exception("NO TRANSACTION");

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"DELETE FROM Prod_Item WHERE pi_pr_codi = :CODI_PROD";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, codiProducte, "CODI_PROD", System.Data.DbType.String);

                consulta.ExecuteNonQuery();
            }
        }

        public void EliminarProducte(string codi)
        {
            var connexio = _context.Database.GetDbConnection();
            var transaccio = _context.Database.CurrentTransaction;

            // 1. Eliminar donde este producto sea PARTE de otros (hijo)
            // 2. Eliminar la composición propia de este producto (padre)
            // 3. Eliminar de la tabla Producte
            // 4. Eliminar de la tabla Item
            string[] sqls = {
        "DELETE FROM Prod_Item WHERE pi_it_codi = :CODI", // Donde es componente
        "DELETE FROM Prod_Item WHERE pi_pr_codi = :CODI", // Su propia receta
        "DELETE FROM Producte WHERE pr_codi = :CODI",
        "DELETE FROM Item WHERE it_codi = :CODI"
    };

            foreach (var sql in sqls)
            {
                using (var cmd = connexio.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Transaction = transaccio.GetDbTransaction();
                    Utils.CrearParametre(cmd, codi, "CODI", System.Data.DbType.String);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public Producte ObtenirProducte(string codi)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"SELECT i.it_codi, i.it_nom, i.it_desc, i.it_stock, i.it_foto 
                                             FROM Producte p
                                             INNER JOIN Item i ON p.pr_codi = i.it_codi
                                             WHERE p.pr_codi = :CODI";
                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                Utils.CrearParametre(consulta, codi, "CODI", System.Data.DbType.String);

                using (var reader = consulta.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string nom = reader.GetString(reader.GetOrdinal("it_nom"));
                        string desc = reader.GetString(reader.GetOrdinal("it_desc"));
                        Int32 stock = reader.GetInt32(reader.GetOrdinal("it_stock"));
                        
                        // CAMBIO BLOB: Leer el BLOB como byte[]
                        byte[] fotoBytes = reader.IsDBNull(reader.GetOrdinal("it_foto")) ? null : (byte[])reader.GetValue(reader.GetOrdinal("it_foto"));

                        Producte p = new Producte(codi, desc, fotoBytes, nom, stock);
                        p.Composicio = ObtenirComposicio(codi);
                        return p;
                    }
                }
            }

            return null;
        }

        public List<Producte> ObtenirProductes()
        {
            List<Producte> resultat = new List<Producte>();

            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"SELECT i.it_codi, i.it_nom, i.it_desc, i.it_stock, i.it_foto 
                                             FROM Producte p
                                             INNER JOIN Item i ON p.pr_codi = i.it_codi";
                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                using (var reader = consulta.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string codi = reader.GetString(reader.GetOrdinal("it_codi"));
                        string nom = reader.GetString(reader.GetOrdinal("it_nom"));
                        string desc = reader.GetString(reader.GetOrdinal("it_desc"));
                        Int32 stock = reader.GetInt32(reader.GetOrdinal("it_stock"));
                        
                        // CAMBIO BLOB: Leer el BLOB como byte[]
                        byte[] fotoBytes = reader.IsDBNull(reader.GetOrdinal("it_foto")) ? null : (byte[])reader.GetValue(reader.GetOrdinal("it_foto"));

                        Producte p = new Producte(codi, desc, fotoBytes, nom, stock);
                        p.Composicio = ObtenirComposicio(codi);

                        resultat.Add(p);
                    }
                }
            }

            return resultat;
        }

        public void AfegirItemComp(Item item, string codiProducte, int quantitat)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            var transaccio = _context.Database.CurrentTransaction;
            if (transaccio == null) throw new Exception("NO TRANSACTION");

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"INSERT INTO Prod_Item (pi_pr_codi, pi_it_codi, quantitat)
                                             VALUES (:CODI_PROD, :CODI_ITEM, :Q)";

                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, codiProducte, "CODI_PROD", System.Data.DbType.String);
                Utils.CrearParametre(consulta, item.Codi, "CODI_ITEM", System.Data.DbType.String);
                Utils.CrearParametre(consulta, quantitat, "Q", System.Data.DbType.Int32);

                consulta.ExecuteNonQuery();
            }
        }

        public void EliminarItemComp(string codiProducte, string codiItem)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            var transaccio = _context.Database.CurrentTransaction;
            if (transaccio == null) throw new Exception("NO TRANSACTION");

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"DELETE FROM Prod_Item WHERE pi_pr_codi = :CODI_PROD AND pi_it_codi = :CODI_ITEM";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, codiProducte, "CODI_PROD", System.Data.DbType.String);
                Utils.CrearParametre(consulta, codiItem, "CODI_ITEM", System.Data.DbType.String);

                consulta.ExecuteNonQuery();
            }
        }

        public Dictionary<Item, int> ObtenirComposicio(string codiProducte)
        {
            Dictionary<Item, int> composicio = new Dictionary<Item, int>();

            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
                connexio.Open();

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"SELECT pi_it_codi, quantitat FROM Prod_Item WHERE pi_pr_codi = :CODI";
                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                Utils.CrearParametre(consulta, codiProducte, "CODI", System.Data.DbType.String);

                using (var reader = consulta.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string codiItem = reader.GetString(reader.GetOrdinal("pi_it_codi"));
                        int quantitat = reader.GetInt32(reader.GetOrdinal("quantitat"));

                        Item item = _daoComponent.ObtenirComponent(codiItem);
                        if (item == null)
                        {
                            item = ObtenirProducte(codiItem);
                        }

                        if (item != null)
                            composicio[item] = quantitat;
                    }
                }
            }

            return composicio;
        }
    }
}