

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace P1_T4_Model
{
    public class Producte : Item
    {
        private Dictionary<Item, Int32> composicio;
        public Producte(string codi, string desc, byte[] foto, string nom, double stock)
            : base(codi, desc, foto, nom, stock)
        {
            this.composicio = new Dictionary<Item, Int32>();
        }

        public Dictionary<Item, Int32> Composicio
        {
            get { return composicio; }
            set { composicio = value; }
        }
    }
}