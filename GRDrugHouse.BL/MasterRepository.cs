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
    public class MasterRepository
    {
        private DBConnector _dBConnector = new DBConnector();
        
        public int AddUOMDetails(Master uom)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[2];
                sqlParameters[0] = new SqlParameter("@uomId", uom.UomId);
                sqlParameters[1] = new SqlParameter("@uomName", uom.UomName);
                //if (uom.MasterId == 0)
                //{
                    return _dBConnector.ExecuteInsertQuery("[uspInsUOM]", sqlParameters);
                //}
                //else
                //{
                //    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                //}
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public List<Master> GetAllUOM()
        {
            List<Master> compDetails = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllUOMList]", sqlParameter);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Master compDetail = new Master();
                    compDetail.UomId = Convert.ToInt32(row["id"].ToString());
                    compDetail.UomName = Convert.ToString(row["unit"]);

                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeleteUOMDeatil(Master deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@uomId", deleteComp.UomId);
            sqlParameter[1] = new SqlParameter("@uomName", deleteComp.UomName);

            return _dBConnector.ExecuteInsertQuery("[uspDeleteUOMId]", sqlParameter);
        }
        public int AddPatientDetails(Master pat)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[4];
                sqlParameters[0] = new SqlParameter("@patientId", pat.PatientId);
                sqlParameters[1] = new SqlParameter("@patientName", pat.PatientName);
                sqlParameters[2] = new SqlParameter("@patientadd", pat.PatientAddress);
                sqlParameters[3] = new SqlParameter("@patientmob", pat.PatientMobile);
                //if (uom.MasterId == 0)
                //{
                    return _dBConnector.ExecuteInsertQuery("[uspInsPatient]", sqlParameters);
                //}
                //else
                //{
                //    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                //}
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public List<Master> GetAllPatient()
        {
            List<Master> compDetails = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllPatientList]", sqlParameter);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Master compDetail = new Master();
                    compDetail.PatientId = Convert.ToInt32(row["id"].ToString());
                    compDetail.PatientName = Convert.ToString(row["Pname"]);
                    compDetail.PatientAddress = Convert.ToString(row["Paddress"]);
                    compDetail.PatientMobile = Convert.ToInt64(row["Pmobile"].ToString());


                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeletePatientDeatil(Master deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@patientId", deleteComp.PatientId);
            sqlParameter[1] = new SqlParameter("@patientName", deleteComp.PatientName);

            return _dBConnector.ExecuteInsertQuery("[uspDeletePatientId]", sqlParameter);
        }
        public int AddDoctorDetails(Master pat)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[3];
                sqlParameters[0] = new SqlParameter("@doctorId", pat.DoctorId);
                sqlParameters[1] = new SqlParameter("@doctorName", pat.DoctorName);
                sqlParameters[2] = new SqlParameter("@doctoradd", pat.DoctorAddress);
                //if (uom.MasterId == 0)
                //{
                    return _dBConnector.ExecuteInsertQuery("[uspInsDoctor]", sqlParameters);
                //}
                //else
                //{
                //    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                //}
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public List<Master> GetAllDoctor()
        {
            List<Master> compDetails = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllDoctorList]", sqlParameter);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Master compDetail = new Master();
                    compDetail.DoctorId = Convert.ToInt32(row["id"].ToString());
                    compDetail.DoctorName = Convert.ToString(row["dName"]);
                    compDetail.DoctorAddress = Convert.ToString(row["dAddress"]);


                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeleteDoctorDeatil(Master deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@doctorId", deleteComp.DoctorId);
            sqlParameter[1] = new SqlParameter("@doctorName", deleteComp.DoctorName);

            return _dBConnector.ExecuteInsertQuery("[uspDeleteDoctorId]", sqlParameter);
        }
    
        public int AddProductDetails(Master pat)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[14];
                sqlParameters[0] = new SqlParameter("@productId", pat.ProdId);
                sqlParameters[1] = new SqlParameter("@prodName", pat.ProdName);
                sqlParameters[2] = new SqlParameter("@cid", pat.Compid);
                sqlParameters[3] = new SqlParameter("@cname", pat.Comp);
                sqlParameters[4] = new SqlParameter("@cat", pat.prodCategory);
                sqlParameters[5] = new SqlParameter("@dgrp", pat.Druggrp);
                sqlParameters[6] = new SqlParameter("@uom", pat.UomName);
                sqlParameters[7] = new SqlParameter("@purpack", pat.PurchPck);
                sqlParameters[8] = new SqlParameter("@mfdDate", pat.MfdDate);
                sqlParameters[9] = new SqlParameter("@expDate", pat.ExpDate);
                sqlParameters[10] = new SqlParameter("@AddedBy", pat.AddedBy);
                sqlParameters[11] = new SqlParameter("@AddedOn", pat.AddedOn);
                sqlParameters[12] = new SqlParameter("@ModifiedBy", pat.ModifiedBy);
                sqlParameters[13] = new SqlParameter("@ModifiedOn", pat.ModifiedOn);
                //if (uom.MasterId == 0)
                //{
                    return _dBConnector.ExecuteInsertQuery("[uspInsProduct]", sqlParameters);
                //}
                //else
                //{
                //    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                //}
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public List<Master> GetAllProduct()
        {
            List<Master> compDetails = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllProductList]", sqlParameter);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Master compDetail = new Master();
                    compDetail.ProdId = Convert.ToInt32(row["id"].ToString());
                    compDetail.ProdName = Convert.ToString(row["pname"]);


                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeleteProductDeatil(Master deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@prodId", deleteComp.ProdId);
            sqlParameter[1] = new SqlParameter("@prodName", deleteComp.ProdName);

            return _dBConnector.ExecuteInsertQuery("[uspDeleteProductId]", sqlParameter);
        }


        public List<Master> SelectCompany()
        {
            List<Master> compselect = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspSelectCompany]", sqlParameter);

            if (dt!=null && dt.Rows.Count > 0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    Master comp = new Master();
                    comp.Compid = Convert.ToInt32(row["id"].ToString());
                    comp.Comp = Convert.ToString(row["cname"]);

                    compselect.Add(comp);
                }
            }
            return compselect;
        }

        public List<Master> SelectCategory()
        {
            List<Master> lstCat = new List<Master>();
            SqlParameter[] sqlParameters = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspSelectCategory]", sqlParameters);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    Master catlist = new Master();
                    catlist.CategoryId = Convert.ToInt32(row["id"].ToString());
                    catlist.prodCategory = Convert.ToString(row["catogory"]);

                    lstCat.Add(catlist);

                }
            }
            return lstCat;
        }

        public List<Master> SelectUOM()
        {
            List<Master> lstuom = new List<Master>();
            SqlParameter[] sqlParameters = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspSelectUom]", sqlParameters);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    Master uolist = new Master();
                    uolist.UomId = Convert.ToInt32(row["id"].ToString());
                    uolist.UomName = Convert.ToString(row["unit"]);

                    lstuom.Add(uolist);
                }
            }
            return lstuom;

        }
        public List<Master> SelectProduct()
        {
            List<Master> lstuom = new List<Master>();
            SqlParameter[] sqlParameters = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspSelectProduct]", sqlParameters);

            if(dt!=null && dt.Rows.Count > 0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    Master uolist = new Master();
                    uolist.ProdId = Convert.ToInt32(row["id"].ToString());
                    uolist.ProdName = Convert.ToString(row["pname"]);

                    lstuom.Add(uolist);
                }
            }
            return lstuom;

        }
        public string SelectProductCategory(int ID)
        {
            string result;
            string ItemName = string.Empty;

            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@prodid", ID);
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspProductCategory]", sqlParameters);

            if(dt!=null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                ItemName = row["catogory"].ToString();
                
            }
            result = ItemName.ToString();

            return result;
        }


        public int AddPurchaseProductDetails(Master pat)
        {
            try
            {
                SqlParameter[] sqlParameters = new SqlParameter[10];
                sqlParameters[0] = new SqlParameter("@purchId", pat.PurchProdId);
                sqlParameters[1] = new SqlParameter("@purchName", pat.PurchProd);
                sqlParameters[2] = new SqlParameter("@tid", pat.typeid);
                sqlParameters[3] = new SqlParameter("@tname", pat.type);
                sqlParameters[4] = new SqlParameter("@price", pat.Price);
                sqlParameters[5] = new SqlParameter("@qty", pat.qty);
                sqlParameters[6] = new SqlParameter("@AddedBy", pat.AddedBy);
                sqlParameters[7] = new SqlParameter("@AddedOn", pat.AddedOn);
                sqlParameters[8] = new SqlParameter("@ModifiedBy", pat.ModifiedBy);
                sqlParameters[9] = new SqlParameter("@ModifiedOn", pat.ModifiedOn);
                //if (uom.MasterId == 0)
                //{
                return _dBConnector.ExecuteInsertQuery("[uspInsPurchasedOrder]", sqlParameters);
                //}
                //else
                //{
                //    return _dBConnector.ExecuteInsertQuery("[uspInsComp]", sqlParameters);
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public List<Master> GetAllPurchasedOrder()
        {
            List<Master> compDetails = new List<Master>();
            SqlParameter[] sqlParameter = new SqlParameter[0];
            DataTable dt = _dBConnector.ExecuteStoredProcedure("[uspgetAllPurchasedOrder]", sqlParameter);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    Master compDetail = new Master();
                    compDetail.PurchProdId = Convert.ToInt32(row["pid"].ToString());
                    compDetail.PurchProd = Convert.ToString(row["pname"]);
                    compDetail.Price = Convert.ToSingle(row["price"].ToString());
                    compDetail.qty = Convert.ToInt32(row["qty"].ToString());


                    compDetails.Add(compDetail);
                }
            }

            return compDetails;
        }
        public int DeletePurchaseDeatil(Master deleteComp)
        {
            SqlParameter[] sqlParameter = new SqlParameter[2];
            sqlParameter[0] = new SqlParameter("@purchId", deleteComp.ProdId);
            sqlParameter[1] = new SqlParameter("@purchName", deleteComp.ProdName);

            return _dBConnector.ExecuteInsertQuery("[uspDeletePurchaseProductId]", sqlParameter);
        }
    }
}
