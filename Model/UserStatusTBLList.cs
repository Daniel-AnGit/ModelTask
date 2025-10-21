using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserStatusTBLList : List<UserStatusTBL>
    {
        public UserStatusTBLList() { }
        public UserStatusTBLList(IEnumerable<UserStatusTBL> list) : base(list) { }
        public UserStatusTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<UserStatusTBL>().ToList()) { }
    }



}
