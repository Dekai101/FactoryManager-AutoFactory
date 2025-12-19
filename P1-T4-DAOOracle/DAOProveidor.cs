using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Oracle.ManagedDataAccess.Client;
using P1_T4_IDAO;
using P1_T4_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1_T4_DAOOracle
{
    public class DAOProveidor : IDAOProveidor
    {
        private readonly MyDBContext _context;

        public DAOProveidor(MyDBContext c)
        {
            _context = c;
        }

        public Proveidor ObtenirProveidor(string codi)
        {
            Proveidor resultat = null;
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
            {
                connexio.Open();
            }
            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"
                    SELECT
                        p.pv_codi,
                        p.pv_cif,
                        p.pv_rao_social,
                        p.pv_lin_adre_fac,
                        p.pv_persona_contacte,
                        p.pv_telef_contacte,
                        m.mu_num AS codiMunicipi,
                        m.mu_nom AS nomMunicipi,
                        pr.pr_codi AS codiProvincia,
                        pr.pr_nom AS nomProvincia
                    FROM Proveidor p
                    LEFT JOIN Municipi m ON p.pv_mu_num = m.mu_num
                    LEFT JOIN Provincia pr ON m.mu_pr_codi = pr.pr_codi
                    WHERE p.pv_codi = :CODI";

                // Crear parámetro correctamente para Oracle
                var param = consulta.CreateParameter();
                param.ParameterName = "CODI";
                param.Value = codi ?? string.Empty;
                param.DbType = System.Data.DbType.String;
                consulta.Parameters.Add(param);

                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
                using (var reader = consulta.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Provincia prov = new Provincia()
                        {
                            Codi = reader["codiProvincia"].ToString(),
                            Nom = reader["nomProvincia"].ToString()
                        };
                        Municipi mun = new Municipi()
                        {
                            Codi = reader["codiMunicipi"].ToString(),
                            Nom = reader["nomMunicipi"].ToString(),
                            Provincia = prov
                        };
                        resultat = new Proveidor()
                        {
                            Codi = reader["pv_codi"].ToString(),
                            Cif = reader["pv_cif"].ToString(),
                            RaoSocial = reader["pv_rao_social"].ToString(),
                            AdrecaFacturacio = reader["pv_lin_adre_fac"].ToString(),
                            PersonaContacte = reader["pv_persona_contacte"].ToString(),
                            TelefContacte = reader["pv_telef_contacte"].ToString(),
                            Municipi = mun,
                            Provincia = prov
                        };
                    }
                }
            }
            return resultat;
        }

        public List<Proveidor> ObtenirProveidors()
        {
            List<Proveidor> resultat = new List<Proveidor>();
            var connexio = _context.Database.GetDbConnection();
            if (connexio.State == System.Data.ConnectionState.Closed)
            {
                connexio.Open();
            }
            using (var consulta = connexio.CreateCommand())
            {
                consulta.CommandText = @"
                    SELECT 
                        p.pv_codi,
                        p.pv_cif,
                        p.pv_rao_social,
                        p.pv_lin_adre_fac,
                        p.pv_persona_contacte,
                        p.pv_telef_contacte,
                        m.mu_num AS codiMunicipi,
                        m.mu_nom AS nomMunicipi,
                        pr.pr_codi AS codiProvincia,
                        pr.pr_nom AS nomProvincia
                    FROM Proveidor p
                    LEFT JOIN Municipi m ON p.pv_mu_num = m.mu_num
                    LEFT JOIN Provincia pr ON m.mu_pr_codi = pr.pr_codi";
                consulta.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
                using (var reader = consulta.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Provincia prov = new Provincia()
                        {
                            Codi = reader["codiProvincia"].ToString(),
                            Nom = reader["nomProvincia"].ToString()
                        };
                        Municipi mun = new Municipi()
                        {
                            Codi = reader["codiMunicipi"].ToString(),
                            Nom = reader["nomMunicipi"].ToString(),
                            Provincia = prov
                        };
                        Proveidor p = new Proveidor()
                        {
                            Codi = reader["pv_codi"].ToString(),
                            Cif = reader["pv_cif"].ToString(),
                            RaoSocial = reader["pv_rao_social"].ToString(),
                            AdrecaFacturacio = reader["pv_lin_adre_fac"].ToString(),
                            PersonaContacte = reader["pv_persona_contacte"].ToString(),
                            TelefContacte = reader["pv_telef_contacte"].ToString(),
                            Municipi = mun,
                            Provincia = prov
                        };
                        resultat.Add(p);
                    }
                }
            }
            return resultat;
        }

    }
}
