using GiftDiscovery.GameData.Dynamic;
using GiftDiscovery.Models;
using Microsoft.Xna.Framework;
using SDVCommon.Helpers.Tooltip;
using StardewValley;


namespace GiftDiscovery.Helpers
{
    public class DisplayHelper
    {
        public static class I18n
        {
            public static string Get(string key)
                => ModEntry.ModHelper.Translation.Get(key) ?? key;
        }

        public static Color GetNPCNameColor(NPC npc)
        {
            if (ModEntry.ModConfig.DeemphasizeAlreadyGifted &&
                !NPCGiftStatus.CanGiftToday(npc))
                return TooltipColors.Muted;

            if (ModEntry.ModConfig.HighlightNotMaxFriendship)
                return HeartStatus.IsMaxHearts(npc) ? TooltipColors.Normal : TooltipColors.Perfection;

            return TooltipColors.Normal;
        }

    }
}
    



