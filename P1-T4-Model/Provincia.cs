
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;


namespace P1_T4_Model
{
    public class Provincia
    {

        private String codi;
        private String nom;

        public Provincia()
        {

        }

        ~Provincia()
        {

        }

        public String Codi
        {
            get
            {
                return codi;
            }
            set
            {
                codi = value;
            }
        }

        public String Nom
        {
            get
            {
                return nom;
            }
            set
            {
                nom = value;
            }
        }

    }
}