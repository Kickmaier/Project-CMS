using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MyCMS.Application.DTOs
{
    public class PageTemplateDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        [Required]
        public string BackgroundColor { get; set; } = "#ffffff";
        [Required]
        public string FontStyle { get; set; } = "sans-serif";
        [Required]
        public string HeaderColor { get; set; } = "#333333";
        [Required]
        public string FooterColor { get; set; } = "#111111";

        public bool ShowSidebarLeft { get; set; } = true;
        public bool ShowSidebarRight { get; set; } = true;
        public bool ShowFooter { get; set; } = true;
    }
}