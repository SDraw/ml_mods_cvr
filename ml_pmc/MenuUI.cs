using ABI_RC.Systems.UI.UILib;
using ABI_RC.Systems.UI.UILib.UIObjects;
using System.IO;
using System.Reflection;

namespace ml_pmc
{
    internal static class MenuUI
    {
        static readonly string ms_namespace = typeof(MenuUI).Namespace;
        static bool ms_ready = false;

        static Category ms_category = null;

        static string ms_selectedPlayer = "";

        static internal void Init()
        {
            if(ms_ready)
                return;

            QuickMenuAPI.PrepareIcon("PlayerMovementCopycat", "PMC-Dance", GetIconStream("pmc_dance.png"));

            ms_category = QuickMenuAPI.PlayerSelectPage.AddCategory("Player Movement Copycat", "PlayerMovementCopycat");

            ms_category.AddButton("Copy movement", "PMC-Dance", "Start/stop copy of player's movement").OnPress += () =>
            {
                // Target selected and start copying
                PoseCopycat.Instance?.RequestTarget(ms_selectedPlayer);
            };

            ms_category.AddToggle("Copy position", "Copy target player's position change", Settings.CopyPosition).OnValueUpdated += (value) =>
            {
                Settings.CopyPosition = value;
            };

            ms_category.AddToggle("Copy rotation", "Copy target player's rotation change", Settings.CopyRotation).OnValueUpdated += (value) =>
            {
                Settings.CopyRotation = value;
            };

            ms_category.AddToggle("Copy gestures", "Copy target player's gestures", Settings.CopyGestures).OnValueUpdated += (value) =>
            {
                Settings.CopyGestures = value;
            };

            ms_category.AddToggle("Mix head rotation", "Mix target player's pose and local head rotation", Settings.LookAtMix).OnValueUpdated += (value) =>
            {
                Settings.LookAtMix = value;
            };

            ms_category.AddToggle("Mirror pose", "Mirror target player's pose", Settings.MirrorPose).OnValueUpdated += (value) =>
            {
                Settings.MirrorPose = value;
            };

            ms_category.AddToggle("Mirror position", "Mirror target player's position change", Settings.MirrorPosition).OnValueUpdated += (value) =>
            {
                Settings.MirrorPosition = value;
            };

            ms_category.AddToggle("Mirror rotation", "Mirror target player's rotation change", Settings.MirrorRotation).OnValueUpdated += (value) =>
            {
                Settings.MirrorRotation = value;
            };

            QuickMenuAPI.OnPlayerSelected += (_, id) => ms_selectedPlayer = id;

            ms_ready = true;
        }

        public static void ShowAlert(string p_message) => QuickMenuAPI.ShowAlertToast(p_message);

        static Stream GetIconStream(string p_name) => Assembly.GetExecutingAssembly().GetManifestResourceStream(ms_namespace + ".resources.icons." + p_name);
    }
}
