using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PersonTBLList : List<PersonTBL>
    {
        public PersonTBLList() { }
        public PersonTBLList(IEnumerable<PersonTBL> list) : base(list) { }
        public PersonTBLList(IEnumerable<BaseEntity> list) : base(list.Cast<PersonTBL>().ToList()) { }
    }

    
}
