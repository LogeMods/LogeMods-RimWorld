using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Steam;

namespace LogeMods.QuietTimeControls
{
    [StaticConstructorOnStartup]
    public static class Startup
    {
        static Startup()
        {
            try
            {
                var target = AccessTools.Method(typeof(TimeControls), "PlaySoundOf", new[] { typeof(TimeSpeed) });
                var rumble = AccessTools.Method(typeof(SteamDeck), "Vibrate", Type.EmptyTypes);
                if (target == null || rumble == null || !rumble.IsStatic || rumble.ReturnType != typeof(void))
                {
                    Log.Warning("[LogeMods Quiet Time Controls] API changed; leaving vibration unchanged.");
                    return;
                }
                var transpiler = AccessTools.Method(typeof(Startup), "RemoveTimeControlRumble");
                new Harmony("logemods.quiettimecontrols").Patch(target, transpiler: new HarmonyMethod(transpiler));
            }
            catch (Exception ex)
            {
                Log.Warning("[LogeMods Quiet Time Controls] Patch unavailable; " + ex.Message);
            }
        }

        public static IEnumerable<CodeInstruction> RemoveTimeControlRumble(IEnumerable<CodeInstruction> instructions)
        {
            var rumble = AccessTools.Method(typeof(SteamDeck), "Vibrate", Type.EmptyTypes);
            int count;
            var code = RumbleRewriter.Rewrite(instructions, rumble, out count);
            if(count != 1)
                Log.Warning("[LogeMods Quiet Time Controls] Expected one time-control rumble call; found " + count + ". Left unchanged.");
            return code;
        }
    }
}