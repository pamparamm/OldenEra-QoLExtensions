using System;
using System.Collections.Generic;
using System.Linq;
using QoLExtensions.Extensions;

namespace QoLExtensions.Common;

public static class ConfigUtils
{
    public const string Separator = ", ";
    public const string DefaultValueKey = "default";

    public static string[] StringToArray(string configValue, IEnumerable<string> defaultValues,
        string defaultValueKey = DefaultValueKey, string valueSeparator = Separator)
    {
        var values = configValue.Split(valueSeparator,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (defaultValues != null)
            values = values
                .Replace(defaultValueKey, defaultValues)
                .ToArray();

        return values;
    }
}