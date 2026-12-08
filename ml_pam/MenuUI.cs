using ABI_RC.Core;
using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using ABI_RC.Systems.UI.UILib.UIObjects.Objects;
using System.IO;
using System.Reflection;

namespace ml_pam
{
    internal static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Page ms_page = null;
        static Category ms_category = null;
        static MultiSelection ms_leadHandSelection = null;

        static internal void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("PickupArmMovement", "PAM-Hand", GetIconStream("pam_hand.png"));
            QuickMenuAPI.PrepareIcon("PickupArmMovement", "PAM-Hands", GetIconStream("pam_hands.png"));

            ms_page = Page.GetOrCreatePage("PickupArmMovement", "MainPage", true, "PAM-Hand");
            ms_page.MenuTitle = "Pickup Arm Movement";
            ms_page.MenuSubtitle = "Hands movement for better interaction";

            ms_category = ms_page.AddCategory("Settings");
            ms_category.AddToggle("Enabled", "Toggle hands movement", Settings.Enabled).OnValueUpdated += (value) =>
            {
                Settings.Enabled = value;
            };

            ms_leadHandSelection = new MultiSelection("Leading hand", CVRTools.GetPrettyEnumNames<Settings.LeadHand>(), (int)Settings.LeadingHand);
            ms_leadHandSelection.OnOptionUpdated += (value) =>
            {
                Settings.LeadingHand = (Settings.LeadHand)value;
            };

            ms_category.AddButton("Leading hand", "PAM-Hands", "Leading hand for interaction").OnPress += () =>
            {
                QuickMenuAPI.OpenMultiSelect(ms_leadHandSelection);
            };

            ms_category.AddToggle("Extend hands", "Extend hands with keys", Settings.HandsExtension).OnValueUpdated += (value) =>
            {
                Settings.HandsExtension = value;
            };

            ms_category.AddSlider("Grab offset", "Offset from center of screen/grab point", Settings.GrabOffset, 0f, 1f).OnValueUpdated += (value) =>
            {
                Settings.GrabOffset = value;
            };

            ms_category.AddSlider("Hands extension speed", "", Settings.ExtensionSpeed, 1f, 50f).OnValueUpdated += (value) =>
            {
                Settings.ExtensionSpeed = value;
            };

            ms_ready = true;
        }

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
