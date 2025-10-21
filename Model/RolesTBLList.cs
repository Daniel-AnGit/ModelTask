using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RolesTBLList : List<RolesTBL>
    {
        public RolesTBLList() { }
        public RolesTBLList(IEnumerable<RolesTBL> list) : base(list) { }
        public RolesTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<RolesTBL>().ToList()) { }
    }

}
