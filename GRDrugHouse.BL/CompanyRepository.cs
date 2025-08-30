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
    public class CompanyRepository
    {
        private DBConnector _dBConnector = new DBConnector();
        
        public int AddCompanyDetails(Company comp)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[2];
                sqlParameters[0] = new SqlParameter("@companyId", comp.DescriptionId);
                sqlParameters[1] = new SqlParameter("@companyName", comp.DescriptionName);
                if (comp.CompanyId == 0)
                {
                    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                }
                else
                {
                    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public List<Company> GetAllCompany()
        {
            List<Company> compDetails = new List<Company>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllCompanyList]", sqlParameter);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Company compDetail = new Company();
                    compDetail.DescriptionId = Convert.ToInt32(row["id"].ToString());
                    compDetail.DescriptionName = Convert.ToString(row["cname"]);

                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeleteCompanyDeatil(Company deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@CompId", deleteComp.DescriptionId);
            sqlParameter[1] = new SqlParameter("@compName", deleteComp.DescriptionName);

            return _dBConnector.ExecuteInsertQuery("[uspDeleteCompanyId]", sqlParameter);
        }
    }
}
