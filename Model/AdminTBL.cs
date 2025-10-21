using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AdminTBL : PersonTBL
    {
        private int accessLevel;
        private RolesTBL roleId;

        public int AccessLevel { get => accessLevel; set => accessLevel = value; }
        public RolesTBL RoleId { get => roleId; set => roleId = value; }
    }
}
