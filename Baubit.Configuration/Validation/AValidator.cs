using Baubit.Validation;
using Baubit.Traceability;

namespace Baubit.Configuration.Validation
{
    public abstract class AValidator<TConfiguration> : IValidator<TConfiguration>
    {
        public abstract Result Run(TConfiguration validatable);
    }
}
