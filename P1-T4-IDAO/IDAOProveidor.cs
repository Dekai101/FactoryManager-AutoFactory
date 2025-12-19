using System.ComponentModel;
using P1_T4_Model;

namespace P1_T4_IDAO
{
    public interface IDAOProveidor
    {
        /// <summary>
        /// Obté un proveïdor per codi
        /// </summary>
        /// <param name="codi">Codi del proveïdor</param>
        /// <returns>Proveïdor o null si no existeix</returns>
        Proveidor ObtenirProveidor(String codi);

        /// <summary>
        /// Obté tots els proveïdors
        /// </summary>
        /// <returns>Llista de proveïdors</returns>
        List<Proveidor> ObtenirProveidors();

    }
}
