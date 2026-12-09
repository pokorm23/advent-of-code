using System.Reflection;
using System.Runtime.CompilerServices;

namespace Pokorm.AdventOfCode;

public static class UnionHelper
{
    public static bool IsUnion(Type type) => type.GetCustomAttribute<UnionAttribute>() is not null;

    public static IReadOnlyList<Type> GetUnionCaseTypes(Type unionType)
    {
        if (!IsUnion(unionType))
        {
            throw new ArgumentException($"{unionType.Name} is not a C# union type.", nameof(unionType));
        }

        return unionType
               .GetMethods(BindingFlags.Public | BindingFlags.Instance)
               .Where(m => m.Name == "TryGetValue")
               .Select(m => m.GetParameters())
               .Where(p => p.Length == 1 && p[0].IsOut)
               .Select(p => p[0].ParameterType.GetElementType()!)
               .ToArray();
    }
}
