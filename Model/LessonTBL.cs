using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LessonTBL : BaseEntity
    {
        private WordFamTBL wordFamId;

        public WordFamTBL WordFamId { get => wordFamId; set => wordFamId = value; }
    }
}
