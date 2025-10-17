using Bankingapp.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Bankingapp.Models;
namespace Bankingapp.Controllers
{
    public class HomeController : Controller
    {
        M_BankEntities1 dc = new M_BankEntities1();
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        // Register GET
        public ActionResult Register()
        {
            return View();
        }

        // Register POST
        [HttpPost]
        public ActionResult Register(Userregister user)
        {
            if (ModelState.IsValid)
            {
                dc.Userregisters.Add(user);
                dc.SaveChanges();
                ViewBag.Message = "User Registered Successfully!";
                return RedirectToAction("Login");
            }
            return View(user);
        }
        // Login GET
        public ActionResult Login()
        {
            return View();
        }

        // Login POST
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = dc.Userregisters.FirstOrDefault(u => u.EmailID == email && u.Password == password);

            if (user != null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Invalid Email or Password!";
            return View();
        }
    }
}

    
