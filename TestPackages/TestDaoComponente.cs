using P1_T4_DAOOracle;
using P1_T4_IDAO;
using P1_T4_Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Test_Packages;

[TestClass]
public class TestDaoComponente
{
    [TestMethod]
    public void TestObtenirComponents()
    {
        OracleFactory.getUOW(uow =>
        {
            // Obtenim tots els components
            List<Componente> components = uow.DAOComponent.ObtenirComponents();

            // Comprovem que la llista no és nul·la ni buida
            Assert.IsNotNull(components, "La llista de components no hauria de ser nul·la.");
            Assert.IsTrue(components.Count > 0, "No s'han trobat components a la base de dades.");

            // Verifiquem que el primer component té dades correctes
            Componente primer = components[0];
            Assert.IsFalse(string.IsNullOrEmpty(primer.Codi), "El codi del component no hauria d'estar buit.");
            Assert.IsFalse(string.IsNullOrEmpty(primer.Nom), "El nom del component no hauria d'estar buit.");
            Assert.IsTrue(primer.Stock >= 0, "El stock no pot ser negatiu.");
        });
    }

    [TestMethod]
    public void TestObtenirComponentPerCodi()
    {
        OracleFactory.getUOW(uow =>
        {
            string codi = "IT001";

            Componente c = uow.DAOComponent.ObtenirComponent(codi);

            // Comprovem que el component existeix
            Assert.IsNotNull(c, $"No s'ha trobat cap component amb el codi {codi}.");

            if (c != null)
            {
                Assert.AreEqual(codi, c.Codi, "El codi no coincideix.");
                Assert.IsFalse(string.IsNullOrEmpty(c.Nom), "El nom no hauria d'estar buit.");
            }

            uow.Commit();
        });
    }

    [TestMethod]
    public void TestAfegirComponent()
    {
        string codiTest = "CP99";

        OracleFactory.getUOW(uow =>
        {
            Componente nou = new Componente(codiTest, "Test Desc", null, "Component Test", 50, "FAB01", UnitatMesura.UNITAT);

            // Afegim el component
            uow.DAOComponent.AfegirComponent(nou);

            OracleFactory.getUOW(uow2 =>
            {
                Componente guardat = uow2.DAOComponent.ObtenirComponent(codiTest);
                Assert.IsNotNull(guardat, "El component no s'ha guardat correctament.");
                Assert.AreEqual(codiTest, guardat.Codi);
                Assert.AreEqual("Component Test", guardat.Nom);
            });
        });
    }
}