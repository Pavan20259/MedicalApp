using System;
using System.Collections.Generic;
using System.Linq;

namespace MedicalApp.Helpers
{
    public static class PaginationHelper
    {
        public static IEnumerable<T> Paginate<T>(this IQueryable<T> query, int page, int pageSize)
        {
            return query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public static int GetTotalPages(int totalRecords, int pageSize)
        {
            return (int)Math.Ceiling(totalRecords / (double)pageSize);
        }
    }
}
