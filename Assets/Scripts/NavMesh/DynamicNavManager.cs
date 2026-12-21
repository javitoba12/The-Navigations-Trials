using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class DynamicNavManager : MonoBehaviour
{
    [SerializeField] private NavMeshSurface surface;
    [SerializeField] private float rebuildCooldown = 0.2f;

    private Coroutine rebuildRoutine;

    public void RequestRebuild()
    {
        if (surface == null) return;
        if (rebuildRoutine != null) StopCoroutine(rebuildRoutine);
        rebuildRoutine = StartCoroutine(RebuildDelayed());
    }

    private IEnumerator RebuildDelayed()
    {
        yield return new WaitForSeconds(rebuildCooldown);

        NavMeshData data = surface.navMeshData;
        if (data != null)
        {
            surface.UpdateNavMesh(data);
        }
        else
        {
            surface.BuildNavMesh();
        }

        rebuildRoutine = null;
    }
}