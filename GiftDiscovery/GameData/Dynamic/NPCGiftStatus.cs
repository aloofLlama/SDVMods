using StardewValley;

namespace GiftDiscovery.GameData.Dynamic
{
    internal static class NPCGiftStatus
    {

        internal static bool IsMet(NPC npc)
        {
            return IsAvailable(npc)
                && Game1.player.friendshipData.ContainsKey(npc.Name);
        }

        internal static bool CanGiftToday(NPC npc)
        {
            return IsAvailable(npc)
                && !MaxGiftsReached(npc);
        }



        private static bool IsAvailable(NPC npc)
        {
            return npc.CanSocialize
                && npc.CanReceiveGifts()
                && npc.currentLocation != null;
        }


        private static bool MaxGiftsReached(NPC npc)
        {
            if (!Game1.player.friendshipData.TryGetValue(npc.Name, out var f))
                return false;

            // Daily limit (everyone)
            if (f.GiftsToday >= 1)
                return true;

            // Weekly limit bypass for spouse, roommate or birthday
            bool isMovedIn = f.IsMarried(); //roommate is also flagged as married
            bool isBirthday = npc.isBirthday();

            if (isMovedIn || isBirthday)
                return false;

            // Weekly limit (everyone else)
            if (f.GiftsThisWeek >= 2)
                return true;

            return false;
        }
    }
}
