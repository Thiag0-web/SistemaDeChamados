using SistemaDeChamados.Domain.Entities;
using SistemaDeChamados.Domain.Enums;
using SistemaDeChamados.Domain.ValueObjects;

namespace SistemaDeChamados.Domain.Services
{
    public interface IChamadoBuilder
    {
        IChamadoBuilder ComInformacoes(ChamadoInformacoes informacoes);
        IChamadoBuilder ComUrgencia(NivelUrgencia urgencia);
        IChamadoBuilder ComPrevisaoResolucaoEmHoras(int horasPrevistas);
        Chamado Build();
    }
}
