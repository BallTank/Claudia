using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// ObjectTrigger 클래스를 사용
[CustomEditor(typeof(ObjectTrigger))]
public class EditObjectTrigger : Editor
{
    ObjectTrigger OT;
    void OnEnable() { OT = target as ObjectTrigger; }

    public override void OnInspectorGUI()
    {
        UseProperty("objectType");
        switch (OT.objectType)
        {
            case PuzzleType.TempThrough:
                OT.setString = EditorGUILayout.TagField("이 태그와 접촉하면", OT.setString);
                OT.setFloat = EditorGUILayout.FloatField("이 시간동안 통로", OT.setFloat);
                break;
            case PuzzleType.BreakRespawn:
                OT.setObject = (GameObject)EditorGUILayout.ObjectField("생성 이펙트", OT.setObject, typeof(GameObject), true);
                OT.setBool = EditorGUILayout.Toggle("재생성을 한다면", OT.setBool);
                OT.setFloat = EditorGUILayout.FloatField("초 후에 리스폰", OT.setFloat);

                break;
            case PuzzleType.DropObject:
                OT.setString = EditorGUILayout.TagField("이 태그와 접촉하면", OT.setString);
                OT.setVector = EditorGUILayout.Vector3Field("이 위치에", OT.setVector);
                OT.setBool = EditorGUILayout.Toggle("로컬좌표로", OT.setBool);
                OT.setObject = (GameObject)EditorGUILayout.ObjectField("이것을 생성한다", OT.setObject, typeof(GameObject), true);
                break;
            case PuzzleType.ActiveFalse:
                OT.setFloat = EditorGUILayout.FloatField("초 간격", OT.setFloat);
                break;
        }
        if (GUI.changed)
            EditorUtility.SetDirty(target);

    }

    // Todo 주석달기
    void UseProperty(string propertyName)
    {
        SerializedProperty tps = serializedObject.FindProperty(propertyName);
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(tps, true);
        if (EditorGUI.EndChangeCheck())
            serializedObject.ApplyModifiedProperties();
    }
}
