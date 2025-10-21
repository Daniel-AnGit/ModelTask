using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserTBLList : List<UserTBL>
    {
        public UserTBLList() { }
        public UserTBLList(IEnumerable<UserTBL> list) : base(list) { }
        public UserTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<UserTBL>().ToList()) { }
    }

    
}
