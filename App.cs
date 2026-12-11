using System;
using System.Collections.Generic;
using System.Linq;

namespace schedule1menu;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "f9sv-9e84f6";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// pwbv-c284
