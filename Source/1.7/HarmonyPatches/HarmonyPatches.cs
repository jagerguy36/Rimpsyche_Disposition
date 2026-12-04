using HarmonyLib;
using RimWorld;
using System.Reflection;
using Verse;

namespace Maux36.RimPsyche.Disposition
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            Harmony harmony = new Harmony("rimworld.mod.Maux.RimPsyche.Disposition");

            //RPD harmony patches
            harmony.PatchAllUncategorized(Assembly.GetExecutingAssembly());
            if (RimpsycheDispositionSettings.usePerformanceModeThought)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "PerformanceModeThought");
            else
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "PrecisionModeThought");

            if (RimpsycheDispositionSettings.useExperimentation)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "Experimentation");
            if (RimpsycheDispositionSettings.useSenseOfProgress)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "SenseOfProgress");
            if (RimpsycheDispositionSettings.useResilientSpirit)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "ResilientSpirit");
            if (RimpsycheDispositionSettings.useHideInShame)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "HideInShame");
            if (RimpsycheDispositionSettings.useFightorFlight)
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "FightorFlight");
            if (RimpsycheDispositionSettings.useIndividualJoychance)
            {
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "IndividualJoyChance");
                var MeditateDef = DefDatabase<JoyGiverDef>.GetNamed("Meditate", false);
                if (MeditateDef != null)
                    MeditateDef.pctPawnsEverDo = 1f;
                else
                    Log.Error("[Rimpsyche - Disposition] Failed to patch Meditate JoyGiver.");
            }

            //Mod Supports
            if (Rimpsyche_Utility.IsModActive("slimesenpai.endlessgrowth"))
            {
                harmony.PatchCategory(Assembly.GetExecutingAssembly(), "EndlessGrowth");
            }
            LongEventHandler.QueueLongEvent(()=>DelayedUnpatch(harmony), "RPD_Unpatching", false, null);
        }
        static void DelayedUnpatch(Harmony harmony)
        {
            Unpatcher.UnpatchModContents(harmony);
        }
    }
}
