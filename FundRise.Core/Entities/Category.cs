using System;
using System.Collections.Generic;
using System.Text;

namespace FundRise.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
    }
}
