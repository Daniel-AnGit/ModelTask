using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordCompTBL : BaseEntity
    {
        private UserTBL userId;
        private WordTBL wordId;

        public UserTBL UserId { get => userId; set => userId = value; }
        internal WordTBL WordId { get => wordId; set => wordId = value; }
    }
}
