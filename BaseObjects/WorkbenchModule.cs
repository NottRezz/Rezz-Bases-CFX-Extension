using Rezz_Bases_Server.BaseObjects;
using Rezz_Bases_Server.Enums;
using System;
internal class WorkbenchModule : BaseModule
{
    public WorkbenchModule(int id, string name, string label, string model, int grade)
    {
        ModuleId = id;
        ModuleName = name;
        ModuleLabel = label;
        ModuleModel = model;
        ModuleGrade = grade;
        ModuleType = ModuleType.Workbench;
        //ModuleHealth = 180;
    }

    public override void OnInteract(int playerId)
    {
        // Open crafting UI
        Console.WriteLine($"Player {playerId} opened workbench {ModuleId}");
    }
}