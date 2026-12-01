using Newtonsoft.Json;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace TaxRequester
{
    public class Requester
    {
        public CDIData GetCDI()
        {
            string responseContent = RequestData(app.Default.CDIEndpoint);
            string cdiAsJson = CDIData.FormatResponse(responseContent);
            return GetCDI(cdiAsJson);
        }
        protected CDIData GetCDI(string cdiAsJson)
        {
            return JsonConvert.DeserializeObject<CDIData>(cdiAsJson);
        }

        public IPCAData? GetIPCA()
        {
            string responseContent = RequestData(app.Default.IPCAEndpoint);
            string ipcaAsJson = IPCAData.FormatResponse(responseContent);
            return GetIPCA(ipcaAsJson);
        }
        protected IPCAData GetIPCA(string ipcaAsJson)
        {
            return JsonConvert.DeserializeObject<IPCAData>(ipcaAsJson);
        }
        private string RequestData(string endpoint)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback += AllowCertificate;
            using (WebClient client = new WebClient())
            {
                client.Headers.Add(
                    "user-agent",
                    "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                client.Headers.Add("Content-type:text/html; charset=utf-8");
                try
                {
                    using (StreamReader reader = new StreamReader(client.OpenRead(endpoint)))
                    {
                        return reader.ReadToEnd();
                    }
                }
                catch (WebException ex)
                {
                    //TODO log
                    Console.WriteLine(ex);
                    return ex.Message;
                }
            }
        }

        private bool AllowCertificate(
            object sender,
            X509Certificate cert,
            X509Chain chain,
            SslPolicyErrors error)
        {
            return true;
        }
    }
}
