using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using P1_T4_DAOOracle;
using P1_T4_Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AppAutofactory
{
    public partial class GestorWindow : Window
    {
        private Producte _producteSeleccionat;
        private Producte _producteEdicio;
        private Componente _componentSeleccionat;
        private Componente _componentEdicio;
        private int modificantProd = 0;
        private int modificantComp = 0;

        private List<Item> _totsElsItems;
        private List<Proveidor> _totsElsProveidors;

        private byte[] _fotoProducte;
        private byte[] _fotoComponent;

        MyDBContext context = new MyDBContext();
        public GestorWindow()
        {
            InitializeComponent();
            CarregarDadesInicials();
            ConfigurarVistesItems();
            CarregarItems();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            veureProductesControl.btnAfegir.Click += viewProdAfegir_Click;
            veureComponentsControl.btnAfegir.Click += viewCompAfegir_Click;

            veureProductesControl.btnEditar.Click += viewProdEditar_Click;
            veureComponentsControl.btnEditar.Click += viewCompEditar_Click;

            veureProductesControl.btnArbreComposicio.Click += viewProdArbre_Click;
            veureComponentsControl.btnArbreComposicio.Click += viewCompArbre_Click;

            veureProductesControl.btnBorrar.Click += viewProdBorrar_Click;
            veureComponentsControl.btnBorrar.Click += viewCompBorrar_Click;

            veureProductesControl.btnInforme.Click += viewProdInforme_Click;
            veureComponentsControl.btnInforme.Click += viewCompInforme_Click;
        }

        private void viewCompInforme_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Només es poden generar informes per productes", "Atenció", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void viewProdInforme_Click(object sender, RoutedEventArgs e)
        {
            Producte seleccionat = veureProductesControl.lsvItems.SelectedItem as Producte;

            if (seleccionat == null)
            {
                MessageBox.Show("Si us plau, selecciona un producte de la llista per generar l'informe.", "Atenció", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                this.Cursor = System.Windows.Input.Cursors.Wait;
                await ServeiInformes.DescarregarInformeProducte(seleccionat.Codi);
            }
            finally
            {
                this.Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private void btnTancarSessio_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult resultat = MessageBox.Show("Estàs segur que vols tancar la sessió?",
                "Confirmació", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultat == MessageBoxResult.Yes)
            {
                MainWindow login = new MainWindow();
                this.Close();
                login.Show();
            }
        }

        #region Carregar dades i config

        private void ConfigurarVistesItems()
        {
            veureProductesControl.EsProducte = true;
            veureComponentsControl.EsProducte = false;
        }

        private void CarregarDadesInicials()
        {
            CarregarUnitatsMesura();
            CarregarProveidors();
        }

        private void CarregarItems()
        {
            try
            {
                OracleFactory.getUOW(uow =>
                {
                    List<Producte> productes = uow.DAOProducte.ObtenirProductes();
                    List<Componente> components = uow.DAOComponent.ObtenirComponents();

                    veureProductesControl.SetItemsList(productes.Cast<Item>().ToList());
                    veureComponentsControl.SetItemsList(components.Cast<Item>().ToList());

                    List<Item> totsElsItems = new List<Item>();
                    totsElsItems.AddRange(productes.Cast<Item>());
                    totsElsItems.AddRange(components.Cast<Item>());

                    _totsElsItems = totsElsItems;
                    cmbAfegirComponentsProd.ItemsSource = _totsElsItems;

                    uow.Commit();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los ítems: {ex.Message}", "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CarregarUnitatsMesura()
        {
            try
            {
                var unitatsDict = new Dictionary<UnitatMesura, string>
                {
                    { UnitatMesura.KG, "Kilogram" },
                    { UnitatMesura.LITRES, "Litre" },
                    { UnitatMesura.UNITAT, "Unitat" }
                };

                if (cmbUnitatMesura != null)
                {
                    cmbUnitatMesura.ItemsSource = unitatsDict.ToList();
                    cmbUnitatMesura.DisplayMemberPath = "Value";
                    cmbUnitatMesura.SelectedValuePath = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al carregar unitats de mesura: {ex.Message}");
            }
        }

        private void CarregarProveidors()
        {
            try
            {
                OracleFactory.getUOW(uow =>
                {
                    _totsElsProveidors = uow.DAOProveidor.ObtenirProveidors();

                    Dispatcher.Invoke(() =>
                    {
                        cmbProveidors.ItemsSource = _totsElsProveidors;
                        cmbProveidors.DisplayMemberPath = "RaoSocial";
                        cmbProveidors.SelectedValuePath = "Codi";
                    });
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error carregant proveidors: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Vista Items Producte

        private void viewProdAfegir_Click(object sender, RoutedEventArgs e)
        {
            modificantProd = 0;
            _producteSeleccionat = null;
            _producteEdicio = new Producte("", "", null, "", 0) { Composicio = new Dictionary<Item, int>() };
            _fotoProducte = null;

            NetejarFormulariProducte();
            lblModificantProd.Text = "INTRODUIR NOU PRODUCTE:";

            tabControlMain.SelectedIndex = 1;
        }

        private void viewProdEditar_Click(object sender, RoutedEventArgs e)
        {
            Producte prodSeleccionatCarregat = veureProductesControl.lsvItems.SelectedItem as Producte;

            if (prodSeleccionatCarregat == null)
            {
                MessageBox.Show("Selecciona un producte per editar.", "Informació", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            modificantProd = 1;
            try
            {
                Producte producteComplet = null;

                OracleFactory.getUOW(uow =>
                {
                    producteComplet = uow.DAOProducte.ObtenirProducte(prodSeleccionatCarregat.Codi);
                    uow.Commit();
                });

                if (producteComplet == null)
                {
                    MessageBox.Show("No s'ha pogut obtenir la informació completa del producte.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _producteSeleccionat = producteComplet;

                _producteEdicio = new Producte(
                    _producteSeleccionat.Codi,
                    _producteSeleccionat.Desc,
                    _producteSeleccionat.Foto,
                    _producteSeleccionat.Nom,
                    _producteSeleccionat.Stock
                );
                _producteEdicio.Composicio = new Dictionary<Item, Int32>(_producteSeleccionat.Composicio);

                txbCodi.Text = _producteEdicio.Codi;
                txbCodi.IsEnabled = false;
                txbNom.Text = _producteEdicio.Nom;
                txbStock.Text = _producteEdicio.Stock.ToString();
                txbDescripcio.Text = _producteEdicio.Desc;

                _fotoProducte = _producteEdicio.Foto;
                if (_fotoProducte != null && _fotoProducte.Length > 0)
                {
                    MostrarImatgeProducte(_fotoProducte);
                }

                EmplenarListBoxComp(_producteEdicio);

                lblModificantProd.Text = $"Modificant Producte: {_producteSeleccionat.Nom} (Codi: {_producteSeleccionat.Codi})";

                tabControlMain.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                txbErrorProd.Text = $"Error carregant dades del producte: {ex.Message}";
                NetejarFormulariProducte();
                modificantProd = 0;
            }
        }

        private void viewProdBorrar_Click(object sender, RoutedEventArgs e)
        {
            Producte seleccionat = veureProductesControl.lsvItems.SelectedItem as Producte;

            if (seleccionat == null)
            {
                MessageBox.Show("Selecciona un producte.");
                return;
            }

            if (MessageBox.Show($"Eliminar {seleccionat.Nom}?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    OracleFactory.getUOW(uow => {
                        uow.DAOProducte.EliminarProducte(seleccionat.Codi);
                        uow.Commit();
                    });
                    CarregarItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnEliminarCancelProducte_Click(object sender, RoutedEventArgs e)
        {
            NetejarFormulariProducte();
            lblModificantProd.Text = "INTRODUIR NOU PRODUCTE:";

            _producteSeleccionat = null;
            _producteEdicio = null;
            _fotoProducte = null;
            modificantProd = 0;

            tabControlMain.SelectedIndex = 0;
        }

        private void NetejarFormulariProducte()
        {
            txbCodi.Text = string.Empty;
            txbCodi.IsEnabled = true;
            txbNom.Text = string.Empty;
            txbStock.Text = string.Empty;
            txbDescripcio.Text = string.Empty;
            dgComposicio.ItemsSource = null;
            txbErrorProd.Text = string.Empty;

            txbFiltreComponent.Text = string.Empty;
            cmbAfegirComponentsProd.ItemsSource = _totsElsItems;
            cmbAfegirComponentsProd.SelectedIndex = -1;
            txbQuantitatComponent.Text = "1";

            btnAdjuntarImgProd.Content = "📝";
            btnAdjuntarImgProd.Background = Brushes.Transparent;
            _fotoProducte = null;
        }

        private void EmplenarListBoxComp(Producte producte)
        {
            dgComposicio.ItemsSource = producte.Composicio.ToList();
            dgComposicio.Items.Refresh();
        }

        private void viewProdArbre_Click(object sender, RoutedEventArgs e) {
            
            Producte seleccionat = veureProductesControl.lsvItems.SelectedItem as Producte;

            if (seleccionat == null)
            {
                MessageBox.Show("Si us plau, selecciona un producte de la llista per veure el seu arbre.",
                                "Atenció", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                ArbreWindow finestraArbre = new ArbreWindow(seleccionat, context);

                finestraArbre.Owner = this;

                finestraArbre.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en generar l'arbre: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Composició d'un producte

        private void btnAfegirComponent_Click(object sender, RoutedEventArgs e)
        {
            txbErrorProd.Text = "";
            var itemSeleccionat = cmbAfegirComponentsProd.SelectedItem as Item;

            if (itemSeleccionat == null)
            {
                txbErrorProd.Text = "Selecciona un ítem de la llista.";
                return;
            }

            if (!int.TryParse(txbQuantitatComponent.Text, out int quantitat) || quantitat <= 0)
            {
                txbErrorProd.Text = "Introdueix una quantitat vàlida (enter > 0).";
                return;
            }

            if (_producteEdicio == null)
            {
                if (modificantProd == 0)
                {
                    _producteEdicio = new Producte(txbCodi.Text.Trim(), txbDescripcio.Text.Trim(), null, txbNom.Text.Trim(), 0);
                    _producteEdicio.Composicio = new Dictionary<Item, int>();
                }
                else
                {
                    txbErrorProd.Text = "Error intern: Producte d'edició no inicialitzat.";
                    return;
                }
            }

            if (_producteEdicio.Composicio.ContainsKey(itemSeleccionat))
            {
                _producteEdicio.Composicio[itemSeleccionat] = quantitat;
            }
            else
            {
                _producteEdicio.Composicio.Add(itemSeleccionat, quantitat);
            }

            EmplenarListBoxComp(_producteEdicio);

            cmbAfegirComponentsProd.SelectedIndex = -1;
            txbQuantitatComponent.Text = "1";
            txbFiltreComponent.Text = string.Empty;
        }

        private void btnEliminarComponent_Click(object sender, RoutedEventArgs e)
        {
            txbErrorProd.Text = "";
            Producte producteActual = _producteEdicio;

            if (producteActual == null || producteActual.Composicio == null)
            {
                txbErrorProd.Text = "No hi ha cap producte en edició o sense components.";
                return;
            }

            if (dgComposicio.SelectedItem is KeyValuePair<Item, int> selectedPair)
            {
                Item itemAEliminar = selectedPair.Key;
                producteActual.Composicio.Remove(itemAEliminar);
                EmplenarListBoxComp(producteActual);
            }
            else
            {
                txbErrorProd.Text = "Selecciona un component per eliminar.";
            }
        }

        private void txbFiltreComponent_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_totsElsItems == null) return;

            string filtre = txbFiltreComponent.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(filtre))
            {
                cmbAfegirComponentsProd.ItemsSource = _totsElsItems;
            }
            else
            {
                var itemsFiltrats = _totsElsItems
                    .Where(i => i.Nom.ToLower().Contains(filtre) || i.Codi.ToLower().Contains(filtre))
                    .ToList();

                cmbAfegirComponentsProd.ItemsSource = itemsFiltrats;
            }

            cmbAfegirComponentsProd.SelectedIndex = -1;
        }

        #endregion

        #region Imatges Producte

        private void btnAdjuntarImgProd_Click(object sender, RoutedEventArgs e)
        {
            txbErrorProd.Text = "";
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Selecciona una imatge per al producte";
            dlg.Filter = "Imatge (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _fotoProducte = File.ReadAllBytes(dlg.FileName);
                    MostrarImatgeProducte(_fotoProducte);
                }
                catch (Exception ex)
                {
                    txbErrorProd.Text = $"Error carregant la imatge: {ex.Message}";
                }
            }
        }

        private void MostrarImatgeProducte(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
            {
                btnAdjuntarImgProd.Content = "📝";
                btnAdjuntarImgProd.Background = Brushes.Transparent;
                return;
            }

            try
            {
                BitmapImage bitmap = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }

                ImageBrush imageBrush = new ImageBrush(bitmap);
                imageBrush.Stretch = Stretch.UniformToFill;
                btnAdjuntarImgProd.Background = imageBrush;
                btnAdjuntarImgProd.Content = "";
            }
            catch (Exception ex)
            {
                txbErrorProd.Text = $"Error mostrant la imatge: {ex.Message}";
            }
        }

        #endregion

        #region Guardar Producte

        private void btnIntroduirProducte_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarFormulariProducte()) { return; }

            Producte producteAGuardar;
            string codiActual;
            bool esModificacio = (modificantProd == 1);

            try
            {
                string codi = txbCodi.Text.Trim();
                string nom = txbNom.Text.Trim();
                string desc = txbDescripcio.Text.Trim();
                double stock = double.Parse(txbStock.Text);

                if (esModificacio)
                {
                    producteAGuardar = _producteEdicio;
                    codiActual = _producteSeleccionat.Codi;

                    producteAGuardar.Nom = nom;
                    producteAGuardar.Desc = desc;
                    producteAGuardar.Stock = stock;
                    producteAGuardar.Foto = _fotoProducte;

                    OracleFactory.getUOW(uow =>
                    {
                        uow.DAOProducte.ModificarProducte(codiActual, producteAGuardar);
                        uow.Commit();
                    });

                    MessageBox.Show("Producte modificat correctament.", "Èxit");
                }
                else
                {
                    producteAGuardar = _producteEdicio ?? new Producte(codi, desc, _fotoProducte, nom, stock) { Composicio = new Dictionary<Item, int>() };

                    producteAGuardar.Codi = codi;
                    producteAGuardar.Nom = nom;
                    producteAGuardar.Desc = desc;
                    producteAGuardar.Stock = stock;
                    producteAGuardar.Foto = _fotoProducte;
                    codiActual = codi;

                    OracleFactory.getUOW(uow =>
                    {
                        uow.DAOProducte.AfegirProducte(producteAGuardar);

                        foreach (var kvp in producteAGuardar.Composicio)
                        {
                            uow.DAOProducte.AfegirItemComp(kvp.Key, codiActual, kvp.Value);
                        }

                        uow.Commit();
                    });

                    MessageBox.Show("Producte introduït correctament.", "Èxit");
                }

                NetejarFormulariProducte();
                lblModificantProd.Text = "INTRODUIR NOU PRODUCTE:";
                modificantProd = 0;
                _producteSeleccionat = null;
                _producteEdicio = null;
                _fotoProducte = null;
                CarregarItems();
            }
            catch (FormatException)
            {
                txbErrorProd.Text = "Assegura't que el 'Stock' sigui un número vàlid.";
            }
            catch (Exception ex)
            {
                txbErrorProd.Text = $"Error en l'operació: {ex.Message}";
            }
        }

        private bool ValidarFormulariProducte()
        {
            txbErrorProd.Text = "";
            if (string.IsNullOrWhiteSpace(txbCodi.Text) && modificantProd == 0)
            {
                txbErrorProd.Text = "El codi és obligatori per a nous productes.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbNom.Text))
            {
                txbErrorProd.Text = "El nom és obligatori.";
                return false;
            }
            if (!double.TryParse(txbStock.Text, out _))
            {
                txbErrorProd.Text = "El stock ha de ser un número vàlid.";
                return false;
            }

            return true;
        }

        #endregion

        #region Vista Items Component

        private void viewCompAfegir_Click(object sender, RoutedEventArgs e)
        {
            modificantComp = 0;
            _componentSeleccionat = null;
            _componentEdicio = new Componente("", "", null, "", 0, "", UnitatMesura.UNITAT);
            _componentEdicio.Proveidors = new Dictionary<Proveidor, decimal>();
            _fotoComponent = null;

            NetejarFormulariComponent();
            lblModificantComp.Text = "INTRODUIR NOU COMPONENT:";

            tabControlMain.SelectedIndex = 2;
        }

        private void viewCompEditar_Click(object sender, RoutedEventArgs e)
        {
            Componente compSeleccionatCarregat = veureComponentsControl.lsvItems.SelectedItem as Componente;

            if (compSeleccionatCarregat == null)
            {
                MessageBox.Show("Selecciona un component per editar.", "Informació", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            modificantComp = 1;
            try
            {
                Componente componentComplet = null;

                OracleFactory.getUOW(uow =>
                {
                    componentComplet = uow.DAOComponent.ObtenirComponent(compSeleccionatCarregat.Codi);
                    uow.Commit();
                });

                if (componentComplet == null)
                {
                    MessageBox.Show("No s'ha pogut obtenir la informació completa del component.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _componentSeleccionat = componentComplet;

                _componentEdicio = new Componente(
                    _componentSeleccionat.Codi,
                    _componentSeleccionat.Desc,
                    _componentSeleccionat.Foto,
                    _componentSeleccionat.Nom,
                    _componentSeleccionat.Stock,
                    _componentSeleccionat.CodiFabricant,
                    _componentSeleccionat.Um
                );
                _componentEdicio.PreuMig = _componentSeleccionat.PreuMig;
                _componentEdicio.Proveidors = new Dictionary<Proveidor, decimal>(_componentSeleccionat.Proveidors);

                txbCodiComponent.Text = _componentEdicio.Codi;
                txbCodiComponent.IsEnabled = false;
                txbNomComponent.Text = _componentEdicio.Nom;
                txbStockComponent.Text = _componentEdicio.Stock.ToString();
                txbCodiFabricant.Text = _componentEdicio.CodiFabricant;
                txbDescripcioComp.Text = _componentEdicio.Desc;

                var unitatItem = ((List<KeyValuePair<UnitatMesura, string>>)cmbUnitatMesura.ItemsSource)
                    .FirstOrDefault(kvp => kvp.Key == _componentEdicio.Um);
                cmbUnitatMesura.SelectedItem = unitatItem;

                _fotoComponent = _componentEdicio.Foto;
                if (_fotoComponent != null && _fotoComponent.Length > 0)
                {
                    MostrarImatgeComponent(_fotoComponent);
                }

                EmplenarDataGridProveidors(_componentEdicio);

                lblModificantComp.Text = $"Modificant Component: {_componentSeleccionat.Nom} (Codi: {_componentSeleccionat.Codi})";

                tabControlMain.SelectedIndex = 2;
            }
            catch (Exception ex)
            {
                txbErrorComp.Text = $"Error carregant dades del component: {ex.Message}";
                NetejarFormulariComponent();
                modificantComp = 0;
            }
        }

        private void viewCompBorrar_Click(object sender, RoutedEventArgs e)
        {
            Componente seleccionat = veureComponentsControl.lsvItems.SelectedItem as Componente;

            if (seleccionat == null)
            {
                MessageBox.Show("Selecciona un component.");
                return;
            }

            if (MessageBox.Show($"Eliminar {seleccionat.Nom}?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    OracleFactory.getUOW(uow => {
                        uow.DAOComponent.EliminarComponent(seleccionat.Codi);
                        uow.Commit();
                    });
                    CarregarItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnEliminarCancelComponent_Click(object sender, RoutedEventArgs e)
        {
            NetejarFormulariComponent();
            lblModificantComp.Text = "INTRODUIR NOU COMPONENT:";

            _componentSeleccionat = null;
            _componentEdicio = null;
            _fotoComponent = null;
            modificantComp = 0;

            tabControlMain.SelectedIndex = 0;
        }

        private void NetejarFormulariComponent()
        {
            txbCodiComponent.Text = string.Empty;
            txbCodiComponent.IsEnabled = true;
            txbNomComponent.Text = string.Empty;
            txbDescripcioComp.Text = string.Empty;
            txbStockComponent.Text = string.Empty;
            txbCodiFabricant.Text = string.Empty;
            cmbUnitatMesura.SelectedIndex = -1;
            dgProveidors.ItemsSource = null;
            txbErrorComp.Text = string.Empty;

            txbCercaProveidor.Text = string.Empty;
            cmbProveidors.ItemsSource = _totsElsProveidors;
            cmbProveidors.SelectedIndex = -1;
            txbPreuUnitari.Text = string.Empty;

            btnAdjuntarImgComp.Content = "📝";
            btnAdjuntarImgComp.Background = Brushes.Transparent;
            _fotoComponent = null;
        }

        private void EmplenarDataGridProveidors(Componente component)
        {
            dgProveidors.ItemsSource = component.Proveidors.ToList();
            dgProveidors.Items.Refresh();
        }

        private void viewCompArbre_Click(object sender, RoutedEventArgs e) { }

        #endregion

        #region Gestió de Proveidors

        private void btnAfegirProveidor_Click(object sender, RoutedEventArgs e)
        {
            txbErrorComp.Text = "";
            var proveidorSeleccionat = cmbProveidors.SelectedItem as Proveidor;

            if (proveidorSeleccionat == null)
            {
                txbErrorComp.Text = "Selecciona un proveïdor.";
                return;
            }

            if (!decimal.TryParse(txbPreuUnitari.Text, out decimal preu) || preu <= 0)
            {
                txbErrorComp.Text = "Introdueix un preu vàlid (> 0).";
                return;
            }

            if (_componentEdicio == null)
            {
                if (modificantComp == 0)
                {
                    _componentEdicio = new Componente(txbCodiComponent.Text.Trim(), "", null, txbNomComponent.Text.Trim(), 0, txbCodiFabricant.Text.Trim(), UnitatMesura.UNITAT);
                    _componentEdicio.Proveidors = new Dictionary<Proveidor, decimal>();
                }
                else
                {
                    txbErrorComp.Text = "Error: Component no inicialitzat.";
                    return;
                }
            }

            if (_componentEdicio.Proveidors.ContainsKey(proveidorSeleccionat))
            {
                _componentEdicio.Proveidors[proveidorSeleccionat] = preu;
            }
            else
            {
                _componentEdicio.Proveidors.Add(proveidorSeleccionat, preu);
            }

            EmplenarDataGridProveidors(_componentEdicio);

            cmbProveidors.SelectedIndex = -1;
            txbPreuUnitari.Text = string.Empty;
            txbCercaProveidor.Text = string.Empty;
        }

        private void btnEliminarProveidor_Click(object sender, RoutedEventArgs e)
        {
            txbErrorComp.Text = "";
            Componente componentActual = _componentEdicio;

            if (componentActual == null || componentActual.Proveidors == null)
            {
                txbErrorComp.Text = "No hi ha cap component en edició.";
                return;
            }

            if (dgProveidors.SelectedItem is KeyValuePair<Proveidor, decimal> selectedPair)
            {
                Proveidor proveidorAEliminar = selectedPair.Key;
                componentActual.Proveidors.Remove(proveidorAEliminar);
                EmplenarDataGridProveidors(componentActual);
            }
            else
            {
                txbErrorComp.Text = "Selecciona un proveïdor per eliminar.";
            }
        }

        private void txbCercaProveidor_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_totsElsProveidors == null) return;

            string filtre = txbCercaProveidor.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(filtre))
            {
                cmbProveidors.ItemsSource = _totsElsProveidors;
            }
            else
            {
                var proveidorsFiltrats = _totsElsProveidors
                    .Where(p => p.RaoSocial.ToLower().Contains(filtre) || p.Codi.ToLower().Contains(filtre))
                    .ToList();

                cmbProveidors.ItemsSource = proveidorsFiltrats;
            }

            cmbProveidors.SelectedIndex = -1;
        }

        #endregion

        #region Imatges Component

        private void btnAdjuntarImgComp_Click(object sender, RoutedEventArgs e)
        {
            txbErrorComp.Text = "";
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Selecciona una imatge per al component";
            dlg.Filter = "Imatge (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _fotoComponent = File.ReadAllBytes(dlg.FileName);
                    MostrarImatgeComponent(_fotoComponent);
                }
                catch (Exception ex)
                {
                    txbErrorComp.Text = $"Error carregant la imatge: {ex.Message}";
                }
            }
        }

        private void MostrarImatgeComponent(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
            {
                btnAdjuntarImgComp.Content = "📝";
                btnAdjuntarImgComp.Background = Brushes.Transparent;
                return;
            }

            try
            {
                BitmapImage bitmap = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }

                ImageBrush imageBrush = new ImageBrush(bitmap);
                imageBrush.Stretch = Stretch.UniformToFill;
                btnAdjuntarImgComp.Background = imageBrush;
                btnAdjuntarImgComp.Content = "";
            }
            catch (Exception ex)
            {
                txbErrorComp.Text = $"Error mostrant la imatge: {ex.Message}";
            }
        }

        #endregion

        #region Guardar Component a la BD

        private void btnIntroduirComponent_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarFormulariComponent()) { return; }

            Componente componentAGuardar;
            string codiActual;
            bool esModificacio = (modificantComp == 1);

            try
            {
                string codi = txbCodiComponent.Text.Trim();
                string nom = txbNomComponent.Text.Trim();
                double stock = double.Parse(txbStockComponent.Text);
                string codiFabricant = txbCodiFabricant.Text.Trim();
                string desc = txbDescripcioComp.Text.Trim();

                var unitatSeleccionada = (KeyValuePair<UnitatMesura, string>)cmbUnitatMesura.SelectedItem;
                UnitatMesura um = unitatSeleccionada.Key;

                if (esModificacio)
                {
                    componentAGuardar = _componentEdicio;
                    codiActual = _componentSeleccionat.Codi;

                    componentAGuardar.Nom = nom;
                    componentAGuardar.Stock = stock;
                    componentAGuardar.CodiFabricant = codiFabricant;
                    componentAGuardar.Um = um;
                    componentAGuardar.Desc = desc;
                    componentAGuardar.Foto = _fotoComponent;

                    OracleFactory.getUOW(uow =>
                    {
                        uow.DAOComponent.ModificarComponent(codiActual, componentAGuardar);

                        uow.DAOComponent.EliminarTotsElsProveidors(codiActual);

                        foreach (var kvp in componentAGuardar.Proveidors)
                        {
                            uow.DAOComponent.AfegirProveidor(codiActual, kvp.Key, kvp.Value);
                        }

                        uow.Commit();
                    });

                    MessageBox.Show("Component modificat correctament.", "Èxit");
                }
                else
                {
                    componentAGuardar = _componentEdicio ?? new Componente(codi, desc, _fotoComponent, nom, stock, codiFabricant, um);
                    componentAGuardar.Proveidors = componentAGuardar.Proveidors ?? new Dictionary<Proveidor, decimal>();

                    componentAGuardar.Codi = codi;
                    componentAGuardar.Nom = nom;
                    componentAGuardar.Stock = stock;
                    componentAGuardar.CodiFabricant = codiFabricant;
                    componentAGuardar.Um = um;
                    componentAGuardar.Foto = _fotoComponent;
                    componentAGuardar.Desc = desc;
                    codiActual = codi;

                    OracleFactory.getUOW(uow =>
                    {
                        uow.DAOComponent.AfegirComponent(componentAGuardar);
                        uow.Commit();
                    });

                    MessageBox.Show("Component introduït correctament.", "Èxit");
                }

                NetejarFormulariComponent();
                lblModificantComp.Text = "INTRODUIR NOU COMPONENT:";
                modificantComp = 0;
                _componentSeleccionat = null;
                _componentEdicio = null;
                _fotoComponent = null;
                CarregarItems();
            }
            catch (FormatException)
            {
                txbErrorComp.Text = "El 'Stock' ha de ser un número vàlid.";
            }
            catch (Exception ex)
            {
                txbErrorComp.Text = $"Error en l'operació: {ex.Message}";
            }
        }

        private bool ValidarFormulariComponent()
        {
            txbErrorComp.Text = "";
            if (string.IsNullOrWhiteSpace(txbCodiComponent.Text) && modificantComp == 0)
            {
                txbErrorComp.Text = "El codi és obligatori.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbNomComponent.Text))
            {
                txbErrorComp.Text = "El nom és obligatori.";
                return false;
            }
            if (!double.TryParse(txbStockComponent.Text, out _))
            {
                txbErrorComp.Text = "El stock ha de ser un número.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txbCodiFabricant.Text))
            {
                txbErrorComp.Text = "El codi de fabricant és obligatori.";
                return false;
            }
            if (cmbUnitatMesura.SelectedIndex == -1)
            {
                txbErrorComp.Text = "Selecciona una unitat de mesura.";
                return false;
            }

            return true;
        }

        #endregion

        #region Metodos vacios

        private void cmbUnitatMesura_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void cmbProveidors_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void chkModificarProducte_Checked(object sender, RoutedEventArgs e) { }
        private void txbCercaProducteIntr_TextChanged(object sender, TextChangedEventArgs e) { }
        private void cmbCercaProducteIntr_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void veureProductesControl_Loaded(object sender, RoutedEventArgs e) { }
        private void btnAfegirItem_Click(object sender, RoutedEventArgs e) { }

        #endregion


    }
}