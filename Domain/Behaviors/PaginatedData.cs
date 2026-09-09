using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Behaviors
{
    public class PaginatedData<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int TotalRecords { get; }
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalPages => (int)Math.Ceiling(TotalRecords / (double)PageSize);

        public PaginatedData(IReadOnlyList<T> items, int totalRecords, int pageIndex, int pageSize)
        {
            Items = items;
            TotalRecords = totalRecords;
            PageIndex = pageIndex;
            PageSize = pageSize;
        }
    }
}
