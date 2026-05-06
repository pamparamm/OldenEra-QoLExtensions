using System;
using System.Collections.Generic;
using System.Linq;

namespace QoLExtensions.Extensions;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
        where T : IEquatable<T>
    {
        public IEnumerable<T> Replace(T valueToReplace, IEnumerable<T> replaceTo)
        {
            T[] replacementResult = null;
            foreach (var value in source)
            {
                if (value.Equals(valueToReplace))
                {
                    replacementResult ??= replaceTo.ToArray();

                    foreach (var replacementValue in replacementResult)
                        yield return replacementValue;
                }
                else
                    yield return value;
            }
        }
    }
}