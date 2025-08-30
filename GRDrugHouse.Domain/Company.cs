using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRDrugHouse.Domain
{
   
        public class Company
        {
            public int CompanyId { get; set; }
            public int DescriptionId { get; set; }
            public string DescriptionName { get; set; }
            public bool compStatus { get; set; }
            public short? AddedBy { get; set; }
            public DateTime? Addedon { get; set; }
            public short? ModifiedBy { get; set; }
            public DateTime? ModifiedOn { get; set; }
        }
   
}
