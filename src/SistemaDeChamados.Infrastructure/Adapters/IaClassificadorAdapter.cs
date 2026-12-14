using SistemaDeChamados.Domain.Enums;
using SistemaDeChamados.Domain.Services;

namespace SistemaDeChamados.Infrastructure.Adapters
{
    public class IaClassificadorAdapter : IClassificadorIaAdapter
    {
        public NivelUrgencia ClassificarUrgencia(string descricaoProblema)
        {
            if (ContemTermoCritico(descricaoProblema))
                return NivelUrgencia.Critica;

            if (ContemTermoAltoImpacto(descricaoProblema))
                return NivelUrgencia.Alta;

            return NivelUrgencia.Media;
        }

        public int PreverTempoResolucaoEmHoras(string descricaoProblema)
        {
            if (ContemTermoCritico(descricaoProblema))
                return 2;

            if (ContemTermoAltoImpacto(descricaoProblema))
                return 6;

            return 24;
        }

        private static bool ContemTermoCritico(string descricao)
        {
            string texto = descricao.ToLowerInvariant();
            return texto.Contains("paciente") || texto.Contains("parado");
        }

        private static bool ContemTermoAltoImpacto(string descricao)
        {
            string texto = descricao.ToLowerInvariant();
            return texto.Contains("rede") || texto.Contains("sistema");
        }
    }
}
