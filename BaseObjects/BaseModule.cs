// BaseModule.cs
using CitizenFX.Core;
using Rezz_Bases_Server.Enums;
using System;


namespace Rezz_Bases_Server.BaseObjects
{
    internal abstract class BaseModule
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleLabel { get; set; }
        public string ModuleModel { get; set; }
        public int ModuleHealth { get; set; }
        public Vector3 ModuleCoords { get; set; }
        public float ModuleHeading { get; set; }
        public int ModuleGrade { get; set; }
        public ModuleType ModuleType { get; set; }

        public abstract void OnInteract(int playerId);

        public virtual void OnDamaged(int damage)
        {
            ModuleHealth -= damage;

            if (ModuleHealth <= 0)
            {
                ModuleHealth = 0;
                OnDestroyed();
            }
        }

        protected virtual void OnDestroyed()
        {
            Console.WriteLine($"Module {ModuleId} was destroyed");

            // shared destroy logic here
            // remove from dictionary
            // notify clients
            // delete spawned entity
            // mark as destroyed in DB
        }
    }
}