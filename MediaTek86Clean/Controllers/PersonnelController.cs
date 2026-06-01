using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MediaTek86Clean.DAL;
using MediaTek86Clean.Models;


namespace MediaTek86Clean.Controllers
{
    public class PersonnelController : Controller
    {
        // GET: Personnel
        public ActionResult Index()
        {
            var dal = new MediaTek86Clean.DAL.DAL();
            var liste = dal.GetAllPersonnel();
         
            return View(liste);
        }
        public ActionResult Ajouter()
        { 
            return View();
        }
        [HttpPost]
        public ActionResult Ajouter(Personnel p)
        {
            var dal = new MediaTek86Clean.DAL.DAL(); 
            dal.AjouterPersonnel(p);
            return RedirectToAction("Index");
        }
       public ActionResult Modifier(int id)
        {
            var dal = new MediaTek86Clean.DAL.DAL();
            var liste = dal.GetAllPersonnel();
            var p = liste.FirstOrDefault(x => x.IdPersonnel == id);
            return View(p);
        }
        public ActionResult Supprimer(int id)
        {
            
            return Content("SUPPRIMER ARRIVE ID =" +id);
        }
        public ActionResult Absence(int id)
        {
            var dal = new MediaTek86Clean.DAL.DAL();
            var liste = dal.GetAbsenceByPersonnel(id);
            return View(liste);
        }
    }
}