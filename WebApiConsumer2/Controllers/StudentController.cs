using System.Configuration;
using System.Net.Http;
using System.Web.Mvc;
namespace WebApiConsumer2.Controllers
{
    public class StudentController : Controller
    {
        HttpClient client;
        string serviceUrl;

        public StudentController()
        {
            client = new HttpClient();
            serviceUrl = ConfigurationManager.AppSettings.Get("WebApiUrl");
        }
    }
}