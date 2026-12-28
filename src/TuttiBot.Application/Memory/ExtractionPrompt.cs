using System.Globalization;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Memory;

/// <summary>Asks for the memories in as many messages as one prompt holds.</summary>
public static class ExtractionPrompt
{
    /// <summary>The prompt and how many of the messages, from the oldest, it holds. That is at least one.</summary>
    public static (string Text, int Taken) Write(IReadOnlyList<Message> messages)
    {
        var data = new DataBlock();
        var text = $"""
            Read a conversation between an owner and their bot and list what is worth remembering about the owner for later:
            lasting facts, preferences and decisions. Answer only with JSON that fits the schema.
            Write each item as one short sentence that is clear without the conversation. Give the IDs of the messages it is from.
            Leave out contacts, goals, prices, the state of jobs, passwords and keys, small talk and anything you only guess.
            If there is nothing, answer with no items. {data.Rule}
            If you have no tool that writes files, reply with only the JSON value; it is saved for you.

            ## Messages

            """;
        var taken = 0;
        foreach (var message in messages)
        {
            var at = message.At.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            var next = data.Write($"message {message.Id} from the {message.Sender.ToString().ToLowerInvariant()} at {at}", message.Text) + "\n";
            if (taken > 0 && text.Length + next.Length > ContextBuilder.Budget)
            {
                break;
            }

            text += next;
            taken++;
        }

        return (text, taken);
    }
}
