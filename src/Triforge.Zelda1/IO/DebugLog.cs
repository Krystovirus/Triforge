using System.Diagnostics;

namespace Triforge.Zelda1.IO;

internal enum DebugLogDestination { None, DebugBuildsOnly }

/// <summary>The port's traces: written only by a build made with TRACE_ZELDA1.</summary>
internal sealed class DebugLog(string name, DebugLogDestination destination = DebugLogDestination.None)
{
    public DebugLog(string name, string part, DebugLogDestination destination = DebugLogDestination.None) : this(name + "." + part, destination) { }

    [Conditional("TRACE_ZELDA1")]
    public void Write(string text) => Console.WriteLine($"{name}: {text}");
    [Conditional("TRACE_ZELDA1")]
    public void Write(string where, string text) => Console.WriteLine($"{name}.{where}: {text}");
    [Conditional("TRACE_ZELDA1")]
    public void Error(string text) => Console.WriteLine($"{name}: {text}");
    public FunctionLog CreateFunctionLog([System.Runtime.CompilerServices.CallerMemberName] string where = "") => new(this, where);
}

internal readonly record struct FunctionLog(DebugLog Log, string Where)
{
    [Conditional("TRACE_ZELDA1")]
    public void Write(string text) => Log.Write(Where, text);
}
