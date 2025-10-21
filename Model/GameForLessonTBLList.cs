using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameForLessonTBLList : List<GameForLessonTBL>
    {
        public GameForLessonTBLList() { }
        public GameForLessonTBLList(IEnumerable<GameForLessonTBL> list) : base(list) { }
        public GameForLessonTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<GameForLessonTBL>().ToList()) { }
    }


}
