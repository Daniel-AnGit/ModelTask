using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GameForLessonTBL : BaseEntity
    {
        private LessonTBL lessonId;
        private GameTBL gameId;

        public LessonTBL LessonId { get => lessonId; set => lessonId = value; }
        public GameTBL GameId { get => gameId; set => gameId = value; }
    }
}
