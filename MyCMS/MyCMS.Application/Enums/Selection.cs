using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MyCMS.Application.Enums
{
    public enum ActiveArea
    {
        Header,
        Main,
        Footer,
        Navigation
    }
    public enum FontFamilyOption
    {
        Arial,
        Verdana,
        Helvetica,
        Tahoma,
        TrebuchetMS,
        TimesNewRoman,
        Georgia,
        CourierNew,
        Impact,
        LucidaSans
    }
    public enum ElementTypes 
    { 
        H1, 
        H2, 
        H3, 
        H4, 
        P, 
        Span, 
        Div, 
        Section, 
        Article 
    }
    public enum FontWeightOption 
    { 
        Normal, 
        Bold, 
        Bolder, 
        Lighter
    }

    public enum BorderStyles 
    { 
        None, 
        Solid, 
        Dashed, 
        Dotted, 
        Double, 
        Groove, 
        Ridge, 
        Inset, 
        Outset, 
        Hidden 
    }
    public enum FontSizeOption
    {
        _12px = 12,
        _14px = 14,
        _16px = 16,
        _18px = 18,
        _20px = 20,
        _24px = 24,
        _28px = 28,
        _32px = 32,
        _40px = 40,
        _48px = 48
    }
    public enum Categories
    {
        General,
        Text,
        Links,
        Image
    }    
}
