using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameTBLList : List<GameTBL>
    {
        public GameTBLList() { }
        public GameTBLList(IEnumerable<GameTBL> list) : base(list) { }
        public GameTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<GameTBL>().ToList()) { }
    }


}
