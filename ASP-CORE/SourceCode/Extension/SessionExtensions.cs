using Newtonsoft.Json;

namespace _31241026274_NguyenLinhThuyTrang.Extension;

public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    {
        var json = JsonConvert.SerializeObject(value, Formatting.Indented,
            new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

        session.SetString(key, json);
    }

    public static T Get<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null
            ? Activator.CreateInstance<T>()
            : JsonConvert.DeserializeObject<T>(value);
    }
}