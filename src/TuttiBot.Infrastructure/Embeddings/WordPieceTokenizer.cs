using Microsoft.ML.Tokenizers;

namespace TuttiBot.Infrastructure.Embeddings;

/// <summary>Cuts a text into the numbers of at most 256 word pieces, in lower case, as the model learned them.</summary>
public sealed class WordPieceTokenizer(string words)
{
    private const int MostTokens = 256;
    private readonly BertTokenizer tokenizer = BertTokenizer.Create(words, new BertOptions { LowerCaseBeforeTokenization = true });

    public long[] Cut(string text)
    {
        var tokens = tokenizer.EncodeToIds(text, MostTokens, addSpecialTokens: true, out _, out _);
        return [.. tokens.Select(token => (long)token)];
    }
}
