namespace TuttiBot.Application.Think;

/// <summary>The fixed JSON shape of one thinking step, checked by Tutti and again by the host.</summary>
public static class ThinkSchema
{
    public const string Json = """
        {"type":"object","additionalProperties":false,"required":["actions","more"],"properties":{"actions":{"type":"array","maxItems":10,"items":{"type":"object","additionalProperties":false,"required":["kind","values","reason"],"properties":{"kind":{"type":"string"},"values":{"type":"object"},"reason":{"type":"string","maxLength":500}}}},"more":{"type":"boolean"}}}
        """;
}
