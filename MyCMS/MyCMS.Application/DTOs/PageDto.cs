using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Application.DTOs
{
    public class PageDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }

        public int PageTemplateId { get; set; }
    }
}
