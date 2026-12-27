using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AbilityDefinition))]
public class AbilityDefinitionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "m_Script", "Levels");
        var ability = (AbilityDefinition)target;
        if (ability.Prefab == null || string.IsNullOrWhiteSpace(ability.DisplayName))
            EditorGUILayout.HelpBox("Assign a prefab and a display name.", MessageType.Warning);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Level 1  /  Learn from prefab", EditorStyles.boldLabel);
        var levels = serializedObject.FindProperty("Levels");
        int needed = Mathf.Max(0, serializedObject.FindProperty("MaxLevel").intValue - 1);
        if (levels.arraySize < needed)
        {
            serializedObject.ApplyModifiedProperties();
            Undo.RecordObject(ability, "Add upgrade levels");
            while (ability.Levels.Count < needed) ability.Levels.Add(new AbilityUpgrade());
            EditorUtility.SetDirty(ability);
            serializedObject.Update();
        }

        for (int i = 0; i < needed; i++)
        {
            var step = levels.GetArrayElementAtIndex(i);
            var type = step.FindPropertyRelative("Type");
            var choice = type.enumValueIndex == (int)UpgradeType.PropertyChoice;
            bool valid = i < ability.Levels.Count && ability.Levels[i].IsValid;
            string name = choice ? "Choose a property" : "Stat increase";
            step.isExpanded = EditorGUILayout.Foldout(step.isExpanded,
                $"Level {i + 2}  /  {name}" + (valid ? "" : "  (incomplete)"), true);
            if (!step.isExpanded) continue;
            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.PropertyField(type);
                EditorGUILayout.PropertyField(step.FindPropertyRelative(choice ? "Properties" : "Increases"), true);
                if (!valid)
                    EditorGUILayout.HelpBox(choice
                        ? "Add 2 or 3 properties with a name, description and effect."
                        : "Add at least one effect. Use only effects supported by the prefab.", MessageType.Warning);
            }
        }
        serializedObject.ApplyModifiedProperties();
    }
}

[CustomPropertyDrawer(typeof(EffectEntry))]
public class EffectEntryDrawer : PropertyDrawer
{
    private readonly Type[] Effects = TypeCache.GetTypesDerivedFrom<AbilityUpgradeEffect>()
        .Where(t => !t.IsAbstract && t.IsSerializable && t.GetConstructor(Type.EmptyTypes) != null)
        .OrderBy(t => t.Name).ToArray();
    private readonly string[] Names;

    public EffectEntryDrawer()
    {
        Names = new[] { "Select effect" }
            .Concat(Effects.Select(t => ObjectNames.NicifyVariableName(t.Name))).ToArray();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var effect = property.FindPropertyRelative("Effect");
        return EditorGUIUtility.singleLineHeight + (effect.managedReferenceValue == null ? 0 :
            EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(effect, true));
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var effect = property.FindPropertyRelative("Effect");
        int current = Array.IndexOf(Effects, effect.managedReferenceValue?.GetType()) + 1;
        position.height = EditorGUIUtility.singleLineHeight;
        int next = EditorGUI.Popup(position, label.text, current, Names);
        if (current != next)
        {
            effect.managedReferenceValue = next == 0 ? null : Activator.CreateInstance(Effects[next - 1]);
            effect.isExpanded = true;
            return;
        }
        if (next == 0) return;
        position.y += position.height + EditorGUIUtility.standardVerticalSpacing;
        position.height = EditorGUI.GetPropertyHeight(effect, true);
        EditorGUI.PropertyField(position, effect, new GUIContent("Parameters"), true);
    }
}
