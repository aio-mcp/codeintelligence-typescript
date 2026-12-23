using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities
{
    /// <summary>
    /// Reads JSON configuration files that permit comments and trailing commas, such as
    /// <c>tsconfig.json</c>, while keeping ordinary JSON strings intact.
    /// </summary>
    internal static class JsonConfigReader
    {
        internal static JsonNode? ParseFile(string path)
        {
            var text = File.ReadAllText(path);
            var cleaned = StripCommentsAndTrailingCommas(text);
            return JsonNode.Parse(
                cleaned,
                nodeOptions: null,
                documentOptions: new JsonDocumentOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });
        }

        internal static string StripCommentsAndTrailingCommas(string text)
        {
            var withoutComments = StripComments(text);
            return RemoveTrailingCommas(withoutComments);
        }

        private static string StripComments(string text)
        {
            var builder = new StringBuilder(text.Length);
            var inString = false;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (inString)
                {
                    builder.Append(c);
                    if (c == '\\' && i + 1 < text.Length)
                    {
                        builder.Append(text[++i]);
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }

                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                    builder.Append(c);
                    continue;
                }

                if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
                {
                    i += 2;
                    while (i < text.Length && text[i] is not ('\n' or '\r'))
                    {
                        i++;
                    }

                    if (i < text.Length)
                    {
                        builder.Append(text[i]);
                    }

                    continue;
                }

                if (c == '/' && i + 1 < text.Length && text[i + 1] == '*')
                {
                    i += 2;
                    while (i + 1 < text.Length && !(text[i] == '*' && text[i + 1] == '/'))
                    {
                        if (text[i] is '\n' or '\r')
                        {
                            builder.Append(text[i]);
                        }

                        i++;
                    }

                    i++;
                    continue;
                }

                builder.Append(c);
            }

            return builder.ToString();
        }

        private static string RemoveTrailingCommas(string text)
        {
            var builder = new StringBuilder(text.Length);
            var inString = false;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (inString)
                {
                    builder.Append(c);
                    if (c == '\\' && i + 1 < text.Length)
                    {
                        builder.Append(text[++i]);
                    }
                    else if (c == '"')
                    {
                        inString = false;
                    }

                    continue;
                }

                if (c == '"')
                {
                    inString = true;
                    builder.Append(c);
                    continue;
                }

                if (c == ',')
                {
                    var lookahead = i + 1;
                    while (lookahead < text.Length && char.IsWhiteSpace(text[lookahead]))
                    {
                        lookahead++;
                    }

                    if (lookahead < text.Length && text[lookahead] is '}' or ']')
                    {
                        continue;
                    }
                }

                builder.Append(c);
            }

            return builder.ToString();
        }
    }
}
