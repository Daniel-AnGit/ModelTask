using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordFamTBLList : List<WordFamTBL>
    {
        public WordFamTBLList() { }
        public WordFamTBLList(IEnumerable<WordFamTBL> list) : base(list) { }
        public WordFamTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<WordFamTBL>().ToList()) { }
    }
}
