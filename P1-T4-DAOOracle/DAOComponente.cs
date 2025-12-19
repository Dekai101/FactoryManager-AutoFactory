using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using P1_T4_IDAO;
using P1_T4_Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace P1_T4_DAOOracle
{
    public class DAOComponente : IDAOComponente
    {
        private readonly MyDBContext _context;
        private readonly DAOProveidor _daoProveidor;
        private List<Proveidor> _totsElsProveidors;

        public DAOComponente(MyDBContext context)
        {
            _context = context;
            _daoProveidor = new DAOProveidor(context);
            _totsElsProveidors = _daoProveidor.ObtenirProveidors();
        }

        #region Obtenir components

        public List<Componente> ObtenirComponents()
        {
            List<Componente> resultat = new List<Componente>();
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == ConnectionState.Closed) connexio.Open();

            using (var consulta = connexio.CreateCommand())
            {
                // Importante: seleccionamos cm_um_codi para el switch
                consulta.CommandText = @"SELECT i.it_codi, i.it_nom, i.it_desc, i.it_stock, i.it_foto, 
                                                c.cm_codi_fabricant, c.cm_preu_mig, c.cm_um_codi
                                         FROM Component c
                                         INNER JOIN Item i ON c.cm_codi = i.it_codi";

                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                using (var reader = consulta.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultat.Add(CrearComponentFromReader(reader, connexio));
                    }
                }
            }
            return resultat;
        }

        public Componente ObtenirComponent(string codi)
        {
            Componente component = null;
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == ConnectionState.Closed) connexio.Open();

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"SELECT i.it_codi, i.it_nom, i.it_desc, i.it_stock, i.it_foto,
                                                c.cm_codi_fabricant, c.cm_um_codi, c.cm_preu_mig
                                         FROM Component c
                                         INNER JOIN Item i ON c.cm_codi = i.it_codi
                                         WHERE c.cm_codi = :CODI";

                Utils.CrearParametre(consulta, codi, "CODI", DbType.String);
                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                using (var reader = consulta.ExecuteReader())
                {
                    if (reader.Read()) component = CrearComponentFromReader(reader, connexio);
                }
            }
            return component;
        }

        private Componente CrearComponentFromReader(DbDataReader reader, DbConnection connexio)
        {
            string codi = reader.GetString(reader.GetOrdinal("it_codi"));
            string desc = reader.IsDBNull(reader.GetOrdinal("it_desc")) ? "" : reader.GetString(reader.GetOrdinal("it_desc"));
            byte[] fotoBytes = reader.IsDBNull(reader.GetOrdinal("it_foto")) ? null : (byte[])reader.GetValue(reader.GetOrdinal("it_foto"));
            string nom = reader.GetString(reader.GetOrdinal("it_nom"));
            double stock = reader.GetDouble(reader.GetOrdinal("it_stock"));
            string codiFabricant = reader.GetString(reader.GetOrdinal("cm_codi_fabricant"));
            decimal preuMig = reader.GetDecimal(reader.GetOrdinal("cm_preu_mig"));

            // TRADUCCIÓN BD -> ENUM
            string umCodiBD = reader.GetString(reader.GetOrdinal("cm_um_codi"));
            UnitatMesura um = umCodiBD switch
            {
                "UM01" => UnitatMesura.UNITAT,
                "UM02" => UnitatMesura.KG,
                "UM03" => UnitatMesura.LITRES,
                _ => UnitatMesura.UNITAT
            };

            Componente component = new Componente(codi, desc, fotoBytes, nom, stock, codiFabricant, um);
            component.PreuMig = preuMig;

            // Cargar proveedores del componente
            Dictionary<Proveidor, decimal> proveidors = new Dictionary<Proveidor, decimal>();
            using (var consultaProv = connexio.CreateCommand())
            {
                consultaProv.CommandText = @"SELECT pc_pv_codi, pc_preu FROM Prov_Comp WHERE pc_cm_it_codi = :CODI";
                Utils.CrearParametre(consultaProv, codi, "CODI", DbType.String);
                consultaProv.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();

                using (var reader2 = consultaProv.ExecuteReader())
                {
                    while (reader2.Read())
                    {
                        string codiProv = reader2.GetString(reader2.GetOrdinal("pc_pv_codi"));
                        decimal preu = reader2.GetDecimal(reader2.GetOrdinal("pc_preu"));
                        Proveidor prov = _totsElsProveidors.FirstOrDefault(p => p.Codi == codiProv);
                        if (prov != null) proveidors[prov] = preu;
                    }
                }
            }
            component.Proveidors = proveidors;
            return component;
        }

        #endregion

        #region CRUD

        public void AfegirComponent(Componente component)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == ConnectionState.Closed) connexio.Open();
            var transaccio = _context.Database.CurrentTransaction;

            // TRADUCCIÓN ENUM -> CODI BD
            string umCodiBD = component.Um switch
            {
                UnitatMesura.UNITAT => "UM01",
                UnitatMesura.KG => "UM02",
                UnitatMesura.LITRES => "UM03",
                _ => "UM01"
            };

            // 1. Insert en ITEM
            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"INSERT INTO Item (it_codi, it_tipus, it_nom, it_desc, it_stock, it_foto)
                                         VALUES (:CODI, 'C', :NOM, :DESCR, :STOCK, :FOTO)";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, component.Codi, "CODI", DbType.String);
                Utils.CrearParametre(consulta, component.Nom, "NOM", DbType.String);
                Utils.CrearParametre(consulta, component.Desc, "DESCR", DbType.String);
                Utils.CrearParametre(consulta, component.Stock, "STOCK", DbType.Double);
                Utils.CrearParametre(consulta, component.Foto, "FOTO", DbType.Binary);

                consulta.ExecuteNonQuery();
            }

            // 2. Insert en COMPONENT
            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"INSERT INTO Component (cm_codi, cm_codi_fabricant, cm_preu_mig, cm_um_codi)
                                         VALUES (:CODI, :CODI_FABRICANT, :PREU_MIG, :UM_CODI)";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, component.Codi, "CODI", DbType.String);
                Utils.CrearParametre(consulta, component.CodiFabricant, "CODI_FABRICANT", DbType.String);
                Utils.CrearParametre(consulta, component.PreuMig, "PREU_MIG", DbType.Decimal);
                Utils.CrearParametre(consulta, umCodiBD, "UM_CODI", DbType.String);

                consulta.ExecuteNonQuery();
            }

            foreach (var kv in component.Proveidors) AfegirProveidor(component.Codi, kv.Key, kv.Value);
        }

        public void ModificarComponent(string codi, Componente componentNou)
        {
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == ConnectionState.Closed) connexio.Open();
            var transaccio = _context.Database.CurrentTransaction;

            string umCodiBD = componentNou.Um switch
            {
                UnitatMesura.UNITAT => "UM01",
                UnitatMesura.KG => "UM02",
                UnitatMesura.LITRES => "UM03",
                _ => "UM01"
            };

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"UPDATE Item SET it_desc = :DESCR, it_foto = :FOTO, it_nom = :NOM, it_stock = :STOCK
                                         WHERE it_codi = :CODI";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, componentNou.Desc, "DESCR", DbType.String);
                Utils.CrearParametre(consulta, componentNou.Foto, "FOTO", DbType.Binary);
                Utils.CrearParametre(consulta, componentNou.Nom, "NOM", DbType.String);
                Utils.CrearParametre(consulta, componentNou.Stock, "STOCK", DbType.Double);
                Utils.CrearParametre(consulta, codi, "CODI", DbType.String);

                consulta.ExecuteNonQuery();
            }

            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"UPDATE Component SET cm_codi_fabricant = :CODI_FABRICANT, cm_um_codi = :UM_CODI
                                         WHERE cm_codi = :CODI";
                consulta.Transaction = transaccio.GetDbTransaction();

                Utils.CrearParametre(consulta, componentNou.CodiFabricant, "CODI_FABRICANT", DbType.String);
                Utils.CrearParametre(consulta, umCodiBD, "UM_CODI", DbType.String);
                Utils.CrearParametre(consulta, codi, "CODI", DbType.String);

                consulta.ExecuteNonQuery();
            }
        }

        public void EliminarComponent(string codi)
        {
            var connexio = _context.Database.GetDbConnection();
            var transaccio = _context.Database.CurrentTransaction;

            string[] sqls = {
                "DELETE FROM Prov_Comp WHERE pc_cm_it_codi = :CODI",
                "DELETE FROM Prod_Item WHERE pi_it_codi = :CODI",
                "DELETE FROM Component WHERE cm_codi = :CODI",
                "DELETE FROM Item WHERE it_codi = :CODI"
            };

            foreach (var sql in sqls)
            {
                using (var cmd = connexio.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Transaction = transaccio.GetDbTransaction();
                    Utils.CrearParametre(cmd, codi, "CODI", DbType.String);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        #endregion

        #region Proveidors

        public void AfegirProveidor(string codiComponent, Proveidor proveidor, decimal preu)
        {
            var connexio = _context.Database.GetDbConnection();
            var transaccio = _context.Database.CurrentTransaction;

            using (var cmd = connexio.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO Prov_Comp (pc_pv_codi, pc_cm_it_codi, pc_preu) VALUES (:PCODI, :CCODI, :PREU)";
                cmd.Transaction = transaccio.GetDbTransaction();
                Utils.CrearParametre(cmd, proveidor.Codi, "PCODI", DbType.String);
                Utils.CrearParametre(cmd, codiComponent, "CCODI", DbType.String);
                Utils.CrearParametre(cmd, preu, "PREU", DbType.Decimal);
                cmd.ExecuteNonQuery();
            }
            ActualitzarPreuMig(codiComponent);
        }

        public void ActualitzarPreuMig(string codi)
        {
            var connexio = _context.Database.GetDbConnection();
            var transaccio = _context.Database.CurrentTransaction;
            decimal nouPreu = 0;

            using (var cmd = connexio.CreateCommand())
            {
                cmd.CommandText = "SELECT AVG(pc_preu) FROM Prov_Comp WHERE pc_cm_it_codi = :CODI";
                cmd.Transaction = transaccio?.GetDbTransaction();
                Utils.CrearParametre(cmd, codi, "CODI", DbType.String);
                var res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value) nouPreu = Convert.ToDecimal(res);
            }

            using (var cmd = connexio.CreateCommand())
            {
                cmd.CommandText = "UPDATE Component SET cm_preu_mig = :PREU WHERE cm_codi = :CODI";
                cmd.Transaction = transaccio?.GetDbTransaction();
                Utils.CrearParametre(cmd, nouPreu, "PREU", DbType.Decimal);
                Utils.CrearParametre(cmd, codi, "CODI", DbType.String);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarTotsElsProveidors(string codiComponent)
        {
            var connexio = _context.Database.GetDbConnection();
            var transaccio = _context.Database.CurrentTransaction;
            using (var cmd = connexio.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Prov_Comp WHERE pc_cm_it_codi = :CODI";
                cmd.Transaction = transaccio.GetDbTransaction();
                Utils.CrearParametre(cmd, codiComponent, "CODI", DbType.String);
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarProveidor(string codiComponent, string codiProveidor) { }
        public Dictionary<Proveidor, decimal> ObtenirProveidorsComponent(string codi) { return ObtenirComponent(codi)?.Proveidors; }

        #endregion
    }
}