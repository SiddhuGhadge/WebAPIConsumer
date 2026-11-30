using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Web.Mvc;
using WebApiConsumer2.Models;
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
            client.BaseAddress = new Uri(serviceUrl);
        }

        public ViewResult DisplayStudents()
        {
            Task<HttpResponseMessage> getTask = client.GetAsync("Student");
            getTask.Wait();
            HttpResponseMessage response = getTask.Result;
            List<Student> students = new List<Student>();
            if(response.IsSuccessStatusCode)
            {
                students = response.Content.ReadAsAsync<List<Student>>().Result;
            }

            return View(students);
        }
    }
}