using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MyCMS.Application.DTOs
{
    public class PageDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Content { get; set; }
        public int PageTemplateId { get; set; }
        public bool IsPublished { get; set; } = false;
        public bool IsInNavMenu { get; set; } = false;
        public int? NavOrdet { get; set; } = null;
    }
}
