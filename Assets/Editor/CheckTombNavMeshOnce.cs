using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CheckTombNavMeshOnce
{
    private const string ScenePath = "Assets/Sci-Fi Tomb/Sci-FI Tomb Scene/Sci-FI Tomb Scene.unity";
    private static Gamecontroller controllerToValidate;
    private static UnityEngine.SceneManagement.Scene sceneToValidate;
    static CheckTombNavMeshOnce() { EditorApplication.delayCall += Run; }

    private static void Run()
    {
        if (EditorApplication.isPlaying) { EditorApplication.isPlaying = false; EditorApplication.delayCall += Run; return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.delayCall += Run; return; }
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath) { EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); EditorApplication.delayCall += Run; return; }

        var controller = Object.FindFirstObjectByType<Gamecontroller>();
        var surface = Object.FindFirstObjectByType<NavMeshSurface>();
        if (controller == null || surface == null) { Debug.LogError("NAV_CHECK missing controller or NavMeshSurface"); return; }
        Debug.Log("NAV_REPAIR_BEGIN count=" + controller.ChessBoard.Count);
        var expansion = GameObject.Find("Map Expansion - Eastern Gallery");
        var tilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Sci-Fi Tomb/Prefabs/floor_tile_05.prefab");
        bool rebuildRouteReferences = controller.ChessBoard.Count == 56 && expansion != null && tilePrefab != null;
        if (rebuildRouteReferences)
        {
            for (int i = 0; i < 12; i++)
            {
                var entry = controller.ChessBoard[41 + i];
                if (entry == null || entry.name != "Eastern Gallery Route " + (i + 1).ToString("00"))
                {
                    rebuildRouteReferences = true;
                    break;
                }
                rebuildRouteReferences = false;
            }
        }
        if (rebuildRouteReferences)
        {
            var remove = new List<GameObject>();
            for (int i = 0; i < expansion.transform.childCount; i++)
            {
                var child = expansion.transform.GetChild(i).gameObject;
                if (child.name.StartsWith("Eastern Gallery Route ") || child.name == "NavMesh Seam Bridge - 41-42") remove.Add(child);
            }
            foreach (var child in remove) Object.DestroyImmediate(child);

            Vector3[] routePositions =
            {
                new Vector3(30f, 0f, 6f), new Vector3(36f, 0f, 6f),
                new Vector3(42f, 0f, 6f), new Vector3(48f, 0f, 6f),
                new Vector3(48f, 0f, 0f), new Vector3(48f, 0f, -6f),
                new Vector3(48f, 0f, -12f), new Vector3(42f, 0f, -12f),
                new Vector3(36f, 0f, -12f), new Vector3(30f, 0f, -12f),
                new Vector3(24f, 0f, -12f), new Vector3(24f, 0f, -6f)
            };
            for (int i = 0; i < routePositions.Length; i++)
            {
                var tile = (GameObject)PrefabUtility.InstantiatePrefab(tilePrefab, expansion.transform);
                tile.name = "Eastern Gallery Route " + (i + 1).ToString("00");
                tile.transform.position = routePositions[i];
                tile.transform.rotation = controller.ChessBoard[40].transform.rotation;
                tile.transform.localScale = controller.ChessBoard[40].transform.lossyScale;
                controller.ChessBoard[41 + i] = tile;
            }
            EditorUtility.SetDirty(controller);
            Debug.Log("NAV_REBUILT_ROUTE_REFERENCES count=" + routePositions.Length);
        }
        AddContinuousEastConnector(expansion, tilePrefab);

        controller.maxPosition = controller.ChessBoard.Count;
        Debug.Log("NAV_REBUILD_BEGIN count=" + controller.ChessBoard.Count + " surface=" + surface.useGeometry + " radius=" + surface.GetBuildSettings().agentRadius);
        surface.RemoveData();
        NavMesh.RemoveAllNavMeshData();
        surface.BuildNavMesh();
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        controllerToValidate = controller;
        sceneToValidate = scene;
        EditorApplication.delayCall += ValidateAfterRebuild;
    }

    private static void ValidateAfterRebuild()
    {
        if (controllerToValidate == null || !sceneToValidate.IsValid()) return;
        Debug.Log("NAV_CHECK_BEGIN count=" + controllerToValidate.ChessBoard.Count);
        int failures = 0;
        for (int i = 0; i < controllerToValidate.ChessBoard.Count; i++)
        {
            int j = (i + 1) % controllerToValidate.ChessBoard.Count;
            if (controllerToValidate.ChessBoard[i] == null || controllerToValidate.ChessBoard[j] == null)
            {
                failures++;
                Debug.LogError("NAV_NULL_ENTRY " + i + "->" + j + " null=" + (controllerToValidate.ChessBoard[i] == null) + "/" + (controllerToValidate.ChessBoard[j] == null));
                continue;
            }
            Vector3 a = controllerToValidate.ChessBoard[i].transform.position;
            Vector3 b = controllerToValidate.ChessBoard[j].transform.position;
            bool aOk = NavMesh.SamplePosition(a + Vector3.up * 0.5f, out NavMeshHit ah, 3f, NavMesh.AllAreas);
            bool bOk = NavMesh.SamplePosition(b + Vector3.up * 0.5f, out NavMeshHit bh, 3f, NavMesh.AllAreas);
            var path = new NavMeshPath();
            bool calculated = aOk && bOk && NavMesh.CalculatePath(ah.position, bh.position, NavMesh.AllAreas, path);
            bool complete = calculated && path.status == NavMeshPathStatus.PathComplete;
            if (!complete) failures++;
            Debug.Log($"NAV_SEGMENT {i}->{j} sample={aOk}/{bOk} path={(calculated ? path.status.ToString() : "NoSample")} A={a} B={b}");
        }
        Debug.Log("NAV_CHECK_DONE count=" + controllerToValidate.ChessBoard.Count + " failures=" + failures);
    }

    private static void AddContinuousEastConnector(GameObject expansion, GameObject tilePrefab)
    {
        if (expansion == null || tilePrefab == null) return;
        const string name = "NavMesh Continuous East Connector";
        for (int i = expansion.transform.childCount - 1; i >= 0; i--)
        {
            var child = expansion.transform.GetChild(i);
            if (child.name.StartsWith("NavMesh Seam Overlay - ") || child.name == name) Object.DestroyImmediate(child.gameObject);
        }

        var overlay = new GameObject(name);
        overlay.transform.SetParent(expansion.transform, true);
        overlay.transform.position = new Vector3(24f, 0.03f, 3f);
        var mesh = new Mesh { name = "ContinuousEastWalkSurface" };
        float halfX = 3.2f;
        float halfZ = 25.5f;
        mesh.vertices = new[] {
            new Vector3(-halfX, 0f, -halfZ), new Vector3(-halfX, 0f, halfZ),
            new Vector3(halfX, 0f, halfZ), new Vector3(halfX, 0f, -halfZ)
        };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        overlay.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = overlay.AddComponent<MeshRenderer>();
        var prefabRenderer = tilePrefab.GetComponentInChildren<Renderer>();
        if (prefabRenderer != null) renderer.sharedMaterial = prefabRenderer.sharedMaterial;
        Debug.Log("NAV_ADDED_CONTINUOUS_EAST_CONNECTOR at " + overlay.transform.position);
    }
}
