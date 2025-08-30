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
    public class MasterController : Controller
    {
        public MasterRepository _compRepo = new MasterRepository();
        // GET: Admin
       
        public ActionResult Customer()
        {
            List<Master> allComp = _compRepo.GetAllUOM();
            return View(allComp);
        }
        public ActionResult UOM()
        {
            List<Master> allUOM = _compRepo.GetAllUOM();
            return View(allUOM);
        }
        [HttpPost]
        public ActionResult AddUOM(Master compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.AddedOn = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;

            int result = _compRepo.AddUOMDetails(compMaster);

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
        public ActionResult DeleteUOM(Master deleteById)
        {
            int result = _compRepo.DeleteUOMDeatil(deleteById);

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
        public ActionResult Patient()
        {
            List<Master> allPatient = _compRepo.GetAllPatient();
            return View(allPatient);
        }
        [HttpPost]
        public ActionResult AddPatient(Master compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.AddedOn = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;

            int result = _compRepo.AddPatientDetails(compMaster);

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
        public ActionResult DeletePatient(Master deleteById)
        {
            int result = _compRepo.DeletePatientDeatil(deleteById);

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
        public ActionResult Doctor()
        {
            List<Master> allDoctor = _compRepo.GetAllDoctor();
            return View(allDoctor);
        }
        [HttpPost]
        public ActionResult AddDoctor(Master compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.AddedOn = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;

            int result = _compRepo.AddDoctorDetails(compMaster);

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
        public ActionResult DeleteDoctor(Master deleteById)
        {
            int result = _compRepo.DeleteDoctorDeatil(deleteById);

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
        public ActionResult Product()
        {
            List<Master> allProduct = _compRepo.GetAllProduct();
            return View(allProduct);
        }
        [HttpPost]
        public ActionResult AddProduct(Master compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.AddedOn = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;

            int result = _compRepo.AddProductDetails(compMaster);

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
        public ActionResult DeleteProduct(Master deleteById)
        {
            int result = _compRepo.DeleteProductDeatil(deleteById);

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

        public ActionResult getSelectCompany()
        {
            List<SelectListModel> lstItemModelDetail = new List<SelectListModel>();
            List<Master> selectComp = _compRepo.SelectCompany();

            SelectListModel lstModel1 = new SelectListModel();
            lstModel1.ID = 0;
            lstModel1.Name = "--Select--";
            lstItemModelDetail.Add(lstModel1);
            // foreach loop for reading the data from the list

            foreach (var item in selectComp)
            {
                SelectListModel lstCodeModel = new SelectListModel();

                lstCodeModel.ID = item.Compid;
                lstCodeModel.Name = item.Comp;
                lstItemModelDetail.Add(lstCodeModel);
            }
            return Json(lstItemModelDetail, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getSelectCategory()
        {
            List<SelectListModel> lstcat = new List<SelectListModel>();
            List<Master> catmast = _compRepo.SelectCategory();

            SelectListModel lstselect = new SelectListModel();
            lstselect.ID = 0;
            lstselect.Name = "--Select--";
            lstcat.Add(lstselect);

            foreach(var item in catmast)
            {
                SelectListModel lstmdlselect = new SelectListModel();

                lstmdlselect.ID = item.CategoryId;
                lstmdlselect.Name = item.prodCategory;

                lstcat.Add(lstmdlselect);
            }
            return Json(lstcat, JsonRequestBehavior.AllowGet);
        }

        public ActionResult getSelectUOM()
        {
            List<SelectListModel> listuom = new List<SelectListModel>();
            List<Master> masters = _compRepo.SelectUOM();

            SelectListModel sltlist = new SelectListModel();
            sltlist.ID = 0;
            sltlist.Name = "--Select--";
            listuom.Add(sltlist);

            foreach(var item in masters)
            {
                SelectListModel lstuom = new SelectListModel();
                lstuom.ID = item.UomId;
                lstuom.Name = item.UomName;
                listuom.Add(lstuom);

            }

            return Json(listuom, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PurchasedOrder()
        {
            List<Master> allPurchaseProduct = _compRepo.GetAllPurchasedOrder();

            #region Get PurchasedOrder
            List<SelectListModel> lstProductModelDetail = new List<SelectListModel>();
            List<Master> lstProductCodeDetail = _compRepo.SelectProduct();

            SelectListModel lstModel1 = new SelectListModel();
            lstModel1.ID = 0;
            lstModel1.Name = "--Select--";
            lstProductModelDetail.Add(lstModel1);
            // foreach loop for reading the data from the list

            foreach (var item in lstProductCodeDetail)
            {
                SelectListModel lstCodeModel = new SelectListModel();

                lstCodeModel.ID = item.ProdId;
                lstCodeModel.Name = item.ProdName;
                lstProductModelDetail.Add(lstCodeModel);
            }
            //  ViewBag.AccountList = lstItemModelDetail;
            ViewBag.ProductList = new SelectList(lstProductModelDetail, "ID", "Name");
            #endregion
            return View(allPurchaseProduct);

        }
        [HttpPost]
        public ActionResult AddPurchasedOrder(Master compMaster)
        {
            LoginUserDetail login = (LoginUserDetail)Session["LoginUserDetail"];
            compMaster.AddedBy = Convert.ToInt16(login.UserID);
            compMaster.AddedOn = DateTime.Now;
            compMaster.ModifiedBy = Convert.ToInt16(login.UserID);
            compMaster.ModifiedOn = DateTime.Now;

            int result = _compRepo.AddPurchaseProductDetails(compMaster);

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
        public ActionResult DeletePurchaseProduct(Master deleteById)
        {
            int result = _compRepo.DeletePurchaseDeatil(deleteById);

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
        }


        public JsonResult getProductCategory(int ID)
        {
            string result = _compRepo.SelectProductCategory(ID);
            string[] data = result.Split(',');

            return Json(new { ItemName = data[0] }, JsonRequestBehavior.AllowGet);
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