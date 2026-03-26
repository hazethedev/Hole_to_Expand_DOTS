using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[CustomEditor(typeof(CoinGizmo))]
public class CustomCoinEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CoinGizmo myScript = (CoinGizmo)target;
        if (GUILayout.Button("Build Object"))
        {
            myScript.PlaceAll();
        }
    }
}
#endif