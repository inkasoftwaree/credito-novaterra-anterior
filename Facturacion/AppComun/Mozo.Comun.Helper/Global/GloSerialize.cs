using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Web;

using Mozo.Comun.Helper.Enu;

namespace Mozo.Comun.Helper.Global;

public class FixedDecimalJsonConverter : JsonConverter<decimal>
{
    public override decimal Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        string stringValue = reader.GetString();
        return string.IsNullOrWhiteSpace(stringValue)
            ? default
            : decimal.Parse(stringValue, CultureInfo.InvariantCulture);
    }

    public override void Write(
        Utf8JsonWriter writer,
        decimal value,
        JsonSerializerOptions options)
    {
        string numberAsString = value.ToString("F2", CultureInfo.InvariantCulture);
        writer.WriteStringValue(numberAsString);
    }
}
public static partial class Glo
{
    public static readonly IEnumerable<string> MimeTypesCompress = new[]
    {
        "image/svg+xml",
        "application/atom+xml",
        // General
        "text/plain",
        // Static files
        "text/css",
        "application/javascript",
        // MVC
        "text/html",
        "application/xml",
        "text/xml",
        "application/json",
        "text/json"
    };

    public static string ToParam(this object obj)
    {
        var properties = from p in obj.GetType().GetProperties()
                         where p.GetValue(obj, null) != null
                         select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

        return string.Join("&", properties.ToArray());
    }

    public static List<T> AsNotNull<T>(this List<T> original)
    {
        if (original == null)
            return new List<T>();
        return original;
        //return original ?? Enumerable.Empty<T>();
    }

    public static IEnumerable<T> AsNotNull<T>(this IEnumerable<T> original)
    {
        return original ?? Enumerable.Empty<T>();
    }

    public static string Serializa(this object value)
    {
        if (value.EsNulo()) return "";

        var options = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            WriteIndented = false,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            IgnoreReadOnlyProperties = true,
            IgnoreReadOnlyFields = true,

            //IgnoreNullValues = true
        };

