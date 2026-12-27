using System.Reflection;
using TuttiBot.Application.Actions;

namespace TuttiBot.Architecture.Tests;

public sealed class HandlerCallersTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // Traces to: L2-033
    [Fact]
    public void Only_the_gate_calls_a_handler()
    {
        var callers = new[] { "TuttiBot.Domain", "TuttiBot.Application", "TuttiBot.Infrastructure", "TuttiBot.Host" }
            .SelectMany(name => Assembly.Load(name).GetTypes())
            .Where(type => type.GetMethods(Declared).Cast<MethodBase>().Concat(type.GetConstructors(Declared)).Any(CallsHandler))
            .Select(type => type.DeclaringType ?? type)
            .Distinct();

        Assert.Equal([typeof(ActionGate)], callers);
    }

    private static bool CallsHandler(MethodBase method)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray() ?? [];
        return Enumerable.Range(1, Math.Max(0, il.Length - 4)).Any(at =>
            il[at - 1] is 0x28 or 0x6f or 0x06 or 0x07
            && il[at + 3] is 0x06 or 0x0a or 0x2b
            && IsHandlerCall(method, BitConverter.ToInt32(il, at)));
    }

    private static bool IsHandlerCall(MethodBase caller, int token)
    {
        var typeArguments = caller.DeclaringType!.GetGenericArguments();
        var methodArguments = caller.IsGenericMethod ? caller.GetGenericArguments() : null;
        try
        {
            var called = caller.Module.ResolveMethod(token, typeArguments, methodArguments)!;
            return called.Name == nameof(IActionHandler.Execute) && typeof(IActionHandler).IsAssignableFrom(called.DeclaringType);
        }
        catch (ArgumentException) { return false; }
    }
}
