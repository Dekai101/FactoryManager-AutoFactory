using P1_T4_DAOOracle;
using P1_T4_IDAO;
using P1_T4_Model;

namespace Test_Packages
{
    [TestClass]
    public sealed class TestDaoProveidor
    {
        [TestMethod]
        public void TestSelectAll()
        {
            OracleFactory.getUOW(uow =>
            {
                //Obtenim tots els proveïdors
                List<Proveidor> proveidors = uow.DAOProveidor.ObtenirProveidors();

                //Comprovem que la llista no és nul·la ni buida
                Assert.IsNotNull(proveidors, "La llista de proveïdors no hauria de ser nul·la.");
                Assert.IsTrue(proveidors.Count > 0, "No s'han trobat proveïdors a la base de dades.");

                //Mostrem dades d'exemple per verificar
                Proveidor primer = proveidors[0];
                Assert.IsFalse(string.IsNullOrEmpty(primer.Codi), "El codi del proveïdor no hauria d'estar buit.");
                Assert.IsFalse(string.IsNullOrEmpty(primer.RaoSocial), "La raó social no hauria d'estar buida.");
                Assert.IsNotNull(primer.Municipi, "El municipi no hauria de ser nul·l.");
                Assert.IsNotNull(primer.Provincia, "La província no hauria de ser nul·la.");

                //Confirmem la transacció (encara que no hi hagi canvis)
                uow.Commit();
            });
        }

        [TestMethod]
        public void TestSelectByCode()
        {
            OracleFactory.getUOW(uow =>
            {
                //Seleccionem un codi conegut existent (ajusta segons les dades reals)
                string codi = "PV01";

                //Obtenim el proveïdor pel codi
                Proveidor p = uow.DAOProveidor.ObtenirProveidor(codi);

                //Comprovem que el proveïdor existeix
                Assert.IsNotNull(p, $"No s'ha trobat cap proveïdor amb el codi {codi}.");

                if (p != null)
                {
                    //Verifiquem que les dades estan correctament carregades
                    Assert.AreEqual(codi, p.Codi, "El codi no coincideix.");
                    Assert.IsFalse(string.IsNullOrEmpty(p.RaoSocial), "La raó social no hauria d'estar buida.");
                    Assert.IsFalse(string.IsNullOrEmpty(p.Cif), "El CIF no hauria d'estar buit.");
                    Assert.IsNotNull(p.Municipi, "El municipi no hauria de ser nul·l.");
                    Assert.IsNotNull(p.Provincia, "La província no hauria de ser nul·la.");
                }

                //Confirmem la transacció
                uow.Commit();
            });
        }

        [TestMethod]
        public void TestSelectByCodeInvalid()
        {
            OracleFactory.getUOW(uow =>
            {
                //Intentem obtenir un proveïdor amb un codi que no existeix
                string codiInvalid = "PV_NO_EXISTEIX";
                Proveidor p = uow.DAOProveidor.ObtenirProveidor(codiInvalid);

                //Hauria de retornar nul
                Assert.IsNull(p, $"S'esperava null per al codi inexistent {codiInvalid}.");

                uow.Commit();
            });
        }
    }
}
