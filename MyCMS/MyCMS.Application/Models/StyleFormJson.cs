using MyCMS.Application.Enums;
using MyCMS.Application.Models;
using System.Text.Json.Serialization;

public class StyleFormModel
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FontFamilyOption FontFamily { get; set; } = FontFamilyOption.Arial;
    public ElementTypes ElementType { get; set; } = ElementTypes.P;
    public FontSizeOption FontSize { get; set; } = FontSizeOption._12px;
    public FontWeightOption FontWeight { get; set; } = FontWeightOption.Normal;
    public BorderStyles BorderStyle { get; set; } = BorderStyles.Solid;
    public string? BackgroundColor { get; set; } = "#ffffff";
    public string? TextColor { get; set; } = "#000000";
    public string? BackgroundImageUrl { get; set; }
    public bool UseBackgroundImage { get; set; }
    public string? BackgroundImmageOpacity { get; set; }
    public string? BorderWidth { get; set; } = "2px";
    public string? BorderColor { get; set; } = "#ffffff";
    public string? BorderRadius { get; set; }
    public string? Width { get; set; }
    public string? Height { get; set; }
    public bool IsButton { get; set; }
   
    public string? ButtonHoverColor { get; set; } = "ffffff";
    public string? ContentImageUrl { get; set; }
    public bool HasContentImage { get; set; }
    public string? ImagePosition { get; set; } = "top-left";
    

    public List<TagStyleModel> TagStyles { get; set; } = new();
    public List<LinkStyleModel> LinkStyles { get; set; } = new();

    public TagStyleModel GetTagStyle(ElementTypes tag)
    {
        var style = TagStyles.FirstOrDefault(t => t.Tag == tag);
        if (style == null)
        {
            style = new TagStyleModel { Tag = tag };
            TagStyles.Add(style);
        }
        return style;
    }
}
