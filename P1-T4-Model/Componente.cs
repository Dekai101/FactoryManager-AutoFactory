
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace P1_T4_Model
{
    public class Componente : Item
    {
        private String codiFabricant;
        private decimal preuMig;
        private Dictionary<Proveidor, decimal> proveidors;
        private UnitatMesura um;

        public Componente(string codi, string desc, byte[] foto, string nom, double stock,
                         string codiFabricant, UnitatMesura um)
            : base(codi, desc, foto, nom, stock)
        {
            this.codiFabricant = codiFabricant;
            this.um = um;
            this.proveidors = new Dictionary<Proveidor, decimal>();
        }

        public String CodiFabricant
        {
            get { return codiFabricant; }
            set { codiFabricant = value; }
        }

        public decimal PreuMig
        {
            get { return preuMig; }
            set { preuMig = value; }
        }

        public Dictionary<Proveidor, decimal> Proveidors
        {
            get { return proveidors; }
            set { proveidors = value; }
        }

        public UnitatMesura Um
        {
            get { return um; }
            set { um = value; }
        }
    }
}