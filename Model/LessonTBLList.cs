using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LessonTBLList : List<LessonTBL>
    {
        public LessonTBLList() { }
        public LessonTBLList(IEnumerable<LessonTBL> list) : base(list) { }
        public LessonTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<LessonTBL>().ToList()) { }
    }


}
