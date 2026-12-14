using System;
using System.Collections.Generic;
using SistemaDeChamados.Domain.Common;
using SistemaDeChamados.Domain.Enums;

namespace SistemaDeChamados.Domain.ValueObjects
{
    public sealed class TriagemIaResultado : ValueObject
    {
        public NivelUrgencia Urgencia { get; }
        public int HorasPrevistas { get; }

        public TriagemIaResultado(NivelUrgencia urgencia, int horasPrevistas)
        {
            if (horasPrevistas <= 0)
                throw new ArgumentException("Previsão de horas deve ser positiva.", nameof(horasPrevistas));

            Urgencia = urgencia;
            HorasPrevistas = horasPrevistas;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Urgencia;
            yield return HorasPrevistas;
        }
    }
}
