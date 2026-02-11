using DocuBrainAI.Application.Common.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace DocuBrainAI.Infrastructure.Services;

/// <summary>
/// Döküman parçalama servisi - Akıllı Recursive Character Splitting
/// </summary>
public class DocumentChunkingService : IDocumentChunkingService
{
    private static readonly char[] SentenceSeparators = new[] { '.', '!', '?' };
    private static readonly char[] WordSeparators = new[] { ' ', '\n', '\t' };

    public async Task<IEnumerable<DocumentChunk>> ChunkDocumentAsync(
        string filePath,
        int chunkSize = 1000,
        int chunkOverlap = 200,
        CancellationToken cancellationToken = default)
    {
        // PDF'den metin çıkar
        var fullText = await ExtractTextFromPdfAsync(filePath, cancellationToken);

        // Recursive Character Splitting ile parçala
        var chunks = RecursiveCharacterSplit(fullText, chunkSize, chunkOverlap);

        return chunks.Select((text, index) => new DocumentChunk
        {
            Index = index,
            Text = text,
            CharacterCount = text.Length,
            Metadata = new Dictionary<string, string>
            {
                ["source"] = Path.GetFileName(filePath),
                ["chunk_size"] = chunkSize.ToString(),
                ["chunk_overlap"] = chunkOverlap.ToString()
            }
        });
    }

    public async Task<string> ExtractTextFromPdfAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        return await Task.Run(() =>
        {
            using var document = PdfDocument.Open(filePath);
            var textBuilder = new System.Text.StringBuilder();

            foreach (var page in document.GetPages())
            {
                var pageText = page.Text;
                textBuilder.AppendLine(pageText);
                textBuilder.AppendLine(); // Sayfa arası boşluk
            }

            return textBuilder.ToString();
        }, cancellationToken);
    }

    /// <summary>
    /// Recursive Character Splitting algoritması
    /// 1. Önce cümlelere ayır
    /// 2. Cümleler çok büyükse kelimelere ayır
    /// 3. Kelimeler çok büyükse karakterlere ayır
    /// </summary>
    private List<string> RecursiveCharacterSplit(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();

        if (string.IsNullOrWhiteSpace(text))
            return chunks;

        // Seviye 1: Paragraf bazlı bölme
        var paragraphs = text.Split(new[] { "\n\n", "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries);

        var currentChunk = new System.Text.StringBuilder();

        foreach (var paragraph in paragraphs)
        {
            if (currentChunk.Length + paragraph.Length <= chunkSize)
            {
                currentChunk.Append(paragraph);
                currentChunk.Append("\n\n");
            }
            else
            {
                // Mevcut chunk'ı kaydet
                if (currentChunk.Length > 0)
                {
                    chunks.Add(currentChunk.ToString().Trim());
                }

                // Paragraf çok büyükse, seviye 2'ye geç: Cümlelere ayır
                if (paragraph.Length > chunkSize)
                {
                    var sentenceChunks = SplitBySentences(paragraph, chunkSize);
                    chunks.AddRange(sentenceChunks);
                    currentChunk.Clear();
                }
                else
                {
                    // Overlap için son parçanın bir kısmını ekle
                    if (chunks.Count > 0 && overlap > 0)
                    {
                        var lastChunk = chunks[^1];
                        var overlapText = lastChunk.Length > overlap
                            ? lastChunk.Substring(lastChunk.Length - overlap)
                            : lastChunk;

                        currentChunk.Clear();
                        currentChunk.Append(overlapText);
                        currentChunk.Append(" ");
                    }
                    else
                    {
                        currentChunk.Clear();
                    }

                    currentChunk.Append(paragraph);
                    currentChunk.Append("\n\n");
                }
            }
        }

        // Son chunk'ı ekle
        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString().Trim());
        }

        return chunks;
    }

    private List<string> SplitBySentences(string text, int chunkSize)
    {
        var chunks = new List<string>();
        var sentences = text.Split(SentenceSeparators, StringSplitOptions.RemoveEmptyEntries);

        var currentChunk = new System.Text.StringBuilder();

        foreach (var sentence in sentences)
        {
            var trimmedSentence = sentence.Trim();
            if (currentChunk.Length + trimmedSentence.Length + 1 <= chunkSize)
            {
                if (currentChunk.Length > 0)
                    currentChunk.Append(' ');

                currentChunk.Append(trimmedSentence);
                currentChunk.Append('.');
            }
            else
            {
                if (currentChunk.Length > 0)
                {
                    chunks.Add(currentChunk.ToString());
                    currentChunk.Clear();
                }

                // Cümle hala çok büyükse, kelimelere ayır
                if (trimmedSentence.Length > chunkSize)
                {
                    var wordChunks = SplitByWords(trimmedSentence, chunkSize);
                    chunks.AddRange(wordChunks);
                }
                else
                {
                    currentChunk.Append(trimmedSentence);
                    currentChunk.Append('.');
                }
            }
        }

        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString());
        }

        return chunks;
    }

    private List<string> SplitByWords(string text, int chunkSize)
    {
        var chunks = new List<string>();
        var words = text.Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries);

        var currentChunk = new System.Text.StringBuilder();

        foreach (var word in words)
        {
            if (currentChunk.Length + word.Length + 1 <= chunkSize)
            {
                if (currentChunk.Length > 0)
                    currentChunk.Append(' ');

                currentChunk.Append(word);
            }
            else
            {
                if (currentChunk.Length > 0)
                {
                    chunks.Add(currentChunk.ToString());
                    currentChunk.Clear();
                }

                // Kelime hala çok büyükse, doğrudan ekle (truncate)
                if (word.Length > chunkSize)
                {
                    chunks.Add(word.Substring(0, chunkSize));
                }
                else
                {
                    currentChunk.Append(word);
                }
            }
        }

        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString());
        }

        return chunks;
    }
}
