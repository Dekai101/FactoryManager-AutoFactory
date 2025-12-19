using P1_T4_DAOOracle;
using P1_T4_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AppAutofactory
{
    /// <summary>
    /// Lógica de interacción para ArbreWindow.xaml
    /// </summary>
    public partial class ArbreWindow : Window
    {
        private DAOProducte _daoProducte;

        public ArbreWindow(Item seleccionat, MyDBContext context)
        {
            InitializeComponent();
            _daoProducte = new DAOProducte(context);

            // Netegem fills previs por si acaso
            seleccionat.Fills.Clear();

            GenerarDescendencia(seleccionat);

            trvComposicio.ItemsSource = new List<Item> { seleccionat };
        }

        private void GenerarDescendencia(Item pare)
        {
            var composicio = _daoProducte.ObtenirComposicio(pare.Codi);

            if (composicio != null)
            {
                foreach (var entry in composicio)
                {
                    Item fill = entry.Key;

                    fill.Nom = $"{fill.Nom} (x{entry.Value})";

                    pare.Fills.Add(fill);

                    if (fill is Producte)
                    {
                        GenerarDescendencia(fill);
                    }
                }
            }
        }
    }
}
