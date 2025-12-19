using System.Windows.Controls;
using System.Collections.Generic;
using System.Windows;
using P1_T4_Model;
using DependencyPropertyGenerator;

namespace AppAutofactory.View
{
    [DependencyProperty<bool>("EsProducte", DefaultValue = true, OnChanged = nameof(OnEsProducteChanged))]
    public partial class VeureItems : UserControl
    {
        public VeureItems()
        {
            InitializeComponent();
        }
        void OnEsProducteChanged(bool newValue)
        {
        }
        public void SetItemsList(List<Item> items)
        {
                lsvItems.ItemsSource = items;
        }

        private void lsvItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txbFiltreCodi_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnArbreComposicio_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAfegir_Click(object sender, RoutedEventArgs e)
        {

        }

        private void txbFiltreNom_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnInforme_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}