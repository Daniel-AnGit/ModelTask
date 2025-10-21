using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PersonTBL : BaseEntity
    {
        private string username;
        private string passCode;
        private LanguageTBL languageId;

        public string Username { get => username; set => username = value; }
        public string PassCode { get => passCode; set => passCode = value; }
        public LanguageTBL LanguageId { get => languageId; set => languageId = value; }
    }
}
