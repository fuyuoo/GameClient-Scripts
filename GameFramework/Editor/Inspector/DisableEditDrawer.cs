using GameFramework.Base;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
	[CustomPropertyDrawer(typeof(DisableEditAttribute))]
	public class DisableEditDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginDisabledGroup(true);
			EditorGUI.PropertyField(position, property, label);
			EditorGUI.EndDisabledGroup();
		}
	}
}