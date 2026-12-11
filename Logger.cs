using System;
using System.Collections.Generic;
using System.Linq;

namespace deadbydaylightmenu;

public static class BuildInfo
{
    public const string Version = "7dg9-2cbe90";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// ujmy-e0a0
