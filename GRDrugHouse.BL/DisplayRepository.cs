using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using GRDrugHouse.Domain;
using GRDrugHouse.DB;

namespace GRDrugHouse.BL
{
    public class DisplayRepository
    {
        private DBConnector _dBConnector = new DBConnector();
        public int RegisterUserDetails (LoginUserDetail loginModel)
        {
            SqlParameter[] sqlParameter = new SqlParameter[8];
            sqlParameter[0] = new SqlParameter("@strUserName", loginModel.UserName);
            sqlParameter[1] = new SqlParameter("@strPassword", loginModel.UserPass);
            sqlParameter[2] = new SqlParameter("@strEMail", loginModel.Email);
            sqlParameter[3] = new SqlParameter("@strMobile", loginModel.Mobile);
            sqlParameter[4] = new SqlParameter("@strStatus", loginModel.Status);
            sqlParameter[5] = new SqlParameter("@strAddedBy", loginModel.AddedBy);
            sqlParameter[6] = new SqlParameter("@strModifiedBy", loginModel.ModifiedBy);
            sqlParameter[7] = new SqlParameter("@bitIsCancel", loginModel.IsCancel);

            return _dBConnector.ExecuteInsertQuery("uspUserRegister", sqlParameter);
        }
        public LoginUserDetail LoginDashboard(LoginUserDetail loginUsrModel)
        {
            LoginUserDetail ReturnData = null;
            //string userTypeFilterWhere;
            try
            {
            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@strEmail", loginUsrModel.Email);
            sqlParameters[1] = new SqlParameter("@strPass", loginUsrModel.UserPass);

                DataTable dt = _dBConnector.ExecuteStoredProcedure("uspUserLogin", sqlParameters);

            if (dt.Rows.Count > 0)
            {
                #region Set values of the user login object
                ReturnData = new LoginUserDetail()
                {
                    UserID = Convert.ToInt32(dt.Rows[0]["UserID"]),
                    UserName = dt.Rows[0]["UserName"].ToString(),
                    //UserDisplayName = dt.Rows[0]["UserName"].ToString(),
                    //UserType = dt.Rows[0]["UserType"].ToString(),
                    IsSessionAlive = true,
                    SessionStartDateTime = DateTime.Now,
                };

                #endregion
            }
        }
            catch (Exception Ex)
            {
               // LogErrorInFile("IsUserValid", Ex);
            }
            return ReturnData;
        }
        public List<Menus> getUserMenus(int roleId, string userType)
        {
            List<Menus> menuList = new List<Menus>();
            DataTable dt = new DataTable();

            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@strUserType", userType);

            dt = _dBConnector.ExecuteStoredProcedure("[uspGetUserMenus]", sqlParameters);

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Menus menus = new Menus();
                    menus.MenuId = Convert.ToInt32(row["MenuID"]);
                    menus.ParentMenuId = Convert.ToInt32(row["ParentID"]);
                    menus.Title = Convert.ToString(row["Text"]);
                    menus.Description = Convert.ToString(row["Description"]);
                    menus.Url = Convert.ToString(row["NavigateUrl"]);
                    menus.Icons = Convert.ToString(row["Icons"]);
                    menus.NewUrl = Convert.ToString(row["NewNavigateUrl"]);
                    // menus.NewIcons = Convert.ToString(row["NewIcons"]);

                    menuList.Add(menus);
                }
            }
            return menuList;
        }
    }
}
