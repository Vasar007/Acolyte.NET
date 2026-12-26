using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Acolyte.Linq.Expressions;

internal static class CheckedConversion
{
    public static UnaryExpression Create(Expression expression, Type type)
    {
        UnaryExpression conversion = Expression.ConvertChecked(expression, type);

        // Expression trees know only the unchecked operator of a type such as Int128.
        return conversion.Method is { Name: "op_Explicit" } method && FindCheckedForm(method) is { } checkedForm
            ? Expression.ConvertChecked(expression, type, checkedForm)
            : conversion;
    }

    private static MethodInfo? FindCheckedForm(MethodInfo method)
    {
        // Operators with the same parameter can differ only in the return type.
        return method.DeclaringType?
            .GetMember("op_CheckedExplicit", MemberTypes.Method, BindingFlags.Public | BindingFlags.Static)
            .Cast<MethodInfo>()
            .SingleOrDefault(other => other.ReturnType == method.ReturnType
                && other.GetParameters()[0].ParameterType == method.GetParameters()[0].ParameterType);
    }
}
