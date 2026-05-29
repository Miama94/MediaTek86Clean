using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaTek86Clean.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(string login, string motDePasse)
        {
            if (login == "admin" && motDePasse == "admin")
            {
                Session["user"] = login;
                return RedirectToAction("Index", "Personnel");
            }
            ViewBag.Error = "Login ou mot de passe incorrect";
            return View();
        }
    }
}