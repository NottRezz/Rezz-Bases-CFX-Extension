using Rezz_Bases_Server.BaseObjects;
using Rezz_Bases_Server.Enums;
using System;
using System.Reflection.Emit;
internal class TentModule : BaseModule
{
    public TentModule(int id, string name, string label, string model, int grade)
    {
        ModuleId = id;
        ModuleName = name;
        ModuleLabel = label;
        ModuleModel = model;
        ModuleGrade = grade;
        ModuleType = ModuleType.Tent;
        //ModuleHealth = 200;
    }

    public override void OnInteract(int playerId)
    {
        // Could be sleep / stash / fast travel
        Console.WriteLine($"Player {playerId} interacted with tent {ModuleId}");
    }

    protected override void OnDestroyed()
    {
        Console.WriteLine($"Tent {ModuleId} destroyed");

        base.OnDestroyed();
    }
}