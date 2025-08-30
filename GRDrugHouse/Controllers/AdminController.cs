using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GRDrugHouse.Domain;
using GRDrugHouse.BL;

namespace GRDrugHouse.Controllers
{
    [RBAC]
    public class AdminController : Controller
    {
        public CompanyRepository _compRepo = new CompanyRepository();
        // GET: Admin
       
        public ActionResult Dashboard()
        {
            //List<Company> allComp = _compRepo.GetAllCompany();
            return View();
        }
        public ActionResult Company()
        {
            List<Company> allComp = _compRepo.GetAllCompany();
            return View(allComp);
        }
        [HttpPost]
        public ActionResult AddCompany(Company compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.Addedon = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;
            compMaster.compStatus = false ;

            int result = _compRepo.AddCompanyDetails(compMaster);

            if (result > 0)
            {
                string message = "SUCCESS";
                return Json(message, JsonRequestBehavior.AllowGet);
            }
            else
            {
                string message = "FAILED";
                return Json(message, JsonRequestBehavior.AllowGet);
            }


            //return View();
        }
        public ActionResult DeleteCompany(Company deleteById)
        {
            int result = _compRepo.DeleteCompanyDeatil(deleteById);

            if(result > 0)
            {
                string message = "SUCCESS";
                return Json(message, JsonRequestBehavior.AllowGet);
            }
            else
            {
                string message = "FAILED";
                return Json(message, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Supplier()
        {
            return View();
        }
        public ActionResult Medicine()
        {
            return View();
        }
    }
}