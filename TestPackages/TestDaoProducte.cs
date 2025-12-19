using P1_T4_DAOOracle;
using P1_T4_IDAO;
using P1_T4_Model;

namespace Test_Packages;

[TestClass]
public class TestDaoProducte
{
    [TestMethod]
    public void TestObtenirProductes()
    {
        OracleFactory.getUOW(uow =>
        {
            //Obtenim tots els productes
            List<Producte> productes = uow.DAOProducte.ObtenirProductes();

            //Comprovem que la llista no és nul·la ni buida
            Assert.IsNotNull(productes, "La llista de productes no hauria de ser nul·la.");
            Assert.IsTrue(productes.Count > 0, "No s'han trobat productes a la base de dades.");

            //Verificam que el primer producte té dades correctes
            Producte primer = productes[0];
            Assert.IsFalse(string.IsNullOrEmpty(primer.Codi), "El codi del producte no hauria d'estar buit.");
            Assert.IsFalse(string.IsNullOrEmpty(primer.Nom), "El nom del producte no hauria d'estar buit.");
            Assert.IsTrue(primer.Stock >= 0, "El stock no pot ser negatiu.");

            //Confirmem la transacció
            uow.Commit();
        });
    }

    [TestMethod]
    public void TestObtenirProductePerCodi()
    {
        OracleFactory.getUOW(uow =>
        {
            //Seleccionem un codi conegut existent (ajusta segons les dades reals)
            string codi = "IT009";

            //Obtenim el producte pel codi
            Producte p = uow.DAOProducte.ObtenirProducte(codi);

            //Comprovem que el producte existeix
            Assert.IsNotNull(p, $"No s'ha trobat cap producte amb el codi {codi}.");

            if (p != null)
            {
                //Verifiquem que les dades estan correctament carregades
                Assert.AreEqual(codi, p.Codi, "El codi no coincideix.");
                Assert.IsFalse(string.IsNullOrEmpty(p.Nom), "El nom no hauria d'estar buit.");
                Assert.IsTrue(p.Stock >= 0, "El stock no pot ser negatiu.");
            }

            //Confirmem la transacció
            uow.Commit();
        });
    }

    [TestMethod]
    public void TestAfegirProducte()
    {
        OracleFactory.getUOW(uow =>
        {
            //Creem un nou producte
            Producte producteNou = new Producte("PR99", "Producte de prova", null , "Producte Test", 100);

            //Afegim el producte
            uow.DAOProducte.AfegirProducte(producteNou);

            //Confirmem la transacció
            uow.Commit();

            //Verifiquem que s'ha creat correctament buscant-lo
            OracleFactory.getUOW(uow2 =>
            {
                Producte producteGuardat = uow2.DAOProducte.ObtenirProducte("PR99");
                Assert.IsNotNull(producteGuardat, "El producte no s'ha guardat correctament.");
                Assert.AreEqual("PR99", producteGuardat.Codi, "El codi no coincideix.");
                Assert.AreEqual("Producte Test", producteGuardat.Nom, "El nom no coincideix.");
                Assert.AreEqual(100, producteGuardat.Stock, "El stock no coincideix.");

                uow2.Commit();
            });
        });
    }
}
