namespace TuttiBot.Application.Status;

/// <summary>What the owner adds under Tutti:Agents for each profile and CLI (ADR 0004, ADR 0017).</summary>
public static class ProfileInstructions
{
    public static readonly IReadOnlyList<ProfileInstruction> All =
    [
        new("tutti-bot-think", "Claude Code", Claude("tutti-bot-think", "\"Write\"", "\"Edit(.tutti-output)\"", ", \"--effort\", \"low\"")),
        new("tutti-bot-think", "Codex CLI", Codex("tutti-bot-think", "disabled")),
        new("tutti-bot-research", "Claude Code",
            Claude("tutti-bot-research", "\"WebFetch,WebSearch,Write\"", "\"WebFetch\", \"WebSearch\", \"Edit(.tutti-output)\"")),
        new("tutti-bot-research", "Codex CLI", Codex("tutti-bot-research", "live")),
    ];

    private static string Claude(string name, string tools, string allowed, string effort = "") => $$"""
        "{{name}}": {
          "Path": "/absolute/path/to/claude",
          "Arguments": ["-p", "{prompt}", "--model", "sonnet"{{effort}}, "--restricted", "--safe-mode",
            "--strict-mcp-config", "--disable-slash-commands", "--no-session-persistence",
            "--tools", {{tools}}, "--permission-mode", "dontAsk", "--allowedTools", {{allowed}}]
        }
        """;

    private static string Codex(string name, string search) => $$"""
        "{{name}}": {
          "Path": "/absolute/path/to/codex",
          "Arguments": ["exec", "--skip-git-repo-check", "--ephemeral", "--ignore-user-config",
            "--ignore-rules", "-s", "read-only", "-c", "approval_policy=\"never\"", "--web-search", "{{search}}",
            "--no-subagents", "--disable", "shell_tool", "--disable", "unified_exec", "--disable", "plugins",
            "--disable", "apps", "--disable", "view_image", "--disable", "image_generation",
            "--disable", "multi_agent", "--disable", "multi_agent_v2", "--disable", "goals",
            "--disable", "hooks", "--disable", "browser_use", "--disable", "browser_use_external",
            "--disable", "computer_use", "-o", "{workspace}/.tutti-output", "--", "{prompt}"]
        }
        """;
}
