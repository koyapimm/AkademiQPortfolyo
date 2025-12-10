using System;
using System.Collections.Generic;

namespace AkademiQPortfolyo.Data
{
    public partial class CategoryTable
    {
        public CategoryTable()
        {
            ProjectTables = new HashSet<ProjectTable>();
        }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public virtual ICollection<ProjectTable> ProjectTables { get; set; }
    }
}
