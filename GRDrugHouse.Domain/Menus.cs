using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRDrugHouse.Domain
{
   
        public class Menus
        {
            public int? MenuId { get; set; }
            public int? ParentMenuId { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Url { get; set; }

            public string Icons { get; set; }

            public string NewIcons { get; set; }

            public string NewUrl { get; set; }
        }
   
}
