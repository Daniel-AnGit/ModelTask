using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DifficultyTBLList : List<DifficultyTBL>
    {
        public DifficultyTBLList() { }
        public DifficultyTBLList(IEnumerable<DifficultyTBL> list) : base(list) { }
        public DifficultyTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<DifficultyTBL>().ToList()) { }
    }


    
}
