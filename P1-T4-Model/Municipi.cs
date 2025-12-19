
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;


namespace P1_T4_Model
{
    public class Municipi
    {
        private String codi;
        private String nom;
        private Provincia provincia;

        public Municipi()
        {
        }

        public Municipi(string codi, string nom, Provincia provincia)
        {
            this.codi = codi;
            this.nom = nom;
            this.provincia = provincia;
        }

        public String Codi
        {
            get { return codi; }
            set { codi = value; }
        }

        public String Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public Provincia Provincia
        {
            get { return provincia; }
            set { provincia = value; }
        }
    }
}