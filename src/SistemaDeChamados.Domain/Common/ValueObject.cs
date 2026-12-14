using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaDeChamados.Domain.Common
{
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public override bool Equals(object? obj)
        {
            if (obj is null || obj.GetType() != GetType())
                return false;

            var other = (ValueObject)obj;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(component => component?.GetHashCode() ?? 0)
                .Aggregate((hash, next) => HashCode.Combine(hash, next));
        }
    }
}
