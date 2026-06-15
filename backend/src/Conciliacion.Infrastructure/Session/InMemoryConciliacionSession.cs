using Conciliacion.Application.Interfaces;
using Conciliacion.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace Conciliacion.Infrastructure.Session;

public class InMemoryConciliacionSession(IMemoryCache cache) : IConciliacionSession
{
    private static readonly TimeSpan Expiry = TimeSpan.FromHours(8);

    private static string Key(string sessionId) => $"conciliacion:{sessionId}";

    public void Cargar(ConciliacionJson json, string sessionId) =>
        cache.Set(Key(sessionId), json, Expiry);

    public ConciliacionJson? Obtener(string sessionId) =>
        cache.TryGetValue(Key(sessionId), out ConciliacionJson? json) ? json : null;

    public bool Existe(string sessionId) =>
        cache.TryGetValue(Key(sessionId), out _);
}
