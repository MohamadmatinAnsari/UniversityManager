public abstract class Code
{
    public string Value { get; }

    protected Code(string value, int length)
    {
        if (value.Length != length)
            throw new ArgumentException($"Code must be {length} digits");

        if (!value.All(char.IsDigit))
            throw new ArgumentException("Code must be numeric");

        if (value.Distinct().Count() == 1)
            throw new ArgumentException("Code cannot contain identical digits");

        Value = value;
    }

    public override string ToString() => Value;
}
public sealed class StudentCode : Code
{
    public const int Length = 14;

    private StudentCode(string value)
        : base(value, Length) { }

    public static StudentCode Create(string value)
        => new(value);
}
public sealed class TeacherCode : Code
{
    public const int Length = 8;

    private TeacherCode(string value)
        : base(value, Length) { }

    public static TeacherCode Create(string value)
        => new(value);
}
public sealed class LeasonCode : Code
{
    public const int Length = 5;

    private LeasonCode(string value)
        : base(value, Length) { }

    public static LeasonCode Create(string value)
        => new(value);
}