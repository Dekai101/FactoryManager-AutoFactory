using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using P1_T4_Model;

namespace AppAutofactory.View
{
    public partial class VeureItems : UserControl
    {
        // Declarem la propietat de forma nativa per evitar conflictes amb generadors
        public static readonly DependencyProperty EsProducteProperty =
            DependencyProperty.Register(
                "EsProducte",
                typeof(bool),
                typeof(VeureItems),
                new PropertyMetadata(true, OnEsProducteChangedStatic));

        public bool EsProducte
        {
            get { return (bool)GetValue(EsProducteProperty); }
            set { SetValue(EsProducteProperty, value); }
        }

        public VeureItems()
        {
            InitializeComponent();
        }

        private static void OnEsProducteChangedStatic(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (VeureItems)d;
            control.OnEsProducteChanged((bool)e.NewValue);
        }

        private void OnEsProducteChanged(bool newValue)
        {
        }

        public void SetItemsList(List<Item> items)
        {
            lsvItems.ItemsSource = items;
        }

        // Esdeveniments buits per evitar errors de compilació al XAML
        private void lsvItems_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void txbFiltreCodi_TextChanged(object sender, TextChangedEventArgs e) { }
        private void txbFiltreNom_TextChanged(object sender, TextChangedEventArgs e) { }
        private void btnAfegir_Click(object sender, RoutedEventArgs e) { }
        private void btnEditar_Click(object sender, RoutedEventArgs e) { }
        private void btnBorrar_Click(object sender, RoutedEventArgs e) { }
        private void btnArbreComposicio_Click(object sender, RoutedEventArgs e) { }
        private void btnInforme_Click(object sender, RoutedEventArgs e) { }
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) { }
    }
}