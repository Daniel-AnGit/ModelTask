using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordTBLList : List<WordTBL>
    {
        public WordTBLList() { }
        public WordTBLList(IEnumerable<WordTBL> list) : base(list) { }
        public WordTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<WordTBL>().ToList()) { }
    }
}
