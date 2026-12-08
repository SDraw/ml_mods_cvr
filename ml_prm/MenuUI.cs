using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using System.IO;
using System.Reflection;

namespace ml_prm
{
    static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Page ms_page = null;
        static Category ms_category = null;

        internal static void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("PlayerRagdollMod", "PRM-Person", GetIconStream("prm_person.png"));

            ms_page = new Page("PlayerRagdollMod", "MainPage", true, "PRM-Person");
            ms_page.MenuTitle = "Player Ragdoll Mod";
            ms_page.MenuSubtitle = "Become a ragdoll and change various settings";

            ms_category = ms_page.AddCategory("Settings");

            ms_category.AddButton("Switch ragdoll", "PRM-Person", "Switch between normal and ragdoll state").OnPress += () =>
            {
                RagdollController.Instance?.SwitchRagdoll();
            };

            ms_category.AddToggle("Use hotkey", "Switch ragdoll mode with 'R' key", Settings.Hotkey).OnValueUpdated += (value) =>
            {
                Settings.Hotkey = value;
            };

            ms_category.AddToggle("Use gravity", "Apply gravity to ragdoll", Settings.Gravity).OnValueUpdated += (value) =>
            {
                Settings.Gravity = value;
            };

            ms_category.AddToggle("Buoyancy", "Enable buoyancy in fluid volumes", Settings.Buoyancy).OnValueUpdated += (value) =>
            {
                Settings.Buoyancy = value;
            };

            ms_category.AddToggle("Pointers reaction", "React to pointers of 'ragdoll' type", Settings.PointersReaction).OnValueUpdated += (value) =>
            {
                Settings.PointersReaction = value;
            };

           ms_category.AddToggle("Combat reaction", "Ragdoll upon combat system death", Settings.CombatReaction).OnValueUpdated += (value) =>
           {
               Settings.CombatReaction = value;
           };

            ms_category.AddToggle("Auto recover", "Automatically unragdoll after set recover delay", Settings.AutoRecover).OnValueUpdated += (value) =>
            {
                Settings.AutoRecover = value;
            };

            ms_category.AddToggle("Jump recover", "Recover from ragdoll state by jumping", Settings.JumpRecover).OnValueUpdated += (value) =>
            {
                Settings.JumpRecover = value;
            };

            ms_category.AddToggle("Slipperiness", "Enables/disables friction of ragdoll", Settings.Slipperiness).OnValueUpdated += (value) =>
            {
                Settings.Slipperiness = value;
            };

            ms_category.AddToggle("Bounciness", "Enables/disables bounciness of ragdoll", Settings.Bounciness).OnValueUpdated += (value) =>
            {
                Settings.Bounciness = value;
            };

            ms_category.AddToggle("Fall damage", "Enable ragdoll when falling from height", Settings.FallDamage).OnValueUpdated += (value) =>
            {
                Settings.FallDamage = value;
            };

            ms_category.AddToggle("Impact sounds", "Enable collision sound effects of ragdolled body parts", Settings.ImpactSounds).OnValueUpdated += (value) =>
            {
                Settings.ImpactSounds = value;
            };
            
            ms_category.AddToggle("Impact sync", "Enable collision sounds sync over network", Settings.ImpactSync).OnValueUpdated += (value) =>
            {
                Settings.ImpactSync = value;
            };
            
            ms_category.AddSlider("Velocity multiplier", "Velocity multiplier upon entering ragdoll state", Settings.VelocityMultiplier, 1f, 50f).OnValueUpdated += (value) =>
            {
                Settings.VelocityMultiplier = value;
            };
            
            ms_category.AddSlider("Movement drag", "Movement resistance", Settings.MovementDrag, 0f, 50f).OnValueUpdated += (value) =>
            {
                Settings.MovementDrag = value;
            };
            
            ms_category.AddSlider("Angular movement drag", "Rotation movement resistance", Settings.AngularDrag, 0f, 50f).OnValueUpdated += (value) =>
            {
                Settings.AngularDrag = value;
            };
            
            ms_category.AddSlider("Recover delay (seconds)", "Recover delay for automatic recover", Settings.RecoverDelay, 1f, 10f).OnValueUpdated += (value) =>
            {
                Settings.RecoverDelay = value;
            };
            
            ms_category.AddSlider("Fall limit", "Fall limit based on impact velocity", Settings.FallLimit, 4.5f, 44.5f).OnValueUpdated += (value) =>
            {
                Settings.FallLimit = value;
            };

            ms_category.AddSlider("Impact volume", "Volume of collision of ragdolled body parts", Settings.ImpactVolume, 0f, 100f, 0).OnValueUpdated += (value) =>
            {
                Settings.ImpactVolume = (int)value;
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
