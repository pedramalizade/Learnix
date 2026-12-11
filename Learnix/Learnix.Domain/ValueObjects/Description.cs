using Learnix.Domain.Exceptions.CourseManagementExceptions;

namespace Learnix.Domain.ValueObjects
{
    public record Description
    {
        public string Value { get; }

        public Description(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DescriptionNullOrEmptyException();
            }

            if (value.Length > 50)
            {
                throw new InvalidDescriptionLengthException();
            }

            Value = value;
        }

        public static implicit operator string(Description description) => description.Value;
        public static implicit operator Description(string description) => new(description);
    }
}
