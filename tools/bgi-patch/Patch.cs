using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

// 用途：在 FufuLauncher.Services.GameLauncherService 的 LaunchGameAsync 状态机中，
// 于 gamePid > 0 分支（NotifyGameStarted 之前）注入对 LaunchBetterGIAsync(default) 的调用。
// 用法：patch.exe <in.dll> <out.dll> [preserve|plain]
internal static class Patcher
{
    private static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("usage: patch.exe <in.dll> <out.dll> [preserve|plain]");
            return 1;
        }

        string inPath = args[0];
        string outPath = args[1];
        bool preserve = args.Length < 3 || args[2] != "plain";

        var resolver = new AssemblyResolver();
        var ctx = new ModuleContext(resolver);
        resolver.DefaultModuleContext = ctx;

        ModuleDefMD mod = ModuleDefMD.Load(inPath, ctx);
        Console.WriteLine("module  : " + mod.FullName);
        Console.WriteLine("signed  : " + (mod.Assembly.PublicKey != null));

        TypeDef svc = null;
        foreach (TypeDef t in mod.GetTypes())
        {
            if (t.FullName == "FufuLauncher.Services.GameLauncherService") { svc = t; break; }
        }
        if (svc == null) { Console.WriteLine("ERR: GameLauncherService not found"); return 2; }

        MethodDef bgi = null;
        foreach (MethodDef m in svc.Methods)
        {
            if (m.Name == "LaunchBetterGIAsync") { bgi = m; break; }
        }
        if (bgi == null) { Console.WriteLine("ERR: LaunchBetterGIAsync not found"); return 3; }

        TypeDef sm = null;
        foreach (TypeDef n in svc.NestedTypes)
        {
            if (n.Name.String.StartsWith("<LaunchGameAsync>"))
            {
                foreach (MethodDef m in n.Methods)
                {
                    if (m.Name == "MoveNext") { sm = n; break; }
                }
                if (sm != null) { break; }
            }
        }
        if (sm == null) { Console.WriteLine("ERR: LaunchGameAsync state machine not found"); return 4; }
        Console.WriteLine("state machine: " + sm.Name);

        FieldDef thisField = null;
        foreach (FieldDef f in sm.Fields)
        {
            if (f.Name == "<>4__this") { thisField = f; break; }
        }
        if (thisField == null) { Console.WriteLine("ERR: <>4__this not found"); return 5; }

        MethodDef moveNext = null;
        foreach (MethodDef m in sm.Methods)
        {
            if (m.Name == "MoveNext") { moveNext = m; break; }
        }
        if (moveNext == null || moveNext.Body == null) { Console.WriteLine("ERR: MoveNext body missing"); return 6; }

        var body = moveNext.Body;

        body.Instructions.SimplifyMacros(body.Variables, moveNext.Parameters);
        IList<Instruction> ins = body.Instructions;

        // 注入点：callvirt NotifyGameStarted() 之前，形如
        //   ldloc outer ; ldfld _quickFpsHotkeyService ; callvirt NotifyGameStarted()
        int callIdx = -1;
        for (int i = 0; i < ins.Count; i++)
        {
            Instruction x = ins[i];
            if (x.OpCode.Code == Code.Callvirt && x.Operand is IMethod && ((IMethod)x.Operand).Name == "NotifyGameStarted")
            {
                callIdx = i;
                break;
            }
        }
        if (callIdx < 0) { Console.WriteLine("ERR: NotifyGameStarted call not found"); return 7; }

        int fldIdx = -1;
        for (int i = callIdx - 1; i >= 0 && i >= callIdx - 4; i--)
        {
            Instruction x = ins[i];
            if (x.OpCode.Code == Code.Ldfld && x.Operand is IField && ((IField)x.Operand).Name == "_quickFpsHotkeyService")
            {
                fldIdx = i;
                break;
            }
        }
        if (fldIdx <= 0) { Console.WriteLine("ERR: _quickFpsHotkeyService ldfld not found"); return 8; }

        Instruction anchor = ins[fldIdx - 1];
        Local outerLocal = anchor.Operand as Local;
        if (anchor.OpCode.Code != Code.Ldloc || outerLocal == null)
        {
            Console.WriteLine("ERR: unexpected instruction before _quickFpsHotkeyService: " + anchor.OpCode.Code + " " + anchor.Operand);
            return 8;
        }
        Console.WriteLine("anchor  : ldloc V_" + outerLocal.Index + " (outer GameLauncherService), IL_" + anchor.Offset.ToString("X4"));

        // CancellationToken 类型签名：直接复用 LaunchBetterGIAsync 方法签名里的参数类型（ValueTypeSig）
        TypeSig ctSig = bgi.MethodSig.Params[0];
        ITypeDefOrRef ctType = ctSig.ToTypeDefOrRef();
        Console.WriteLine("ct sig  : " + ctSig.TypeName + " / " + ctSig.GetType().Name + "  scope=" + (ctType.Scope == null ? "<null>" : ctType.Scope.ToString()));

        int insertAt = ins.IndexOf(anchor);
        if (insertAt < 0) { Console.WriteLine("ERR: anchor lost"); return 9; }

        var local = new Local(ctSig);
        body.Variables.Add(local);

        var injected = new List<Instruction>();
        injected.Add(Instruction.Create(OpCodes.Ldloc, outerLocal));
        injected.Add(Instruction.Create(OpCodes.Ldloca, local));
        injected.Add(Instruction.Create(OpCodes.Initobj, ctType));
        injected.Add(Instruction.Create(OpCodes.Ldloc, local));
        injected.Add(Instruction.Create(OpCodes.Call, bgi));
        injected.Add(Instruction.Create(OpCodes.Pop));

        for (int i = 0; i < injected.Count; i++) { ins.Insert(insertAt + i, injected[i]); }
        body.Instructions.OptimizeMacros();

        Console.WriteLine("injected " + injected.Count + " instructions, new local #" + (body.Variables.Count - 1));

        var opts = new ModuleWriterOptions(mod);
        opts.Logger = DummyLogger.NoThrowInstance;
        if (preserve) { opts.MetadataOptions.Flags = MetadataFlags.PreserveAll; }

        try
        {
            mod.Write(outPath, opts);
        }
        catch (Exception ex)
        {
            Console.WriteLine("WRITE FAILED (" + (preserve ? "preserve" : "plain") + "): " + ex.GetType().Name + ": " + ex.Message);
            return 10;
        }
        finally
        {
            mod.Dispose();
        }

        Console.WriteLine("written : " + outPath);
        return 0;
    }
}
