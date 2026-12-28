namespace TuttiBot.Application.Meetings;

public static class MinutesSchema
{
    public const string Json = """
        {
          "type": "object",
          "properties": {
            "summary": { "type": "string", "minLength": 1 }
          },
          "required": ["summary"],
          "additionalProperties": false
        }
        """;
}
