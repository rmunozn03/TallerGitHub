using Conciliacion.Domain.Entities;

namespace Conciliacion.Application.Interfaces;

public interface IConciliacionSession
{
    void Cargar(ConciliacionJson json, string sessionId);
    ConciliacionJson? Obtener(string sessionId);
    bool Existe(string sessionId);
}
