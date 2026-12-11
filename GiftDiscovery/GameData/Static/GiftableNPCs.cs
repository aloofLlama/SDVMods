using GiftDiscovery.Compatibility;
using SDVCommon;
using SDVCommon.Services;
using StardewModdingAPI;
using StardewValley;

namespace GiftDiscovery.GameData.Static
{
    internal static class GiftableNPCs
    {
        private static HashSet<NPC>? _giftableNPCs;
        private static bool _isInitialized;

        internal static HashSet<NPC> All()
        {
            EnsureInitialized();
            return _giftableNPCs!;
        }

        internal static bool IsGiftable(NPC npc)
        {
            EnsureInitialized();
            return _giftableNPCs!.Contains(npc);
        }

        //------------------------------------------------
        // Data lifecycle methods
        //------------------------------------------------
        private static void EnsureInitialized()
        {
            if (!_isInitialized)
                Initialize();
        }

        internal static void Initialize()
        {
            Build();
            _isInitialized = true;
        }
        internal static void Reset()
        {
            _giftableNPCs = null;
            _isInitialized = false;
        }

        //------------------------------------------------
        // Builder
        //------------------------------------------------
        private static void Build()
        {
            string timer = "Build Giftable NPC List";
            LogLevel logLevel = LogHelper.DebugOrTrace;
            SDVCommonServices.PerfBegin(timer);

            _giftableNPCs = new HashSet<NPC>();

            foreach (var npc in Utility.getAllCharacters().OfType<NPC>())
            {
                string name = npc.Name;

                if (!Game1.NPCGiftTastes.ContainsKey(name))
                    continue;

                if (ModCompat.GiftOverrides.NonGiftableNPCs.Contains(name))
                    continue;

                _giftableNPCs.Add(npc);

            }

            SDVCommonServices.PerfEnd(timer, $"Giftable NPCs: {_giftableNPCs.Count}", 0, logLevel);
        }

    }
}
