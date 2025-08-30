using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRDrugHouse.Domain
{
   
        public class Master
        {
            public int PatientId { get; set; }
            public string PatientName { get; set; }
            public long PatientMobile { get; set; }
            public string PatientAddress { get; set; }
            public int DoctorId { get; set; }
            public string DoctorName { get; set; }
            public string DoctorAddress { get; set; }
            public int ProdId { get; set; }
            public string ProdName { get; set; }
            public int CategoryId { get; set; }
            public string prodCategory { get; set; }
            public string Druggrp { get; set; }
            public string PurchPck { get; set; }
            public DateTime MfdDate { get; set; }
            public DateTime ExpDate { get; set; }
            public int Compid { get; set; }
            public string Comp { get; set; }
            public int UomId { get; set; }
            public string UomName { get; set; }
            public int PurchProdId { get; set; }
            public string PurchProd { get; set; }
            public int qty { get; set; }
            public float Price { get; set; }
            public int typeid { get; set; }
            public string type { get; set; }

            public DateTime? AddedOn { get; set; }
            public short?  AddedBy { get; set; }
            public short? ModifiedBy { get; set; }
            public DateTime? ModifiedOn { get; set; }
        }
   
}
