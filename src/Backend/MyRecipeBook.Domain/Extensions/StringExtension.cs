using System.Diagnostics;
using System.Net.NetworkInformation;

namespace MyRecipeBook.Domain.Extensions;

public static class StringExtension
{
    public static bool IsNotEmpty(this string? value)
    { 
         return !string.IsNullOrWhiteSpace(value);
    }
}
