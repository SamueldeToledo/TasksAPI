using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManipulator.Application.DTO
{
    public class PaginationRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public void Normalize()
        {
            PageNumber = Math.Max(1, PageNumber);
            PageSize = Math.Clamp(PageSize, 1, 100);
        }
    }
}
