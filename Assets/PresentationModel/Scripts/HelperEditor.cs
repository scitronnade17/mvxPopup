using UnityEditor;
using UnityEngine;

namespace Lessons.Architecture.PM
{
    [CustomEditor(typeof(Helper))]
    public sealed class HelperEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Helper helper = (Helper)target;

            if (GUILayout.Button("Add XP"))
            {
                helper.AddXP();
            }

            if (GUILayout.Button("Show popup"))
            {
                helper.ShowPopup();
            }
        }

    }
}