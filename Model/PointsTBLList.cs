using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PointsTBLList : List<PointsTBL>
    {
        public PointsTBLList() { }
        public PointsTBLList(IEnumerable<PointsTBL> list) : base(list) { }
        public PointsTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<PointsTBL>().ToList()) { }
    }

}
