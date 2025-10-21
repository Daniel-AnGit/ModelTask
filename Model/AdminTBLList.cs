using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AdminTBLList : List<AdminTBL>
    {
        public AdminTBLList() { }
        public AdminTBLList(IEnumerable<AdminTBL> list) : base(list) { }
        public AdminTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<AdminTBL>().ToList()) { }
    }
}
