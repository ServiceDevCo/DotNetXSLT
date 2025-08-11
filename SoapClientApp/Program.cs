using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Xsl;

class Program
{
    static async Task Main(string[] args)
    {
        var xmlResponse = await CallSoapApi();
        if (xmlResponse != null)
        {
            var transformedXml = TransformXml(xmlResponse);
            if (transformedXml != null)
            {
                Console.WriteLine(transformedXml);
            }
        }
    }

    public static async Task<string?> CallSoapApi()
    {
        using (var client = new HttpClient())
        {
            var soapRequest = @"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <soap:Body>
                        <ListOfContinentsByName xmlns=""http://www.oorsprong.org/websamples.countryinfo"">
                        </ListOfContinentsByName>
                    </soap:Body>
                </soap:Envelope>";

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("http://webservices.oorsprong.org/websamples.countryinfo/CountryInfoService.wso"),
                Content = new StringContent(soapRequest, Encoding.UTF8, "text/xml")
            };

            request.Headers.Add("SOAPAction", "http://www.oorsprong.org/websamples.countryinfo/ListOfContinentsByName");

            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Error calling SOAP API: {e.Message}");
                return null;
            }
        }
    }

    public static string? TransformXml(string inputXml)
    {
        try
        {
            XslCompiledTransform transform = new XslCompiledTransform();
            transform.Load("transform.xslt");

            using (StringReader sr = new StringReader(inputXml))
            using (XmlReader xr = XmlReader.Create(sr))
            using (StringWriter sw = new StringWriter())
            {
                transform.Transform(xr, null, sw);
                return sw.ToString();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error during XSLT transformation: {e.Message}");
            return null;
        }
    }
}
