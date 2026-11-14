using UnityEditor;
using UnityEngine;

namespace WSMGameStudio.About
{
    public static class WSM_ExternalLinks
    {
        [MenuItem("WSM Game Studio/Official Website", false, 0)]
        public static void Website()
        {
            OpenUrl("https://wsmgamestudio.com/");
        }

        [MenuItem("WSM Game Studio/Recommended Assets/Train Controller Collection", false, 0)]
        public static void TrainControllerCollection()
        {
            OpenUrl("https://assetstore.unity.com/lists/train-controller-104802");
        }

        [MenuItem("WSM Game Studio/Recommended Assets/Heavy Machinery Collection", false, 1)]
        public static void HeavyMachineryCollection()
        {
            OpenUrl("https://assetstore.unity.com/lists/heavy-machinery-150323");
        }

        [MenuItem("WSM Game Studio/Recommended Assets/Unity Assets", false, 2)]
        public static void UnityAssets()
        {
            OpenUrl("https://assetstore.unity.com/publishers/29374");
        }

        [MenuItem("WSM Game Studio/Recommended Assets/Unreal Assets", false, 3)]
        public static void UnrealAssets()
        {
            OpenUrl("https://www.fab.com/sellers/WSM%20Game%20Studio");
        }

        public static void Facebook()
        {
            OpenUrl("https://www.facebook.com/WSMGameStudio/");
        }

        public static void Instagram()
        {
            OpenUrl("https://www.instagram.com/wsmgamestudio/");
        }

        public static void Twitter()
        {
            OpenUrl("https://x.com/WSMGameStudio");
        }

        public static void Discord()
        {
            OpenUrl("https://discord.gg/6qSAB4z");
        }

        public static void Bluesky()
        {
            OpenUrl("https://bsky.app/profile/wsmgamestudio.bsky.social");
        }

        public static void Threads()
        {
            OpenUrl("https://www.threads.net/@wsmgamestudio");
        }

        public static void Steam()
        {
            OpenUrl("https://store.steampowered.com/developer/wsmgamestudio");
        }

        public static void Youtube()
        {
            OpenUrl("https://www.youtube.com/@WSMGameStudio?sub_confirmation=1");
        }

        public static void SupportRequest()
        {
            OpenUrl("mailto:wsmgamestudio@gmail.com");
        }

        public static void OpenUrl(string url)
        {
            bool dialogResult = EditorUtility.DisplayDialog("External Link", string.Format("You are being redirected out of the Unity Editor to {0}{1}{1}Do you wish to proceed?", url, System.Environment.NewLine), "Proceed", "Cancel");

            if (dialogResult)
                Application.OpenURL(url);
        }
    }
}
