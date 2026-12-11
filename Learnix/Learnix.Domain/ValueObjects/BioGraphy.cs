using Learnix.Domain.Exceptions.CourseManagementExceptions;

namespace Learnix.Domain.ValueObjects
{
    public record BioGraphy
    {
        public string Value { get; }

        public BioGraphy(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new BioGraphyNullOrEmptyException();
            }

            if (value.Length > 300)
            {
                throw new InvalidBioGraphyLengthException();
            }

            Value = value;
        }

        public static implicit operator string(BioGraphy bioGraphy) => bioGraphy.Value;
        public static implicit operator BioGraphy(string bioGraphy) => new(bioGraphy);
    }
}
