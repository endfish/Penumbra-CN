using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

var catalog = Path.GetFullPath(args[0]);
var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(catalog)!, "../.."));
var dir = Path.GetFullPath(args[1]);
var files = JsonSerializer.Deserialize<Dictionary<string, JsonElement[][]>>(File.ReadAllText(catalog))!;
var originals = new List<string>();
var generated = new List<string>();
var count = 0;
foreach (var source in File.ReadLines(Path.Combine(dir, "sources.txt")).Distinct(StringComparer.OrdinalIgnoreCase))
{
    var path = Path.GetRelativePath(root, source).Replace('\\', '/');
    if (!files.Remove(path, out var entries))
        continue;

    var text = File.ReadAllText(source).ReplaceLineEndings("\n");
    var nodes = Literals(text).GroupBy(n => n.ToString()).ToDictionary(g => g.Key, g => g.ToArray());
    var changes = new List<TextChange>();
    foreach (var row in entries)
    {
        // Each row pins the literal, its translation, the expected count and optionally one occurrence.
        var key = row[0].GetString()!;
        var value = row[1].GetString()!;
        if (!nodes.TryGetValue(key, out var hits) || hits.Length != row[2].GetInt32())
            throw new InvalidDataException($"Review {path}: occurrence count changed for {key}");
        foreach (var node in row.Length == 4 ? [hits[row[3].GetInt32()]] : hits)
        {
            var replacement = SyntaxFactory.ParseExpression(value, options: Options("DEBUG"));
            if (!replacement.IsKind(node.Kind()) || replacement.ContainsDiagnostics
             || !Arguments(node).SequenceEqual(Arguments(replacement))
             || !Markers(key).SequenceEqual(Markers(value)))
                throw new InvalidDataException($"Unsafe string substitution in {path}: {key} -> {value}");
            changes.Add(new TextChange(node.Span, value));
        }
    }

    count += changes.Count;
    var result = SourceText.From(text).WithChanges(changes.OrderBy(c => c.Span.Start)).ToString();
    result = Compatibility.Apply(path, result);
    var target = Path.Combine(dir, path);
    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
    if (!File.Exists(target) || File.ReadAllText(target) != result)
        File.WriteAllText(target, result);
    originals.Add(source);
    generated.Add(target);
}
if (files.Count != 0)
    throw new InvalidDataException($"Missing sources in {catalog}: {string.Join(", ", files.Keys)}");
File.WriteAllLines(Path.Combine(dir, "original.txt"), originals);
File.WriteAllLines(Path.Combine(dir, "translated.txt"), generated);
Console.WriteLine($"{Path.GetFileName(catalog)}: {count} replacements in {generated.Count} source files.");

static CSharpParseOptions Options(string symbol)
    => new(LanguageVersion.Preview, preprocessorSymbols: [symbol, "PROFILING", "HAS_NEWTONSOFT"]);

static IEnumerable<SyntaxNode> Literals(string text)
    => new[] { "DEBUG", "RELEASE" }
        .SelectMany(symbol => CSharpSyntaxTree.ParseText(text, Options(symbol)).GetRoot().DescendantNodes())
        .Where(n => n.IsKind(SyntaxKind.StringLiteralExpression) || n.IsKind(SyntaxKind.Utf8StringLiteralExpression)
                 || n is InterpolatedStringExpressionSyntax)
        .DistinctBy(n => n.Span).OrderBy(n => n.SpanStart);

static IEnumerable<string> Arguments(SyntaxNode n)
    => n.DescendantNodes().OfType<InterpolationSyntax>()
        .SelectMany(x => x.DescendantTokens())
        .Where(t => !t.IsKind(SyntaxKind.InterpolatedStringTextToken) || t.Parent is InterpolationFormatClauseSyntax)
        .Select(t => t.Kind() switch
        {
            SyntaxKind.StringLiteralToken or SyntaxKind.Utf8StringLiteralToken
                => t.Kind().ToString(),
            _ => t.Text,
        });

static IEnumerable<string> Markers(string value)
    => Regex.Matches(value, @"\{\d+(?:[^{}]*)\}|#{2,3}[A-Za-z_]\w*|%(?:\.\d+)?[dfius]|https?://[^\s""\\]+")
        .Select(m => m.Value);
