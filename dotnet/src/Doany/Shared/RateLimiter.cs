namespace Doany;

/// <summary>
/// キーごとの回数制限 (メモリ上。Pod は 1 つなので共有しない)。直近 window の間に受け付けた時刻を持ち、limit 回を超えたら断る
/// </summary>
public sealed class RateLimiter(int limit, TimeSpan window)
{
    readonly Dictionary<string, List<long>> hits = new(StringComparer.Ordinal);
    readonly Lock gate = new();

    /// <summary>1 回分を数える。上限を超えていれば数えずに断り、次に空く時刻までの秒数を返す (通るなら null)</summary>
    public int? Take(string key, long nowMs)
    {
        lock (gate)
        {
            var since = nowMs - (long)window.TotalMilliseconds;
            var list = hits.TryGetValue(key, out var l) ? l : hits[key] = [];
            list.RemoveAll(t => t <= since);
            if (list.Count >= limit)
                return Math.Max(1, (int)Math.Ceiling((list[0] + window.TotalMilliseconds - nowMs) / 1000));
            list.Add(nowMs);
            return null;
        }
    }

    /// <summary>期限の切れた記録を捨てる (起動したときから 10 分ごとに呼ぶ)</summary>
    public void Prune(long nowMs)
    {
        lock (gate)
        {
            var since = nowMs - (long)window.TotalMilliseconds;
            foreach (var (key, list) in hits.ToList())
                if (!list.Exists(t => t > since)) hits.Remove(key);
        }
    }

    public int Count { get { lock (gate) return hits.Count; } }
}
