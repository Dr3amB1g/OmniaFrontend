using System.Collections.Generic;

namespace OMNIA.Models
{
    public class GameGroup
    {
        public string Letter { get; set; } = "";
        public List<GameInfo> Games { get; set; } = new List<GameInfo>();
    }
}