        return JsonSerializer.Serialize(value, options);
    }

    public static List<T> DeserializaLista<T>(this string data)
    {
        if (data.EsNulo()) return new List<T>();
        var options = new JsonSerializerOptions
        {
            AllowTrailingCommas = true,
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            //IgnoreNullValues = true
        };
        return JsonSerializer.Deserialize<List<T>>(data, options);
    }

    //public static object Deserializa2<T>(this string data)
    //{
    //    JsonSerializerOptions options = new JsonSerializerOptions
    //    {
    //        AllowTrailingCommas = true
    //    };
    //    return JsonSerializer.Deserialize<T>(data, options);
    //}
    public static T Deserializa<T>(this string data)
    {
        if (data.EsNulo()) return default;

        JsonSerializerOptions options = new()
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString,

            AllowTrailingCommas = true,
        };


        //JsonSerializerOptions options = new JsonSerializerOptions
        //{
        //    AllowTrailingCommas = true,
        //};
        return JsonSerializer.Deserialize<T>(data, options);
    }


    public class FixedDecimalJsonConverter : JsonConverter<float>
    {
        public override float Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string stringValue = reader.GetString();
            return string.IsNullOrWhiteSpace(stringValue)
                ? default
                : float.Parse(stringValue, CultureInfo.InvariantCulture);
        }

        public override void Write(
            Utf8JsonWriter writer,
            float value,
            JsonSerializerOptions options)
        {
            string numberAsString = value.ToString("F2", CultureInfo.InvariantCulture);
            writer.WriteStringValue(numberAsString);
        }
    }
    public static T DeserializaByte<T>(this byte[] bytee)
    {
        if (bytee == null || bytee.Length == 0)
            return default;

        var options = new JsonSerializerOptions
        {
            AllowTrailingCommas = true
        };

        return JsonSerializer.Deserialize<T>(bytee, options);
    }

    public static async Task<T> DeserializaStream<T>(this Stream stream)
    {
        if (stream == null || stream.CanRead == false)
            return default;

        var options = new JsonSerializerOptions
        {
            AllowTrailingCommas = true
        };

        return await JsonSerializer.DeserializeAsync<T>(stream, options);
    }

    public static async Task<string> StreamToStringAsync(Stream stream)
    {
        string content = null;

        if (stream != null)
            using (var sr = new StreamReader(stream))
            {
                content = await sr.ReadToEndAsync();
            }

        return content;
    }

    public static string GetQueryString2(this object obj, string prefix = null)
    {
        List<string> list = new List<string>();
        PropertyInfo[] propertyLst = obj.GetType().GetProperties();
        foreach (PropertyInfo p in propertyLst)
        {
            object v = p.GetValue(obj, null);
            if (v != null && v.NoNulo())
            {
                string k = prefix != null ? prefix + "." + p.Name : p.Name;


                string pr = (v != null && v.GetType().Name != "String" && v.GetType().Name != "Int32") ?
                    GetQueryString2(v, k) :
                    Uri.EscapeDataString(k) + "=" + Uri.EscapeDataString(v.Text());

                list.Add(pr);
            }


        }

        //var properties = from p in obj.GetType().GetProperties()
        //                 where p.GetValue(obj, null) != null
        //                 select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

        return string.Join("&", list.ToArray());
    }

    private static bool IsNullableType(Type type)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
    }

    public static T GetBasicAttr<T>(this T obj)
    {
        var InfoList = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetCustomAttributes(typeof(BasicAttrAttribute), false).Count() == 1);

        var NewObjec = Activator.CreateInstance<T>();
        //T NewObjec = new  default(T); // obj.GetType();

        var t = NewObjec.GetType();

        foreach (var Info in InfoList)
        {
            var Value = Info.GetValue(obj, null);

            var propertyType = Info.PropertyType;
            var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
            if (Value != null) Value = Convert.ChangeType(Value, targetType);

            var PropertySource = t.GetProperty(Info.Name);

            PropertySource.SetValue(NewObjec, Value, null);
        }

        //object ret = prop != null ? prop.GetValue(obj, null) : null;

        return NewObjec;
    }


    public static T SetValueFilterDefault<T>(this T Target, object Source)
    {
        var tTarget = Target.GetType();
        var tSource = Source.GetType();
        string[] PropertyCol =
        {
            "CoEmpresa", // Property to enterprice
            "PageSize", "PageIndex", // Property to pagination
            "FeInicio", "FeFinal","NoInputSearch", // Property to Search
            "CoEstReg"// Property to Status
        };

        foreach (var NoProperty in PropertyCol)
        {
            var PropertyTarget = tTarget.GetProperty(NoProperty);
            var PropertySource = tSource.GetProperty(NoProperty);

            if (PropertyTarget != null && PropertySource != null)
            {
                var Value = PropertySource.GetValue(Source, null);

                if (PropertyTarget.Name == "FeInicio" || PropertyTarget.Name == "FeFinal")
                {
                    Value = Value.Text().FechaBd();
                }

                var propertyType = PropertyTarget.PropertyType;
                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                if (Value != null) Value = Convert.ChangeType(Value, targetType);
                PropertyTarget.SetValue(Target, Value, null);
            }
        }
        return Target;
    }

    public static T SetValueDefault<T>(this T Target, object Source)
    {
        var tTarget = Target.GetType();
        var tSource = Source.GetType();
        string[] PropertyCol =
        {
            "CoEmpresa", "CoUsuarioLogin", "CoEstReg", "FlSitReg", "FeCre", // Property to audity
            "PageSize", "PageIndex", "RowsCount", // Property to pagination
            "NoArchivo", "NoExtension","NoInputSearch" // Other
        };

        foreach (var NoProperty in PropertyCol)
        {
            var PropertyTarget = tTarget.GetProperty(NoProperty);
            var PropertySource = tSource.GetProperty(NoProperty);

            if (PropertyTarget != null && PropertySource != null)
            {
                var Value = PropertySource.GetValue(Source, null);

                var propertyType = PropertyTarget.PropertyType;
                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                if (Value != null) Value = Convert.ChangeType(Value, targetType);
                PropertyTarget.SetValue(Target, Value, null);
            }
        }
        return Target;
    }

    public static T Mapper<T>(this object obj) //where T : new()
    {
        if (obj == null)
            return (T)obj;
        //Assembly assem = typeof(T).Assembly;
        ////T instance = null System.DBNull.Value;
        ////T instance;

        //return obj.GetType().MakeByRefType();

        var t = obj.GetType();


        //return Activator.CreateInstance<T>();


        //return (T)new object { };


        IEnumerable<PropertyInfo> InfoList = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        //.Where(p => p.GetCustomAttributes(typeof(BasicAttrAttribute), false).Count() == 1);

        var NewObjec = Activator.CreateInstance<T>();
        //T NewObjec = new  default(T); // obj.GetType();

        var t2 = NewObjec.GetType();

        foreach (var Info in InfoList)
        {
            var Value = Info.GetValue(obj, null);

            var propertyType = Info.PropertyType;
            var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
            if (Value != null) Value = Convert.ChangeType(Value, targetType);

            var PropertySource = t2.GetProperty(Info.Name);

            PropertySource.SetValue(NewObjec, Value, null);
        }

        //object ret = prop != null ? prop.GetValue(obj, null) : null;

        return NewObjec;
    }


    public static int? EstadoPagina<T>(this T obj)
    {
        Type t = null;
        //int? CoEstadoPagina = null;
        if (obj == null) return null;

        t = obj.GetType();
        var property = t.GetProperty("CoEstadoPagina");
        if (property != null)
        {
            var valueOrigin = property.GetValue(obj, null);
            if (valueOrigin != null)
            {
                if (int.Parse(valueOrigin.ToString()) == EnuCommon.CoEstadoPagina.Nuevo)
                    return EnuCommon.CoEstadoPagina.Nuevo;
                if (int.Parse(valueOrigin.ToString()) == EnuCommon.CoEstadoPagina.Edicion)
                    return EnuCommon.CoEstadoPagina.Edicion;
            }
        }

        return null;
    }

    public static T StateModel<T>(this T obj)
    {
        Type t = null;
        int? CoEstadoPagina = null;
        if (obj == null)
        {
            obj = Activator.CreateInstance<T>();
            t = obj.GetType();
            CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
        }
        else
        {
            t = obj.GetType();
            CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
        }

        var PropertyTarget = t.GetProperty("CoEstadoPagina");
        if (PropertyTarget != null) PropertyTarget.SetValue(obj, CoEstadoPagina, null);
        return obj;
    }

    public static T With<T>(this T item, Action<T> action)
    {
        action(item);
        return item;
    }

    public static T AssignNotNullProperties<T>(this T origin, object assign)
    {
        var tOrigin = origin.GetType();
        var tAssign = assign.GetType();
        IEnumerable<PropertyInfo> PropertyList = tAssign.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var Property in PropertyList)
        {
            var PropertyOrigin = tOrigin.GetProperty(Property.Name);

            if (PropertyOrigin != null && PropertyOrigin.PropertyType.IsClass == false)// .FullName == Property.PropertyType.FullName
            {
                var ValueOrigin = PropertyOrigin.GetValue(origin, null);
                if (ValueOrigin == null)
                {
                    var ValueAssign = Property.GetValue(assign, null);
                    var propertyAssignType = Property.PropertyType;
                    var AssignType = IsNullableType(propertyAssignType)
                        ? Nullable.GetUnderlyingType(propertyAssignType)
                        : propertyAssignType;
                    //if (!Property.GetType().IsClass)
                    //{
                    if (ValueAssign != null)
                    {
                        ValueAssign = Convert.ChangeType(ValueAssign, AssignType);
                        PropertyOrigin.SetValue(origin, ValueAssign, null);
                    }
                    //}
                }
            }
        }

        return origin;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class BasicAttrAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class LangAttribute : Attribute
    {
    }
}