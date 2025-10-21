using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WordTBL : BaseEntity
    {
        private string wordTxt;
        private string englishTrl;
        private string wordType;
        private DifficultyTBL difficultyId;
        private WordFamTBL wordFamId;

        public string WordTxt { get => wordTxt; set => wordTxt = value; }
        public string EnglishTrl { get => englishTrl; set => englishTrl = value; }
        public string WordType { get => wordType; set => wordType = value; }
        public DifficultyTBL DifficultyId { get => difficultyId; set => difficultyId = value; }
        public WordFamTBL WordFamId { get => wordFamId; set => wordFamId = value; }
    }
}
