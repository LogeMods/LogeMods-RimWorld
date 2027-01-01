using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace LogeMods.QuietTimeControls
{
    public static class RumbleRewriter
    {
        public static List<CodeInstruction> Rewrite(IEnumerable<CodeInstruction> input, MethodInfo rumble, out int count)
        {
            var code = new List<CodeInstruction>(input);
            count = 0;
            if (rumble == null || !rumble.IsStatic || rumble.ReturnType != typeof(void) || rumble.GetParameters().Length != 0)
                return code;
            int index = -1;
            for (int j = 0; j < code.Count; j++)
            {
                if (code[j].opcode == OpCodes.Call && object.Equals(code[j].operand, rumble)) { index = j; count++; }
            }
            if (count != 1) return code;
            // Stack-neutral removal of a single zero-argument, void call. Retain all labels and exception boundaries.
            code[index].opcode = OpCodes.Nop;
            code[index].operand = null;
            return code;
        }
    }
}