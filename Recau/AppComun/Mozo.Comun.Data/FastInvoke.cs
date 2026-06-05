using System.Linq.Expressions;
using System.Reflection;

namespace Mozo.Comun.Data;

/// <summary>
///     Bei Gefallen würde es mich freuen davon zu hören. Schreibt eine Mail an "matthias.malsy" an die "sdx-ag.de".
/// </summary>
public class FastInvoke
{
    public static Func<T, TReturn> BuildTypedGetter<T, TReturn>(PropertyInfo propertyInfo)
    {
        var reflGet = (Func<T, TReturn>)
            Delegate.CreateDelegate(typeof(Func<T, TReturn>), propertyInfo.GetGetMethod());
        return reflGet;
    }

    public static Action<T, TProperty> BuildTypedSetter<T, TProperty>(PropertyInfo propertyInfo)
    {
        var reflSet = (Action<T, TProperty>)Delegate.CreateDelegate(
            typeof(Action<T, TProperty>), propertyInfo.GetSetMethod());
        return reflSet;
    }

    //private static bool IsNullableType(Type type)
    //{
    //    return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
    //}

    public static Action<T, object> BuildUntypedSetter<T>(PropertyInfo propertyInfo)
    {
        var targetType = propertyInfo.DeclaringType;
        //Type propertyType = propertyInfo.PropertyType;
        var methodInfo = propertyInfo.GetSetMethod();
        var exTarget = Expression.Parameter(targetType, "t");

        // obj = Convert.ChangeType(obj, targetType2);
        var exValue = Expression.Parameter(typeof(object), "p");
        // wir betreiben ein anObject.SetPropertyValue(object)

        //Type type = typeof(object);
        //var lambda = Expression.Lambda(
        //    Expression.Constant(true),
        //    Expression.Parameter(type, "parameter"));

        var exBody = Expression.Call(exTarget, methodInfo, Expression.Convert(exValue, propertyInfo.PropertyType));
        //var exBody = Expression.Call(exTarget, methodInfo, Expression.Convert( exValue, propertyInfo.PropertyType));

        var lambda = Expression.Lambda<Action<T, object>>(exBody, exTarget, exValue);
        //(t, p) => t.set_StringValue(Convert(p))

        var action = lambda.Compile();
        return action;
    }

    public static Func<T, object> BuildUntypedGetter<T>(PropertyInfo propertyInfo)
    {
        var targetType = propertyInfo.DeclaringType;
        var methodInfo = propertyInfo.GetGetMethod();
        var returnType = methodInfo.ReturnType;

        var exTarget = Expression.Parameter(targetType, "t");
        var exBody = Expression.Call(exTarget, methodInfo);
        var exBody2 = Expression.Convert(exBody, typeof(object));

        var lambda = Expression.Lambda<Func<T, object>>(exBody2, exTarget);
        // t => Convert(t.get_Foo())

        var action = lambda.Compile();
        return action;
    }
}