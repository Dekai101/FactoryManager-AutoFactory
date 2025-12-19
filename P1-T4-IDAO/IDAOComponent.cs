using P1_T4_Model;

namespace P1_T4_IDAO
{
    public interface IDAOComponente
    {
        /// <summary>
        /// Afegeix un component
        /// </summary>
        /// <param name="component">Component a afegir</param>
        void AfegirComponent(Componente component);

        /// <summary>
        /// Afegeix un proveïdor a un component
        /// </summary>
        /// <param name="codiComponent">Codi del component</param>
        /// <param name="proveidor">Proveïdor a afegir</param>
        /// <param name="preu">Preu ofert pel proveïdor</param>
        void AfegirProveidor(String codiComponent, Proveidor proveidor, decimal preu);

        /// <summary>
        /// Elimina un component
        /// </summary>
        /// <param name="codi">Codi del component a eliminar</param>
        void EliminarComponent(String codi);

        /// <summary>
        /// Elimina un proveïdor d'un component
        /// </summary>
        /// <param name="codiComponent">Codi del component</param>
        /// <param name="codiProveidor">Codi del proveïdor</param>
        void EliminarProveidor(String codiComponent, String codiProveidor);

        /// <summary>
        /// Modifica un component
        /// </summary>
        /// <param name="codi">Codi del component</param>
        /// <param name="componentNou">Component amb les dades actualitzades</param>
        void ModificarComponent(String codi, Componente componentNou);

        /// <summary>
        /// Obté un component per codi
        /// </summary>
        /// <param name="codi">Codi del component</param>
        /// <returns>Component o null si no existeix</returns>
        Componente ObtenirComponent(String codi);

        /// <summary>
        /// Obté tots els components
        /// </summary>
        /// <returns>Llista de components</returns>
        List<Componente> ObtenirComponents();

        /// <summary>
        /// Obté els proveïdors d'un component
        /// </summary>
        /// <param name="codiComponent">Codi del component</param>
        /// <returns>Diccionari de proveïdors i preus</returns>
        Dictionary<Proveidor, decimal> ObtenirProveidorsComponent(String codiComponent);

        /// <summary>
        /// Actualitza el preu mig d'un component
        /// </summary>
        /// <param name="codi">Codi del component</param>
        void ActualitzarPreuMig(String codi);
        void EliminarTotsElsProveidors(String codi);
    }
}
