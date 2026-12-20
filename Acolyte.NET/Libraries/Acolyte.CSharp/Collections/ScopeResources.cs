using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Acolyte.Collections;

internal static class ScopeResources
{
    internal static bool RemoveInstance<T>(List<T> resources, object target) where T : class?
    {
        // Compact in registration order. Do not resize the list while using the span.
        var items = CollectionsMarshal.AsSpan(resources);
        int write = 0;
        while (write < items.Length && !ReferenceEquals(items[write], target)) ++write;
        if (write == items.Length) return false;

        for (int read = write + 1; read < items.Length; ++read)
        {
            if (!ReferenceEquals(items[read], target))
            {
                items[write++] = items[read];
            }
        }

        resources.RemoveRange(write, items.Length - write);
        return true;
    }
}
