using System.IO;
using UnityEditor;
using UnityEngine;

namespace WSMGameStudio.Utilities.InputSystem
{
    public class InputSystemUtilitiesLinks
    {
        [MenuItem("WSM Game Studio/Input System Utilities/Documentation")]
        static void OpenDocumentation()
        {
            string documentationFolder = "WSM Game Studio/Utilities/InputSystem/_Documentation/New Input System Utilities v1.0.0 - User Manual.pdf";
            DirectoryInfo info = new DirectoryInfo(Application.dataPath);
            string documentationPath = Path.Combine(info.Name, documentationFolder);
            Application.OpenURL(documentationPath);
        }

        [MenuItem("WSM Game Studio/Input System Utilities/Write a Review")]
        static void Review()
        {
            Application.OpenURL("https://assetstore.unity.com/packages/slug/344242");
        }
    } 
}
