using P1_T4_Model;

namespace P1_T4_IDAO
{
    public interface IDAOProducte
    {
        /// <summary>
        /// Afegeix un item a la composició d'un producte
        /// </summary>
        /// <param name="item">Item a afegir</param>
        /// <param name="codiProd">Codi del producte</param>
        /// <param name="quantitat">Quantitat de l'item</param>
        void AfegirItemComp(Item item, String codiProd, int quantitat);

        /// <summary>
        /// Afegeix un nou producte
        /// </summary>
        /// <param name="producte">Producte a afegir</param>
        void AfegirProducte(Producte producte);

        /// <summary>
        /// Elimina un item de la composició d'un producte
        /// </summary>
        /// <param name="codiItem">Codi del item</param>
        /// <param name="codiProd">Codi del producte</param>
        void EliminarItemComp(String codiItem, String codiProd);

        /// <summary>
        /// Elimina un producte
        /// </summary>
        /// <param name="codi">Codi del producte a eliminar</param>
        void EliminarProducte(String codi);

        /// <summary>
        /// Modifica un producte existent
        /// </summary>
        /// <param name="codi">Codi del producte</param>
        /// <param name="producteNou">Producte amb les dades actualitzades</param>
        void ModificarProducte(String codi, Producte producteNou);

        /// <summary>
        /// Obté un producte per codi
        /// </summary>
        /// <param name="codi">Codi del producte</param>
        /// <returns>Producte o null si no existeix</returns>
        Producte ObtenirProducte(String codi);

        /// <summary>
        /// Obté tots els productes
        /// </summary>
        /// <returns>Llista de productes</returns>
        List<Producte> ObtenirProductes();

        /// <summary>
        /// Obté la composició d'un producte
        /// </summary>
        /// <param name="codiProd">Codi del producte</param>
        /// <returns>Diccionari amb items i quantitats</returns>
        Dictionary<Item, int> ObtenirComposicio(String codiProd);
    }
}
