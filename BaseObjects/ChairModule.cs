using Rezz_Bases_Server.BaseObjects;
using Rezz_Bases_Server.Enums;
using System;

internal class ChairModule : BaseModule
{
    public ChairModule(int id, string name, string label, string model, int grade)
    {
        ModuleId = id;
        ModuleName = name;
        ModuleLabel = label;
        ModuleModel = model;
        ModuleGrade = grade;
        ModuleType = ModuleType.Chair;
        //ModuleHealth = 75;
    }

    public override void OnInteract(int playerId)
    {
        // Sit action
        Console.WriteLine($"Player {playerId} sat on chair {ModuleId}");
    }
}