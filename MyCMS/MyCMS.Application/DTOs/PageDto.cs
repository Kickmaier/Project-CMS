using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MyCMS.Application.DTOs
{
    public class PageDto
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public int ProjectId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string HeaderContent { get; set; } = string.Empty;
        public string MainContent { get; set; } = string.Empty;
        public string FooterContent { get; set; } = string.Empty;
        public string HeaderStyleJson { get; set; } = "{}";
        public string MainStyleJson { get; set; } = "{}";
        public string FooterStyleJson { get; set; } = "{}";
        public string NavStyleJson { get; set; } = "{}";
        public bool IsPublished { get; set; } = false;
        public bool IsInNavMenu { get; set; } = false;
        public int? NavOrder { get; set; } = null;
    }
}
