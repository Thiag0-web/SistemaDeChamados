using SistemaDeChamados.Domain.Enums;

namespace SistemaDeChamados.Domain.Services
{
    public interface IClassificadorIaAdapter
    {
        NivelUrgencia ClassificarUrgencia(string descricaoProblema);
        int PreverTempoResolucaoEmHoras(string descricaoProblema);
    }
}
