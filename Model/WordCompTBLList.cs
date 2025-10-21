using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordCompTBLList : List<WordCompTBL>
    {
        public WordCompTBLList() { }
        public WordCompTBLList(IEnumerable<WordCompTBL> list) : base(list) { }
        public WordCompTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<WordCompTBL>().ToList()) { }
    }



}
