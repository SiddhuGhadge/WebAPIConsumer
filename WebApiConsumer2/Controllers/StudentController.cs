using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebApiConsumer2.Models;
namespace WebApiConsumer2.Controllers
{
    public class StudentController : Controller
    {
        HttpClient client;
        string ApiKey;

        public StudentController()
        {
            client = new HttpClient();
            ApiKey = ConfigurationManager.AppSettings.Get("WebApiUrl");
            client.BaseAddress = new Uri(ApiKey);
        }

        public ViewResult DisplayStudents()
        {
            Task<HttpResponseMessage> getTask = client.GetAsync("Student");
            getTask.Wait();
            HttpResponseMessage response = getTask.Result;
            List<Student> students = new List<Student>();
            if (response.IsSuccessStatusCode)
            {
                students = response.Content.ReadAsAsync<List<Student>>().Result;
            }

            return View(students);
        }

        public ViewResult DisplayStudent(int id)
        {
            Task<HttpResponseMessage> getTask = client.GetAsync("Student/" + id);
            getTask.Wait();
            HttpResponseMessage response = getTask.Result;
            Student student = new Student();
            if (response.IsSuccessStatusCode)
            {
                student = response.Content.ReadAsAsync<Student>().Result;
            }
            return View(student);
        }

        [HttpGet]
        public ViewResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddStudent(Student student, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                student.Photo = br.ReadBytes(selectedFile.ContentLength);
            }
            Task<HttpResponseMessage> postTask = client.PostAsJsonAsync("Student", student);
            postTask.Wait();
            HttpResponseMessage response = postTask.Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("DisplayStudents");
            }
            return View("AddStudent");
        }

        [HttpGet]
        public ViewResult Edit(int id)
        {
            Task<HttpResponseMessage> getTask = client.GetAsync("Student/" + id);
            getTask.Wait();
            HttpResponseMessage response = getTask.Result;
            Student student = response.Content.ReadAsAsync<Student>().Result;
            if (student.Photo != null)
            {
                Session["photo"] = student.Photo;
            }
            return View(student);
        }

        [HttpPost]
        public ActionResult Update(Student student, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                student.Photo = br.ReadBytes(selectedFile.ContentLength);
            }
            else if (Session["photo"] != null)
            {
                student.Photo = (byte[])Session["photo"];
            }
            Task<HttpResponseMessage> putTask = client.PutAsJsonAsync("Student/" + student.Id, student);
            putTask.Wait();
            HttpResponseMessage response = putTask.Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("DisplayStudents");
            }
            else
            {
                string errorDetails = response.Content.ReadAsStringAsync().Result;
                ModelState.AddModelError("", $"API Error: {(int)response.StatusCode} ({response.StatusCode}) - {errorDetails}");
                return View("Edit", student);
            }

        }

        public ActionResult Delete(int id)
        {
            Task<HttpResponseMessage> deleteTask = client.DeleteAsync("Student/" + id);
            deleteTask.Wait();
            HttpResponseMessage response = deleteTask.Result;
            if(response.IsSuccessStatusCode)
            {
                return RedirectToAction("DisplayStudents");
            }

            return View();
        }
    }
}