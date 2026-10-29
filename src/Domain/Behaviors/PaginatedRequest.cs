using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public class PagedRequest
    {
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public string? SortColumn { get; set; }
        public string? SortOrder { get; set; } // "asc" or "desc"
    }
}
