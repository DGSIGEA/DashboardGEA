using System.Text.Json;

namespace IndicadoresNetCore.Help
{
    public static class ExtensionMethods
    {
        public static int ToInt32(this object value, int defaultValue = 0)
        {
            try
            {
                return Convert.ToInt32(value);

            }
            catch
            {
                return defaultValue;
            }
        }

        public static void SetObjectAsJson<T>(this ISession session, string key, T data)
        {
            try
            {
                session.SetString(key, JsonSerializer.Serialize(data));
            }
            catch (NotSupportedException ex)
            {
                session.SetString(key, ex.Message);
            }
        }

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            bool success = session.TryGetValue(key, out var data);
            if (success)
            {
                try
                {
                    return JsonSerializer.Deserialize<T>(data);
                }
                catch (JsonException ex)
                {
                    return default;
                }
                catch (NotSupportedException ex)
                {
                    return default;
                }
            }
            else
            {
                return default;
            }
        }
    }
}
