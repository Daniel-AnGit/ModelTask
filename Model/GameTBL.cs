using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameTBL : BaseEntity
    {
        private string desc;
        private LessonTBL lessonId;

        public string Desc { get => desc; set => desc = value; }
        public LessonTBL LessonId { get => lessonId; set => lessonId = value; }
    }
}
