using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRDrugHouse.Domain
{
    public class LoginUserDetail
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserPass { get; set; }
        public string UserType { get; set; }
        public int RoleID { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Status { get; set; }
        public int AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool IsCancel { get; set; }
        public string UserDisplayName { get; set; }
        public string UserImage { get; set; }
        public string SessionSource { get; set; }
        public string SessionID { get; set; }
        public bool IsSessionAlive { get; set; }
        public int SessionTimeOutTime { get; set; }
        public DateTime SessionStartDateTime { get; set; }
        public string LastSessionLoginDateTime { get; set; }
        public string LastSessionFrom { get; set; }
        public bool IsUserPasswordNeedToChange { get; set; }
    }
}
