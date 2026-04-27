using Azure.Core;
using InstitutionManagement.Database;
using InstitutionManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace InstitutionManagement.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly Requests _requests;
        public AuthController(ILogger<AuthController> logger, Requests requests)
        {
            _logger = logger;
            _requests = requests;
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult LogIn(string Login, string Password)
        {
            var student = _requests.GetStudentByLoginAndPassword(Login, Password);
            var teacher = _requests.GetTeacherByLoginAndPassword(Login, Password);
            var admin = _requests.GetAdminByLoginAndPassword(Login, Password);

            if (Login == "a" && Password == "a")
            {
                return RedirectToAction("Requests", "SuperAdmin");
            }
            else if (student == null && teacher == null && admin == null)
            {
                ViewBag.Error = "Невірний логін або пароль";
                return View();
            }
            else if (student != null)
            {
                return RedirectToAction("Index", "Student", new { studentId = student.Id });
            }
            else if (teacher != null)
            {
                return RedirectToAction("Index", "Teacher", new { teacherId = teacher.Id });
            }
            else if (admin != null)
            {
                return RedirectToAction("Index", "InstitutionAdmin", new { adminId = admin.Id });
            }

            ViewBag.Error = "Невірний логін або пароль";
            return View();
        }

        public IActionResult Request()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Request(InstitutionRequest model)
        {
            if (model == null)
                return View();
            
            model.CreatedAt = DateTime.Now;
            model.Status = "Pending";

            if (!_requests.AddInstitutionRequest(model))
            {
                ViewBag.Error = "Даний логін або інституція вже існує";
                return View();
            }

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
