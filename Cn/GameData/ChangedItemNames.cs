namespace Penumbra.GameData.Data;

// Translate display labels only. Other plugins use the original dictionary keys.
internal static class ChangedItemNames
{
    public static string Display(string key)
    {
        if (key.StartsWith("Action: ", StringComparison.Ordinal))
            return "技能：" + key[8..];
        if (key.StartsWith("Emote: ", StringComparison.Ordinal))
            return "情感动作：" + key[7..];
        if (key.StartsWith("Icon: ", StringComparison.Ordinal))
            return "图标：" + key[6..];
        if (key.StartsWith("Equipment Decal ", StringComparison.Ordinal))
            return "装备贴花 " + key[16..];
        if (key.StartsWith("Customization: ", StringComparison.Ordinal))
            return "角色外观：" + Customization(key[15..]);
        return key switch
        {
            "All Hats for Viera"     => "维埃拉族的所有帽子",
            "All Hats for Hrothgar"  => "硌狮族的所有帽子",
            "All Au Ra Horns"        => "敖龙族的所有角",
            "All Viera Ears"         => "维埃拉族的所有耳朵",
            "All Miqo'te Ears"       => "猫魅族的所有耳朵",
            "Sound"                 => "音效",
            "Animation"             => "动画",
            "Shader"                => "着色器",
            "LoadingScreen"         => "加载画面",
            "Map"                   => "地图",
            "Interface"             => "界面",
            "Vfx"                   => "特效",
            "World"                 => "场景物件",
            "Housing"               => "房屋物品",
            "Font"                  => "字体",
            _                       => key,
        };
    }

    private static string Customization(string text)
        => text.Replace("All Eyes (Catchlight)", "所有眼睛（高光）")
            .Replace("Skin Textures", "皮肤纹理").Replace("Face Decal", "面部贴花")
            .Replace("DecalFace", "面部贴花").Replace("DecalEquip", "装备贴花")
            .Replace("Unknown", "未知").Replace("Player", "玩家")
            .Replace("Hair", "发型").Replace("Face", "脸部").Replace("Tail", "尾巴")
            .Replace("Body", "身体").Replace("Ear", "耳朵").Replace("Head", "头部")
            .Replace("Iris", "虹膜").Replace("Accessory", "饰品").Replace("Skin", "皮肤")
            .Replace("Skeleton", "骨骼").Replace("Physics", "物理").Replace("Etc", "其他");
}
