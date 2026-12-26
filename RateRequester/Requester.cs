using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace RateRequester;

public class Requester
{
    private readonly ILogger<Requester> _logger;
    public Requester(ILogger<Requester> logger)
    {
        _logger = logger;
    }
    public CDIData? GetCDI()
    {
        string responseContent = RequestData(app.Default.CDIEndpoint);
        if (string.IsNullOrEmpty(responseContent))
        {
            return null;
        }
        string cdiAsJson = CDIData.FormatResponse(responseContent);
        return GetCDI(cdiAsJson);
    }
    protected CDIData GetCDI(string cdiAsJson)
    {
        return JsonConvert.DeserializeObject<CDIData>(cdiAsJson) ?? new CDIData();
    }

    public IPCAData? GetIPCA()
    {
        string responseContent = RequestData(app.Default.IPCAEndpoint);
        if(string.IsNullOrEmpty(responseContent))
        {
            return null;
        }
        string ipcaAsJson = IPCAData.FormatResponse(responseContent);
        return GetIPCA(ipcaAsJson);
    }
    protected IPCAData GetIPCA(string ipcaAsJson)
    {
        return JsonConvert.DeserializeObject<IPCAData>(ipcaAsJson) ?? new IPCAData();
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
                _logger.LogError($"fail to query web rates api: {ex.Message}");
                return string.Empty;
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
