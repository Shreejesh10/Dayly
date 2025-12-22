using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dayly.Models
{
    public class JournalEntry
    {
        public required string Title { get; set; }
        public DateTime Date { get; set; }
        public required string Content { get; set; }

    }

}
