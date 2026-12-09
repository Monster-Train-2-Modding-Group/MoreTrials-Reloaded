using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Extensions;

namespace MoreTrials.Plugin
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger = new(MyPluginInfo.PLUGIN_GUID);
        public void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;

            var files = ProcessConfiguration();

            var builder = Railhead.GetBuilder();
            builder.Configure(
                MyPluginInfo.PLUGIN_GUID,
                c =>
                {
                    c.AddMergedJsonFile(files);
                }
            );

            /*Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll();*/
        }

        private List<string> ProcessConfiguration()
        {
            List<string> files = [
                "json/sins/AggressiveAmulet.json",
                "json/sins/AncientHate.json",
                "json/sins/ArmorEmblem.json",
                "json/sins/EntropicBreath.json",
                "json/sins/EntropicDust.json",
                "json/sins/PurifyingAmulet.json",
                "json/sins/RegenerativeBlessing.json",
                "json/sins/Retribution.json",
                "json/sins/SavageDeathroar.json",
                "json/sins/SavageMist.json",
                "json/trials/existing/T1/MarkOfInvasionForUnitDraft.json",
                "json/trials/existing/T1/MindMuddlerForUnitDraft.json",
                "json/trials/existing/T1/PyreDampenerForUnitDraft.json",
                "json/trials/existing/T1/ToughAsNailsForUnitDraft.json",
                "json/trials/existing/T2/MarkOfInvasionForArtifact.json",
                "json/trials/existing/T2/MindMuddlerForArtifact.json",
                "json/trials/existing/T2/PyreDampenerForArtifact.json",
                "json/trials/existing/T2/ToughAsNailsForArtifact.json",
                "json/trials/legacy/T1/AggressiveAmuletForGold.json",
                "json/trials/legacy/T1/AggressiveAmuletForUnitDraft.json",
                "json/trials/legacy/T1/ArmorEmblemForGold.json",
                "json/trials/legacy/T1/ArmorEmblemForUnitDraft.json",
                "json/trials/legacy/T1/RetributionForGold.json",
                "json/trials/legacy/T1/RetributionForUnitDraft.json",
                "json/trials/legacy/T2/AggressiveAmuletForArtifact.json",
                "json/trials/legacy/T2/AggressiveAmuletForGold.json",
                "json/trials/legacy/T2/AncientHateForArtifact.json",
                "json/trials/legacy/T2/AncientHateForGold.json",
                "json/trials/legacy/T2/ArmorEmblemForArtifact.json",
                "json/trials/legacy/T2/ArmorEmblemForGold.json",
                "json/trials/legacy/T2/RetributionForArtifact.json",
                "json/trials/legacy/T2/RetributionForGold.json",
                "json/trials/legacy/T3/AggressiveAmuletForGold.json",
                "json/trials/legacy/T3/ArmorEmblemForGold.json",
                "json/trials/legacy/T3/RetributionForGold.json",
                "json/trials/new/T1/RegenerativeBlessingForGold.json",
                "json/trials/new/T1/RegenerativeBlessingForUnitDraft.json",
                "json/trials/new/T2/PurifyingAmuletForArtifact.json",
                "json/trials/new/T2/PurifyingAmuletForGold.json",
                "json/trials/new/T2/RegenerativeBlessingForArtifact.json",
                "json/trials/new/T2/RegenerativeBlessingForGold.json",
                "json/trials/new/T3/EntropicBreath.json",
                "json/trials/new/T3/EntropicDust.json",
                "json/trials/new/T3/PurifyingAmulet.json",
                "json/trials/new/T3/RegenerativeBlessing.json",
                "json/trials/new/T3/SavageDeathroar.json",
                "json/trials/new/T3/SavageMist.json"
            ];

            return files;
        }
    }

    /*[HarmonyPatch(typeof(SaveManager), nameof(SaveManager.SetupTrial))]
    public class TestTrials
    {
        public static void Postfix(string trialId, int distance, int rewardIndex, SaveManager __instance)
        {
            var trial = __instance.GetAllGameData().FindTrialData(trialId);
            Plugin.Logger.LogError($"{trialId} {trial?.name} {distance} {rewardIndex}");
        }
    }*/
}
