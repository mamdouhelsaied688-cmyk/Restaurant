using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.Json;

namespace Resturant_MVC.Models
{
    public static class SessionsExtensions
    {
        public static void Set<T> (this ISession session,string Key, T Value )
        {
            session.SetString(Key,JsonSerializer.Serialize (Value));

        }
        public static T Get<T>(this ISession session, string Key)
        {
            var json = session.GetString(Key);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}
