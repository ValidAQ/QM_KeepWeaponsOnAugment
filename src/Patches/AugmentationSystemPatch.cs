using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using MGSC;

namespace QM_KeepWeaponsOnAugment.Patches
{
    /// <summary>
    /// Transpiler for AugmentationSystem.Augment.
    ///
    /// Vanilla has this block at the end of Augment:
    ///
    /// 	CreatureSystem.SetBareHandSlot(mercenary.CreatureData);
    /// 	if (!mercenary.CreatureData.Inventory.BareHandsSlot.Empty &&    <- always true
    ///         !mercenary.CreatureData.Inventory.PrimarySlot.Empty)
    /// 	{
    /// 		BasePickupItem first = mercenary.CreatureData.Inventory.PrimarySlot.First;
    /// 		activeCargo.AddItemAndReshuffleOptional(first);
    /// 	}
    ///
    /// SetBareHandSlot always populates BareHandsSlot when not wounded,
    /// (e.g. with a punch weapon associated with the arm),
    /// so `!BareHandsSlot.Empty` is always true and the
    /// weapon is unequipped unconditionally.
    ///
    /// Fix: replace the `BareHandsSlot.Empty` half of the condition with
    /// `PrimarySlot.IsBlocked`. SetBareHandSlot sets IsBlocked to
    /// HasAnyEffect<WoundEffectArmUnavailable>(), which is only true when the arm
    /// is genuinely unavailable (amputated/blocked by the new augmentation).
    ///
    /// Result: weapon is unequipped only when the arm actually cannot hold it.
    /// </summary>
    [HarmonyPatch(typeof(AugmentationSystem), nameof(AugmentationSystem.Augment))]
    public static class AugmentationSystem_Augment_Patch
    {
        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var bareHandsField = AccessTools.Field(typeof(Inventory), nameof(Inventory.BareHandsSlot));
            var primaryField   = AccessTools.Field(typeof(Inventory), nameof(Inventory.PrimarySlot));
            var getEmpty       = AccessTools.PropertyGetter(typeof(ItemStorage), nameof(ItemStorage.Empty));
            var getIsBlocked   = AccessTools.PropertyGetter(typeof(ItemStorage), nameof(ItemStorage.IsBlocked));

            var codes = new List<CodeInstruction>(instructions);

            // Locate ldfld BareHandsSlot followed immediately by callvirt get_Empty.
            int matchIdx = -1;
            for (int i = 0; i < codes.Count - 1; i++)
            {
                if (codes[i].LoadsField(bareHandsField))
                {
                    if (codes[i + 1].Calls(getEmpty))
                    {
                        matchIdx = i;
                        break;
                    }
                }
            }

            if (matchIdx < 0)
            {
                Plugin.Logger.LogError("Transpiler: BareHandsSlot.Empty check NOT found — dumping full IL:");
                for (int i = 0; i < codes.Count; i++)
                    Plugin.Logger.LogError($"  [{i:000}] {codes[i].opcode}  |  {codes[i].operand?.GetType().Name}: {codes[i].operand}");
                return codes;
            }

            // 1. ldfld BareHandsSlot  →  ldfld PrimarySlot
            codes[matchIdx].operand = primaryField;

            // 2. callvirt get_Empty  →  callvirt get_IsBlocked
            codes[matchIdx + 1].operand = getIsBlocked;

            // 3. Flip branch direction because we changed the condition sense.
            //    Original: brtrue[.s] = skip-body when Empty is true
            //    Needed:   brfalse[.s] = skip-body when IsBlocked is false
            var branchInstr = codes[matchIdx + 2];
            if (branchInstr.opcode == OpCodes.Brtrue_S)
                codes[matchIdx + 2].opcode = OpCodes.Brfalse_S;
            else if (branchInstr.opcode == OpCodes.Brtrue)
                codes[matchIdx + 2].opcode = OpCodes.Brfalse;
            else
                Plugin.Logger.LogError($"Expected brtrue[.s] at [{matchIdx + 2}], got {branchInstr.opcode} — branch NOT flipped, patch may be incorrect.");

            Plugin.Logger.Log("Transpiler: AugmentationSystem.Augment patched.");
            return codes;
        }
    }
}
