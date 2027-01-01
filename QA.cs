using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using LogeMods.QuietTimeControls;
public static class QuietTimeQA {
    private static int n;
    public static void Rumble() {}
    public static void Sound() {}
    public static int WrongReturn(){return 1;}
    public static void WrongArg(int a){}
    static void Check(bool b,string desc){if(!b)throw new Exception(desc);n++;}
    public static string Run() {
        n=0;
        var r=typeof(QuietTimeQA).GetMethod("Rumble");
        var s=typeof(QuietTimeQA).GetMethod("Sound");
        int count;
        var original=new CodeInstruction(OpCodes.Call,r);
        Label label=new DynamicMethod("test",typeof(void),Type.EmptyTypes).GetILGenerator().DefineLabel();
        original.labels.Add(label);
        var block=new ExceptionBlock(ExceptionBlockType.BeginExceptionBlock);
        original.blocks.Add(block);
        var sound=new CodeInstruction(OpCodes.Call,s);
        var ret=new CodeInstruction(OpCodes.Ret);
        var c=RumbleRewriter.Rewrite(new[]{sound, original, ret},r,out count);
        Check(count==1,"one match");
        Check(c.Count==3,"length unchanged");
        Check(c[0].opcode==OpCodes.Call && object.Equals(c[0].operand,s),"sound unchanged");
        Check(c[1].opcode==OpCodes.Nop && c[1].operand==null,"remove only rumble");
        Check(c[1].labels.Count==1 && c[1].labels[0].Equals(label),"labels retained");
        Check(c[1].blocks.Count==1 && c[1].blocks[0].blockType==ExceptionBlockType.BeginExceptionBlock,"exception blocks retained");
        Check(c[2].opcode==OpCodes.Ret,"return unchanged");
        var zero=RumbleRewriter.Rewrite(new[]{sound,ret},r,out count);
        Check(count==0 && zero[0].opcode==OpCodes.Call,"zero unchanged");
        var first=new CodeInstruction(OpCodes.Call,r);var second=new CodeInstruction(OpCodes.Call,r);
        var two=RumbleRewriter.Rewrite(new[]{first,second,ret},r,out count);
        Check(count==2,"two found");
        Check(two[0].opcode==OpCodes.Call && two[1].opcode==OpCodes.Call,"two fail closed");
        var wrong=typeof(QuietTimeQA).GetMethod("WrongReturn");
        var w=new CodeInstruction(OpCodes.Call,wrong);
        Check(RumbleRewriter.Rewrite(new[]{w},wrong,out count)[0].opcode==OpCodes.Call && count==0,"wrong return");
        var arg=typeof(QuietTimeQA).GetMethod("WrongArg");
        var a=new CodeInstruction(OpCodes.Call,arg);
        Check(RumbleRewriter.Rewrite(new[]{a},arg,out count)[0].opcode==OpCodes.Call && count==0,"has argument");
        var virtualCall=new CodeInstruction(OpCodes.Callvirt,r);
        Check(RumbleRewriter.Rewrite(new[]{virtualCall},r,out count)[0].opcode==OpCodes.Callvirt && count==0,"not a static call");
        Check(RumbleRewriter.Rewrite(new[]{sound},null,out count)[0].opcode==OpCodes.Call && count==0,"null target");
        return "RUMBLE_REWRITE_PASS "+n;
    }
}