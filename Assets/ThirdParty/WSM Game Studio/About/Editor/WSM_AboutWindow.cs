using UnityEditor;
using UnityEngine;

namespace WSMGameStudio.About
{
    public class WSM_AboutWindow : EditorWindow
    {
        private GUIStyle _menuBoxStyle;

        [MenuItem("WSM Game Studio/About", false, 12)]
        [MenuItem("WSM Game Studio/Support Request", false, 11)]
        public static void ShowWindow()
        {
            WSM_AboutWindow currentWindow = GetWindow<WSM_AboutWindow>("About WSM Game Studio");
            currentWindow.minSize = new Vector2(580, 400);
        }

        private void OnGUI()
        {
            //Set up the box style if null
            if (_menuBoxStyle == null)
            {
                _menuBoxStyle = new GUIStyle(GUI.skin.box);
                _menuBoxStyle.normal.textColor = GUI.skin.label.normal.textColor;
                _menuBoxStyle.fontStyle = FontStyle.Bold;
                _menuBoxStyle.alignment = TextAnchor.UpperLeft;
            }

            GUILayout.BeginVertical(_menuBoxStyle);

            #region ABOUT
            GUILayout.Label("About", EditorStyles.boldLabel);

            GUILayout.Label(@"Powerful & User-friendly Solutions for Unity 3D and Unreal Engine!

Please, leave a review in the asset store to support my work.

Thank you very much");
            GUILayout.Space(10);

            #endregion

            #region RECOMMENDED
            GUILayout.Label("Recommended", EditorStyles.boldLabel);

            GUILayout.BeginHorizontal();

            GUILayout.BeginVertical();
            if (GUILayout.Button("Train Controller Collection"))
                WSM_ExternalLinks.TrainControllerCollection();

            if (GUILayout.Button("Steam Games"))
                WSM_ExternalLinks.Steam();

            if (GUILayout.Button("Unity Assets"))
                WSM_ExternalLinks.UnityAssets();
            GUILayout.EndVertical();

            GUILayout.BeginVertical();
            if (GUILayout.Button("Heavy Machinery Collection"))
                WSM_ExternalLinks.HeavyMachineryCollection();

            if (GUILayout.Button("Official Website"))
                WSM_ExternalLinks.Website();

            if (GUILayout.Button("Unreal Assets"))
                WSM_ExternalLinks.UnrealAssets();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            #endregion

            #region SOCIAL MEDIA
            GUILayout.Label("Social Media", EditorStyles.boldLabel);
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Discord"))
                WSM_ExternalLinks.Discord();

            if (GUILayout.Button("Youtube"))
                WSM_ExternalLinks.Youtube();

            if (GUILayout.Button("Instagram"))
                WSM_ExternalLinks.Instagram();

            if (GUILayout.Button("Twitter"))
                WSM_ExternalLinks.Twitter();

            if (GUILayout.Button("Threads"))
                WSM_ExternalLinks.Threads();

            if (GUILayout.Button("Bluesky"))
                WSM_ExternalLinks.Bluesky();

            if (GUILayout.Button("Facebook"))
                WSM_ExternalLinks.Facebook();
            
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            #endregion

            #region SUPPPORT
            GUILayout.Label("Support", EditorStyles.boldLabel);

            GUILayout.Label(string.Format(@"For support requests, please message me at wsmgamestudio@gmail.com
Your request must included:

1) Asset Store Invoice Number
2) Detailed description of the issue (including Unity Editor Version)
3) A fullscreen uncropped screenshot of the issue"));

            if (GUILayout.Button("Support Request"))
                WSM_ExternalLinks.SupportRequest();
            
            #endregion

            GUILayout.EndVertical();
        }
    }
}
