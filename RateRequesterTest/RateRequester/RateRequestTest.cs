using Microsoft.VisualStudio.TestTools.UnitTesting;
using RateRequester;

namespace TaxRequesterTest.TaxRequester
{
    [TestClass]
    public class RateRequestTest
        : Requester
    {
        private const string _cdiDataAsJson = "{\"conteudo\":[{\"DataReuniaoCopom\":\"2026-11-04T03:00:00Z\",\"Vies\""
            + ":\"n/a\",\"MetaSelic\":13.75}]}";
        private const string _ipcaDataAsJson = "{\"conteudo\":[{\"titulo\":\"INDICADOR_INFLACAO\",\"anoMeta\":2026.0,"
            + "\"taxaMeta\":3.0,\"margemErro\":1.5,\"taxaInflacao\":4.63,\"Acumulada\":3.59}]}";

        [TestMethod]
        public void ParseCDIDataFromJson()
        {
            CDIData cdiData = GetCDI(_cdiDataAsJson);
            Assert.IsTrue(cdiData is CDIData);
        }

        [TestMethod]
        public void ParseCDIRateFromJson()
        {
            CDIData cdiData = GetCDI(_cdiDataAsJson);
            Assert.IsTrue((cdiData.Rate - 7.65) < 0.001);
        }

        [TestMethod]
        public void GetCurrenteIPCARateFromJson()
        {
            IPCAData ipcaData = GetIPCA(_ipcaDataAsJson);
            Assert.AreEqual(ipcaData.Rate, 4,63);
        }
    }
}
