using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Cintix.Mapping.Engine;

internal static class MapBuilder
{
    public static Func<TSource, TDest> BuildMapFunc<TSource, TDest>(
        ConcurrentDictionary<(Type, Type), object> cache,
        bool strictMode)
        where TDest : new()
    {
        var sourceType = typeof(TSource);
        var destType = typeof(TDest);

        var sourceProps = sourceType.GetProperties();
        var destProps = destType.GetProperties();

        var sourceDict = sourceProps.ToDictionary(p => p.Name);

        var sourceParam = Expression.Parameter(sourceType, "src");
        var bindings = new List<MemberBinding>();

        foreach (var dProp in destProps)
        {
            if (!dProp.CanWrite) continue;

            if (!sourceDict.TryGetValue(dProp.Name, out var sProp))
            {
                if (strictMode)
                    throw new InvalidOperationException($"Missing property: {dProp.Name}");
                continue;
            }

            var sourceValue = Expression.Property(sourceParam, sProp);

            if (dProp.PropertyType.IsAssignableFrom(sProp.PropertyType))
            {
                bindings.Add(Expression.Bind(dProp, sourceValue));
                continue;
            }

            var nestedKey = (sProp.PropertyType, dProp.PropertyType);

            if (cache.ContainsKey(nestedKey))
            {
                var mapMethod = typeof(MapCore)
                    .GetMethod(nameof(MapCore.Map))
                    .MakeGenericMethod(sProp.PropertyType, dProp.PropertyType);

                var mappedValue = Expression.Call(mapMethod, sourceValue);
                bindings.Add(Expression.Bind(dProp, mappedValue));
                continue;
            }

            if (strictMode)
                throw new InvalidOperationException($"No mapping for {dProp.Name}");
        }

        var body = Expression.MemberInit(Expression.New(destType), bindings);

        return Expression.Lambda<Func<TSource, TDest>>(body, sourceParam).Compile();
    }
}