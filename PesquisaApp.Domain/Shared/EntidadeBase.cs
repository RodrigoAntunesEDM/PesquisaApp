using System;

namespace PesquisaApp.Domain.Shared
{
    public abstract class EntidadeBase
    {
        public Guid Id { get; protected set; }

        protected EntidadeBase()
        {
            Id = Guid.NewGuid();
        }


        public override bool Equals(object? obj)
        {
            if (obj is null || obj is not EntidadeBase)
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (GetType() != obj.GetType())
                return false;

            EntidadeBase other = (EntidadeBase)obj;
            return Id == other.Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(EntidadeBase? a, EntidadeBase? b)
        {
            return a is null
                ? b is null
                : a.Equals(b);
        }

        public static bool operator !=(EntidadeBase a, EntidadeBase b)
        {
            return !(a == b);
        }
    }
}
