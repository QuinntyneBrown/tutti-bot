namespace TuttiBot.Application.Memory;

/// <summary>The fixed JSON shape of a comparison, checked by Tutti and again by the host.</summary>
public static class ComparisonSchema
{
    public const string Json = """
        {"type":"object","additionalProperties":false,"required":["decisions"],"properties":{"decisions":{"type":"array","maxItems":50,"items":{"type":"object","additionalProperties":false,"required":["item","decision"],"properties":{"item":{"type":"integer"},"decision":{"enum":["add","replace","ignore"]},"memoryId":{"type":"string"}}}}}}
        """;
}
