namespace TuttiBot.Application.Memory;

/// <summary>The fixed JSON shape of an extraction, checked by Tutti and again by the host.</summary>
public static class ExtractionSchema
{
    public const string Json = """
        {"type":"object","additionalProperties":false,"required":["items"],"properties":{"items":{"type":"array","maxItems":50,"items":{"type":"object","additionalProperties":false,"required":["type","text","sourceMessageIds"],"properties":{"type":{"enum":["fact","preference","decision"]},"text":{"type":"string","minLength":1,"maxLength":500},"sourceMessageIds":{"type":"array","minItems":1,"maxItems":20,"items":{"type":"string"}}}}}}}
        """;
}
