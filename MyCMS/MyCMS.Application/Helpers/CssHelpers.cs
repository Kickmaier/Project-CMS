using MyCMS.Application.Enums;
using MyCMS.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace MyCMS.Application.Helpers
{
    public static class CssHelpers
    {
        public static string ToCssString(StyleFormModel model)
        {
            var sb = new StringBuilder();

            sb.Append($"font-family: {model.FontFamily};");
            sb.Append($"font-size: {(int)model.FontSize}px;");
            sb.Append($"font-weight: {model.FontWeight.ToString().ToLower()};");
            if (!string.IsNullOrEmpty(model.Width)) sb.Append($"width: {model.Width};");
            if (!string.IsNullOrEmpty(model.Height)) sb.Append($"height: {model.Height};");

            if (!string.IsNullOrEmpty(model.BackgroundColor)) sb.Append($"background-color:{model.BackgroundColor};");
            

            if (!string.IsNullOrEmpty(model.TextColor)) sb.Append($"color: {model.TextColor};");

            if (model.UseBackgroundImage && !string.IsNullOrEmpty(model.BackgroundImageUrl))
                sb.Append($"background-image: url('{model.BackgroundImageUrl}');");

            if (!string.IsNullOrEmpty(model.BorderRadius)) sb.Append($"border-radius: {model.BorderRadius};");


            if (model.BorderStyle != BorderStyles.None)
            {
                sb.Append($"border-style: {model.BorderStyle.ToString().ToLower()};");
                if (!string.IsNullOrEmpty(model.BorderWidth)) sb.Append($"border-width: {model.BorderWidth};");
                if (!string.IsNullOrEmpty(model.BorderColor)) sb.Append($"border-color: {model.BorderColor};");
            }

            if (model.TagStyles != null && model.TagStyles.Count > 0)
            {
                sb.Append(GenerateTagCss(model.TagStyles));
            }
            if (model.LinkStyles != null && model.LinkStyles.Count > 0)
            {
                sb.Append(GenerateLinkCss(model.LinkStyles));
            }
            return sb.ToString();
        }

        public static TagStyleModel GetTagStyle(List<TagStyleModel> styles, ElementTypes tag)
        {
            var style = styles.FirstOrDefault(t => t.Tag == tag);

            if (style == null)
            {
                style = new TagStyleModel { Tag = tag };
                styles.Add(style);
            }
            return style;
        }
        public static LinkStyleModel GetLinkStyle(List<LinkStyleModel> styles, string tagName)
        {
            var style = styles.FirstOrDefault(s => s.TagName == tagName);

            if (style == null)
            {
                style = new LinkStyleModel { TagName = tagName };
                styles.Add(style);
            }
            return style;
        }
        public static string GenerateTagCss(List<TagStyleModel> styles)
        {
            var sb = new StringBuilder();
            foreach (var style in styles)
            {
                string fontSize = style.FontSize.ToString().Replace("_", "");

                sb.Append($"{style.Tag.ToString().ToLower()} {{ ");
                sb.Append($"font-weight: {style.FontWeight.ToString().ToLower()}; ");
                sb.Append($"font-size: {fontSize}; ");
                sb.Append("} ");
            }
            return sb.ToString();
        }
        public static string GenerateLinkCss(List<LinkStyleModel> styles)
        {
            var sb = new StringBuilder();
            foreach (var style in styles)
            {
                sb.Append($"{style.TagName.ToLower()} {{ ");
                sb.Append($"color: {style.Color}; ");
                sb.Append($"font-weight: {style.FontWeight.ToString().ToLower()}; ");

                if (!string.IsNullOrEmpty(style.BackgroundColor))
                    sb.Append($"background-color: {style.BackgroundColor}; ");

                sb.Append("} ");

                if (!string.IsNullOrEmpty(style.HoverColor))
                {
                    sb.Append($"{style.TagName.ToLower()}:hover {{ color: {style.HoverColor}; }} ");
                }
            }
            return sb.ToString();
        }

        public static string GetCssFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "{}") return string.Empty;
            try
            {
                var model = JsonSerializer.Deserialize<StyleFormModel>(json);
                Console.WriteLine($"============{ToCssString(model)}");
                return model != null ? ToCssString(model) : string.Empty;
            } 
            catch { return string.Empty; }
        }  
    }
}


