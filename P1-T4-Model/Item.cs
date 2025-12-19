using System;
using System.Collections.Generic;

namespace P1_T4_Model
{
    public class Item
    {
        protected String codi;
        protected String desc;
        protected byte[] foto;
        protected String nom;
        protected double stock;

        public List<Item> Fills { get; set; } = new List<Item>(); //per controlar els arbres de composició
        public Item(string codi, string desc, byte[] foto, string nom, double stock)
        {
            this.codi = codi;
            this.desc = desc;
            this.foto = foto;
            this.nom = nom;
            this.stock = stock;
        }

        public String Codi
        {
            get { return codi; }
            set { codi = value; }
        }

        public String Desc
        {
            get { return desc; }
            set { desc = value; }
        }

        public byte[] Foto
        {
            get { return foto; }
            set { foto = value; }
        }

        public String Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public double Stock
        {
            get { return stock; }
            set { stock = value; }
        }
    }
}
