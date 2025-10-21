using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LanguageTBLList : List<LanguageTBL>
    {
        public LanguageTBLList() { }
        public LanguageTBLList(IEnumerable<LanguageTBL> list) : base(list) { }
        public LanguageTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<LanguageTBL>().ToList()) { }
    }

}
