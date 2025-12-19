
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;


namespace P1_T4_Model
{
    public class Proveidor
    {
        private String adrecaFacturacio;
        private String cif;
        private String codi;
        private String personaContacte;
        private Provincia provincia;
        private String raoSocial;
        private String telefContacte;
        private Municipi municipi;

        public Proveidor()
        {
        }

        public Proveidor(string codi, string cif, string raoSocial)
        {
            this.codi = codi;
            this.cif = cif;
            this.raoSocial = raoSocial;
        }

        public String AdrecaFacturacio
        {
            get { return adrecaFacturacio; }
            set { adrecaFacturacio = value; }
        }

        public String Cif
        {
            get { return cif; }
            set { cif = value; }
        }

        public String Codi
        {
            get { return codi; }
            set { codi = value; }
        }

        public String PersonaContacte
        {
            get { return personaContacte; }
            set { personaContacte = value; }
        }

        public Provincia Provincia
        {
            get { return provincia; }
            set { provincia = value; }
        }

        public String RaoSocial
        {
            get { return raoSocial; }
            set { raoSocial = value; }
        }

        public String TelefContacte
        {
            get { return telefContacte; }
            set { telefContacte = value; }
        }

        public Municipi Municipi
        {
            get { return municipi; }
            set { municipi = value; }
        }
    }
}