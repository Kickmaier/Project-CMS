using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Application.DTOs
{
    public class PageTemplateDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; } = string.Empty;
        public string? Name { get; set; } = string.Empty;

        public string? BackgroundColor { get; set; } = "#ffffff";
        public string? FontStyle { get; set; } = "sans-serif";
        public string? HeaderColor { get; set; } = "#333333";
        public string FooterColor { get; set; } = "#111111";

        public bool ShowSidebarLeft { get; set; } = true;
        public bool ShowSidebarRight { get; set; } = true;
        public bool ShowFooter { get; set; } = true;
    }
}
