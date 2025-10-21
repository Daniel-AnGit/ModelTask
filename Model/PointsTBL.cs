using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PointsTBL : BaseEntity
    {
        private GameTBL gameId;
        private UserTBL userId;

        public GameTBL GameId { get => gameId; set => gameId = value; }
        public UserTBL UserId { get => userId; set => userId = value; }
    }
}
