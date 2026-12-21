using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class RealtimeNavSurfaceUpdater : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private NavMeshSurface surface;

    [Header("Runtime Auto-Update")]
    [SerializeField] private bool autoUpdateInPlayMode = true;
    [SerializeField] private float debounceSeconds = 0.25f;
    [SerializeField] private Transform[] watchedTransforms;

    [Header("Editor Auto-Update (Careful)")]
    [SerializeField] private bool autoUpdateInEditMode = false;

    private Vector3[] lastPositions;
    private Quaternion[] lastRotations;
    private Coroutine pendingRebuild;
    private bool editorRebuildQueued;

    private void OnEnable()
    {
        if (surface == null) surface = GetComponent<NavMeshSurface>();
        CacheWatchedTransforms();
    }

    private void Update()
    {
        if (surface == null) return;

        bool isPlaying = Application.isPlaying;
        if (isPlaying && !autoUpdateInPlayMode) return;
        if (!isPlaying && !autoUpdateInEditMode) return;

        if (HasWatchedTransformsChanged())
        {
            CacheWatchedTransforms();
            RequestRebuild(isPlaying);
        }
    }

    public void RequestRebuild(bool useDebounce = true)
    {
        if (surface == null) return;

        if (Application.isPlaying)
        {
            if (!useDebounce)
            {
                RebuildNow();
                return;
            }

            if (pendingRebuild != null) StopCoroutine(pendingRebuild);
            pendingRebuild = StartCoroutine(RebuildAfterDelay());
        }
#if UNITY_EDITOR
        else
        {
            if (editorRebuildQueued) return;
            editorRebuildQueued = true;
            EditorApplication.delayCall += EditorRebuildCallback;
        }
#endif
    }

    [ContextMenu("Rebuild NavMesh Now")]
    public void RebuildNow()
    {
        if (surface == null) return;

        NavMeshData data = surface.navMeshData;
        if (Application.isPlaying && data != null)
        {
            surface.UpdateNavMesh(data);
        }
        else
        {
            surface.BuildNavMesh();
        }

#if UNITY_EDITOR
        if (!Application.isPlaying && surface.navMeshData != null)
        {
            EditorUtility.SetDirty(surface);
            EditorUtility.SetDirty(surface.navMeshData);
        }
        SceneView.RepaintAll();
#endif
    }

    private IEnumerator RebuildAfterDelay()
    {
        yield return new WaitForSeconds(debounceSeconds);
        pendingRebuild = null;
        RebuildNow();
    }

#if UNITY_EDITOR
    private void EditorRebuildCallback()
    {
        editorRebuildQueued = false;
        if (this == null || surface == null) return;
        RebuildNow();
    }
#endif

    private void CacheWatchedTransforms()
    {
        if (watchedTransforms == null) return;

        lastPositions = new Vector3[watchedTransforms.Length];
        lastRotations = new Quaternion[watchedTransforms.Length];

        for (int i = 0; i < watchedTransforms.Length; i++)
        {
            Transform t = watchedTransforms[i];
            if (t == null) continue;
            lastPositions[i] = t.position;
            lastRotations[i] = t.rotation;
        }
    }

    private bool HasWatchedTransformsChanged()
    {
        if (watchedTransforms == null || lastPositions == null) return false;

        for (int i = 0; i < watchedTransforms.Length; i++)
        {
            Transform t = watchedTransforms[i];
            if (t == null) continue;

            if ((t.position - lastPositions[i]).sqrMagnitude > 0.0001f ||
                Quaternion.Angle(t.rotation, lastRotations[i]) > 0.05f)
            {
                return true;
            }
        }
        return false;
    }
}