using System.Text.RegularExpressions;

namespace VikingLogixUtility.RegEx
{
    internal static partial class RegularExpressions
    {
        [GeneratedRegex(@"^(?:25[0-5]|2[0-4][0-9]|1?[0-9]?[0-9])(?:\.(?:25[0-5]|2[0-4][0-9]|1?[0-9]?[0-9])){3}$")]
        public static partial Regex MappingFilter();
    }
}
