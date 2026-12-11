using System;
using System.Collections.Generic;
using System.Linq;

namespace deadbydaylightmenu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "7dg9-2cbe90";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// 87hv-29f3
