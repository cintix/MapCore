using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Cintix.Mapping.Engine;

internal static class MapEngine
{
    private static readonly ConcurrentDictionary<(Type, Type), object> _cache = new();
    public static bool StrictMode { get; set; } = true;

    public static TDest Map<TSource, TDest>(TSource source)
        where TDest : new()
    {
        if (source == null) return default!;

        var key = (typeof(TSource), typeof(TDest));

        var func = (Func<TSource, TDest>)_cache.GetOrAdd(
            key,
            _ => MapBuilder.BuildMapFunc<TSource, TDest>(_cache, StrictMode));

        return func(source);
    }

    public static TDest Map<TSource, TDest>(TSource source, Action<TSource, TDest> overrideMap)
        where TDest : new()
    {
        var dest = Map<TSource, TDest>(source);
        overrideMap?.Invoke(source, dest);
        return dest;
    }

    public static IReadOnlyList<TDest> MapList<TSource, TDest>(IReadOnlyList<TSource> source)
        where TDest : new()
    {
        if (source == null || source.Count == 0)
            return Array.Empty<TDest>();

        var func = (Func<TSource, TDest>)_cache.GetOrAdd(
            (typeof(TSource), typeof(TDest)),
            _ => MapBuilder.BuildMapFunc<TSource, TDest>(_cache, StrictMode));

        var result = new TDest[source.Count];

        for (int i = 0; i < source.Count; i++)
        {
            result[i] = func(source[i]);
        }

        return result;
    }

    public static void Validate<TSource, TDest>()
        where TDest : new()
    {
        _ = MapBuilder.BuildMapFunc<TSource, TDest>(_cache, StrictMode);
    }
}