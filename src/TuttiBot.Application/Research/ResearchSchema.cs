namespace TuttiBot.Application.Research;

/// <summary>The fixed JSON shape of a research answer. An address must be a web address.</summary>
public static class ResearchSchema
{
    public const string Json = """
        {"type":"object","additionalProperties":false,"required":["summary","findings"],"properties":{"summary":{"type":"string","maxLength":4000},"findings":{"type":"array","maxItems":20,"items":{"type":"object","additionalProperties":false,"required":["text","url"],"properties":{"text":{"type":"string","maxLength":2000},"url":{"type":"string","maxLength":2000,"pattern":"^https?://"},"price":{"type":"object","additionalProperties":false,"required":["amount","currency"],"properties":{"amount":{"type":"number","minimum":0},"currency":{"type":"string","pattern":"^[A-Z]{3}$"},"watchItemId":{"type":"string"}}}}}}}}
        """;
}
