using System.Runtime.CompilerServices;

namespace SystemOneProductivityTracker.Domain.Enums;

public enum EnforcementMode
{
    StrictBlock,
    SoftBlock
}

public enum RecurrenceType
{
    None,
    Daily,
    Weekly
}

public enum CategorySource
{
    Model,
    Manual
}

public struct ConfidenceScore 
{
    public const double High = 0.7;
    public const double Low = 0.3;
}