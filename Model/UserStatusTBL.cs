using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserStatusTBL : BaseEntity
    {
        private UserTBL userId;
        private LessonTBL lessonId;
        private DateTime lastAccessDate;
        private int progress;
        private int lastStep;

        public UserTBL UserId { get => userId; set => userId = value; }
        public LessonTBL LessonId { get => lessonId; set => lessonId = value; }
        public DateTime LastAccessDate { get => lastAccessDate; set => lastAccessDate = value; }
        public int Progress { get => progress; set => progress = value; }
        public int LastStep { get => lastStep; set => lastStep = value; }
    }
}
