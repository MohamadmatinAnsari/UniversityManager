using System;
using System.Linq;

namespace UniversityManager
{
    public abstract class Name
    {
        public string Value { get; }

        protected Name(string value, int minLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");

            if (value.Length < minLength)
                throw new ArgumentException($"Name must be at least {minLength} letters");

            if (!value.All(char.IsLetter))
                throw new ArgumentException("Name/Lastname must contain only letters");

            if (value.Distinct().Count() == 1)
                throw new ArgumentException("Name/Lastname cannot contain identical letters only");

            Value = value;
        }

        public override string ToString() => Value;
    }

    public sealed class FirstName : Name
    {
        public const int MinLength = 3;

        private FirstName(string value) : base(value, MinLength) { }

        public static FirstName Create(string value) => new(value);
    }

    public sealed class LastName : Name
    {
        public const int MinLength = 3;

        private LastName(string value) : base(value, MinLength) { }

        public static LastName Create(string value) => new(value);
    }

    public sealed class FullName
    {
        public FirstName FirstName { get; }
        public LastName LastName { get; }

        public FullName(FirstName firstName, LastName lastName)
        {
            if (firstName.Value.Equals(lastName.Value, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("FirstName and LastName cannot be the same");

            FirstName = firstName;
            LastName = lastName;
        }

        public override string ToString() => $"{FirstName} {LastName}";
    }
}
