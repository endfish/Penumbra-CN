// Apply CN support and dynamic display labels to pinned source copies. Fail on upstream drift.
internal static class Compatibility
{
    public static string Apply(string path, string text)
    {
        void Replace(string before, string after, int expected = 1)
        {
            if (text.Split(before, StringSplitOptions.None).Length != expected + 1)
                throw new InvalidDataException($"Review {path}: could not match {before}");
            text = text.Replace(before, after, StringComparison.Ordinal);
        }

        switch (path)
        {
            case "Penumbra.GameData/Actors/ActorIdentifierFactory.cs":
                foreach (var type in new[] { "char", "byte" })
                {
                    var header = $"public static bool VerifyPlayerName(ReadOnlySpan<{type}> name)\n    {{";
                    Replace(header, header + "\n        if (ChineseNames.Valid(name))\n            return true;\n");
                }
                Replace("=> CheckNamePart(name, 3, 20);", "=> ChineseNames.Valid(name) || CheckNamePart(name, 3, 20);", 2);
                break;
            case "Penumbra.GameData/Actors/ActorIdentifier.cs":
                Replace("name ??= ToString();", """
                    name ??= ToString();
                            if (Type is IdentifierType.Player or IdentifierType.Owned or IdentifierType.Retainer
                             && ChineseNames.Valid(PlayerName.Span))
                                return "***";
                    """);
                break;
            case "Penumbra.GameData/Data/IdentifiedObjectData.cs":
                Replace("=> key;", "=> ChangedItemNames.Display(key);", 5);
                Replace("{key}", "{ChangedItemNames.Display(key)}");
                break;
            case "Penumbra.GameData/DataContainers/DictWorld.cs":
                // A shared international dictionary may already exist if another plugin loaded first.
                Replace("\"Worlds\", gameData.Language", "\"Worlds.CN\", gameData.Language");
                Replace("if (world.IsPublic)", "if (world.IsPublic || (world.RowId > 1000 && world.UserType is 2 or 101))");
                break;
        }
        return text;
    }
}
