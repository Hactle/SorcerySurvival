using Unity.Entities;
using UnityEditor;
using UnityEngine;

public static class UpgradeDebug
{
    [MenuItem("Tools/Upgrades/Grant 1000 XP")]
    private static void GrantLevelTest() => GrantExperience(1000);

    [MenuItem("Tools/Upgrades/Grant 110000 XP")]
    private static void GrantLimitTest() => GrantExperience(110000);

    private static void GrantExperience(int amount)
    {
        var manager = World.DefaultGameObjectInjectionWorld.EntityManager;
        using var players = manager.CreateEntityQuery(typeof(PlayerTag));
        if (players.IsEmpty) return;

        var request = manager.CreateEntity(typeof(EventTag), typeof(ExperienceGainRequest));
        manager.SetComponentData(request, new ExperienceGainRequest { Value = amount });
    }

    [MenuItem("Tools/Upgrades/Grant 1000 XP", true)]
    [MenuItem("Tools/Upgrades/Grant 110000 XP", true)]
    private static bool CanGrant() =>
        Application.isPlaying && World.DefaultGameObjectInjectionWorld?.IsCreated == true;

    [CustomEditor(typeof(PanelsUIController))]
    private class PanelsEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            using (new EditorGUI.DisabledScope(!CanGrant()))
                if (GUILayout.Button("Grant 1000 XP (Play Mode)")) GrantLevelTest();
        }
    }
}
