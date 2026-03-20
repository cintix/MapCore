using System;
using System.Collections.Generic;
using Cintix.Mapping;
using Cintix.Mapping.Engine;

namespace Cintix.Mapping;

public static class MapCore
{
    public static bool StrictMode
    {
        get => MapEngine.StrictMode;
        set => MapEngine.StrictMode = value;
    }

    public static TDest Map<TSource, TDest>(TSource source)
        where TDest : new()
        => MapEngine.Map<TSource, TDest>(source);

    public static TDest Map<TSource, TDest>(TSource source, Action<TSource, TDest> overrideMap)
        where TDest : new()
        => MapEngine.Map(source, overrideMap);

    public static IReadOnlyList<TDest> MapList<TSource, TDest>(IReadOnlyList<TSource> source)
        where TDest : new()
        => MapEngine.MapList<TSource, TDest>(source);

    public static void Validate<TSource, TDest>()
        where TDest : new()
        => MapEngine.Validate<TSource, TDest>();
}