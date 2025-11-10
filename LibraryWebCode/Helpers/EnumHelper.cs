using LibraryWebCode.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryWebCode.Helpers;

public static class EnumHelper
{
    public static List<SelectListItem> ToSelectList<TEnum>() where TEnum : Enum
    {
        return Enum.GetValues(typeof(TEnum))
                   .Cast<TEnum>()
                   .Select(e => new SelectListItem
                   {
                       Text = e.ToString(),
                       Value = e.ToString()
                   })
                   .ToList();
    }
}
