using MyCMS.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyCMS.Application.Models
{
    public class TagStyleModel
    {
        public ElementTypes Tag { get; set; }
        public FontWeightOption FontWeight { get; set; } = FontWeightOption.Normal;
        public FontSizeOption FontSize { get; set; } = FontSizeOption._16px;
        public FontFamilyOption FontFamily { get; set; } = FontFamilyOption.Arial;
    }
}