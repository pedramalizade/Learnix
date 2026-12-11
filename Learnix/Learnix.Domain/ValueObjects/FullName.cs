using Learnix.Domain.Exceptions.CourseManagementExceptions;

namespace Learnix.Domain.ValueObjects
{
    public record FullName
    {
        public string Value { get; }

        public FullName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new FullNameNullOrEmptyException();
            }

            if (value.Length > 50)
            {
                throw new InvalidFullNameLengthException();
            }

            Value = value;
        }

        public static implicit operator string(FullName fullName) => fullName.Value;
        public static implicit operator FullName(string fullName) => new(fullName);
    }
}
