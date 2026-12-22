using System.Collections.Concurrent;

namespace WebApplication1.Infrastructure
{
    /// <summary>Sohbette çevrimiçi olan kullanıcıları (bağlantı sayısıyla) takip eder.</summary>
    public class OnlineUserTracker
    {
        private readonly ConcurrentDictionary<int, int> _connections = new();

        /// <returns>Kullanıcı yeni çevrimiçi olduysa true</returns>
        public bool Connected(int userId)
        {
            var count = _connections.AddOrUpdate(userId, 1, (_, c) => c + 1);
            return count == 1;
        }

        /// <returns>Kullanıcının son bağlantısı da kapandıysa true</returns>
        public bool Disconnected(int userId)
        {
            while (_connections.TryGetValue(userId, out var count))
            {
                if (count <= 1)
                {
                    if (_connections.TryRemove(new KeyValuePair<int, int>(userId, count)))
                        return true;
                }
                else if (_connections.TryUpdate(userId, count - 1, count))
                {
                    return false;
                }
            }
            return false;
        }

        public bool IsOnline(int userId) => _connections.ContainsKey(userId);

        public IReadOnlyCollection<int> OnlineUserIds => _connections.Keys.ToList();
    }
}
