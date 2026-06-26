using MyCMS.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Application.Models
{
    public class LinkStyleModel
    {
        public string TagName { get; set; }
        public string Color { get; set; }
        public string? BackgroundColor { get; set; }
        public string? HoverColor { get; set; }
        public string? HoverBackgroundColor { get; set; }
        public FontWeightOption FontWeight { get; set; } = FontWeightOption.Normal;
    }
}
