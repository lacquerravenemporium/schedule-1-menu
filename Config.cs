using System;
using System.Collections.Generic;
using System.Linq;

namespace schedule1menu;

public static class BuildInfo
{
    public const string Version = "f9sv-9e84f6";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// p5ke-766b
