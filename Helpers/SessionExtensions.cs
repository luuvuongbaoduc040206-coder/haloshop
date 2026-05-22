using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Helpers
{
    public static class SessionExtensions
    {
        // Thuật thức ép kiểu Object thành Json chuỗi để lưu vào Session
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Thuật thức lấy chuỗi Json từ Session và ép ngược lại thành Object ban đầu
        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}