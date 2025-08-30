using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GRDrugHouse.Domain;
using GRDrugHouse.BL;
using System.Web.Routing;

namespace GRDrugHouse.Controllers
{
    public class AuthController : Controller
    {
        public AuthRepository authRepos = new AuthRepository();
        // GET: Auth
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Login(LoginUserDetail loginUsrModel)
        {
            //loginUsrModel.Email = ;
            LoginUserDetail lLoginUserDetail = authRepos.LoginDashboard(loginUsrModel);

            if (lLoginUserDetail != null && lLoginUserDetail.IsSessionAlive == true)
            {
                Session["LoginUserDetail"] = lLoginUserDetail;
                string msg = "SUCCESS";
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
            else
            {
                string msg = "Login Failed.....";
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Register(LoginUserDetail loginModel)
        {
            LoginUserDetail logUser = (LoginUserDetail)Session["LoginUserDetail"];
            loginModel.UserType = "Admin"; 
            loginModel.Status = "Active"; //Convert.ToInt16(logUser.UserID);
            loginModel.AddedBy = 1; //Convert.ToInt16(logUser.UserID);
            loginModel.ModifiedBy = 1; //Convert.ToInt16(logUser.UserID);
            loginModel.ModifiedOn = DateTime.Now;
            loginModel.IsCancel = false;

            int result = authRepos.RegisterUserDetails(loginModel);

            if(result > 0)
            {
                string msg = "SUCCESS";
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
            else
            {
                string msg = "Register Failed";
                return Json(msg, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Menus()
        {
            LoginUserDetail loginUserDetail = null;
            string userName = string.Empty;
            //double userID = 0;
            //int userRole = 0;
            List<Menus> menuData = null;

            loginUserDetail = (LoginUserDetail)Session["LoginUserDetail"];

            #region Based on login credentials, set properties
            if (loginUserDetail == null)
            {
                //  cf.LogoutUser(Session, Response);//
                RedirectToAction("Login");
                RedirectToAction("Login", "Auth");
                // return RedirectToAction("Login","Account");
                new RedirectToRouteResult(new RouteValueDictionary { { "action", "Login" }, { "controller", "Auth" } });
            }
            else if (loginUserDetail != null)
            {
                menuData = authRepos.getUserMenus(loginUserDetail.RoleID, loginUserDetail.UserType);
            }
            #endregion
            return PartialView("_Menus", menuData);

        }
        public ActionResult Dashboard()
        {
            return View();
        }
    }
}