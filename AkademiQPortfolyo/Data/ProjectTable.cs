using System;
using System.Collections.Generic;

namespace AkademiQPortfolyo.Data
{
    public partial class ProjectTable
    {
        public int ProjectId { get; set; }
        public int? PersonId { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        public int? CategoryId { get; set; }

        public virtual CategoryTable? Person { get; set; }
        public virtual PersonsTable? PersonNavigation { get; set; }
    }
}
