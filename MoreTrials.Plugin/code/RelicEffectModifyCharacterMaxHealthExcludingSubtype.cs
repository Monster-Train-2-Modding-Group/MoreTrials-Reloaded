using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace MoreTrials.Plugin.code
{
    public sealed class RelicEffectModifyCharacterMaxHealthExcludingSubtypes : RelicEffectBase, ITurnPhaseStartOfPlayerTurnBeforeDrawRelicEffect, ITurnPhaseTimingRelicEffect, IRelicEffect
    {
        private Team.Type sourceTeam;
        private SubtypeData[]? excludedSubtypes;
        private int healAmount;
        private CharacterTriggerData.Trigger trigger;
        private SaveManager? saveManager;

        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return new PropDescriptions
            {
                [RelicEffectFieldNames.ParamSourceTeam.GetFieldName()] = new PropDescription("Source Team"),
                [RelicEffectFieldNames.ParamExcludeCharacterSubtypes.GetFieldName()] = new PropDescription("Excluded Character Subtypes"),
                [RelicEffectFieldNames.ParamInt.GetFieldName()] = new PropDescription("Heal Amount"),
                [RelicEffectFieldNames.ParamTrigger.GetFieldName()] = new PropDescription("Trigger"),
            };
        }

        public override void Initialize(RelicState relicState, RelicData relicData, RelicEffectData relicEffectData)
        {
            base.Initialize(relicState, relicData, relicEffectData);
            sourceTeam = relicEffectData.GetParamSourceTeam();
            excludedSubtypes = relicEffectData.GetParamExcludeCharacterSubtypes() ?? [];
            healAmount = relicEffectData.GetParamInt();
            trigger = relicEffectData.GetParamTrigger();
            if (trigger != CharacterTriggerData.Trigger.OnSpawn && trigger != CharacterTriggerData.Trigger.OnSpawnNotFromCard && trigger != CharacterTriggerData.Trigger.OnUnscaledSpawn)
            {
                Plugin.Logger.LogWarning($"Relic effect {GetType()} configured with a trigger event ({trigger}) that is not supported!");
            }
        }

        public bool TestEffectTurnPhaseTiming(RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
        {
            return false;
        }

        public IEnumerator ApplyEffectTurnPhaseTiming(RelicEffectParams relicEffectParams, ICoreGameManagers coreGameManagers)
        {
            yield break;
        }

        public override IEnumerator OnCharacterAdded(CharacterState character, CardState fromCard, ICoreGameManagers coreGameManagers)
        {
            saveManager = coreGameManagers.GetSaveManager();
            bool flag = fromCard != null;
            bool flag2 = character.HasStatusEffect("cardless");
            bool num = trigger == CharacterTriggerData.Trigger.OnSpawn && (flag || sourceTeam != Team.Type.Monsters) && !flag2;
            bool flag3 = trigger == CharacterTriggerData.Trigger.OnSpawnNotFromCard && (!flag || flag2);
            if ((num || flag3) && character.GetTeamType() == sourceTeam)
            {
                foreach (SubtypeData subtypeData in excludedSubtypes!)
                {
                    if (character.GetHasSubtype(subtypeData))
                    {
                        yield break;
                    }
                }
                if (character != null && character.GetHP() > 0)
                {
                    yield return TimingYieldIfNonCovenant(TimingContext.PreFire, saveManager);
                    fromCard?.GetTemporaryCardStateModifiers().IncrementAdditionalHP(healAmount);
                    yield return character.BuffMaxHP(healAmount, triggerOnHeal: false, _srcRelicState);
                    NotifyRelicTriggered(coreGameManagers.GetRelicManager(), character);
                    yield return TimingYieldIfNonCovenant(TimingContext.PostFire, saveManager);
                }
            }
        }

        public override string GetActivatedDescription()
        {
            string activatedKey = CardEffectAdjustMaxHealth.ActivatedKey;
            if (!activatedKey.HasTranslation())
            {
                return string.Empty;
            }
            return string.Format(activatedKey.Localize(), healAmount);
        }
    }

}
