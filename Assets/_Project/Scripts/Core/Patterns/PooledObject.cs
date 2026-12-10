using UnityEngine;
using UnityEngine.Pool;

// Gắn tự động vào object do pool tạo ra để biết nó thuộc pool nào.
public class PooledObject : MonoBehaviour
{
    public ObjectPool<GameObject> Pool { get; set; }
    bool released;
    Coroutine autoRelease;

    void OnEnable() => released = false;

    public void ReleaseToPool()
    {
        if (released) return;   // tránh Release 2 lần trong cùng frame (vd: trúng 2 enemy)
        released = true;
        if (autoRelease != null) { StopCoroutine(autoRelease); autoRelease = null; }
        Pool.Release(gameObject);
    }

    // Thay cho Destroy(gameObject, seconds)
    public void ReleaseAfter(float seconds)
    {
        if (autoRelease != null) StopCoroutine(autoRelease);
        autoRelease = StartCoroutine(ReleaseRoutine(seconds));
    }

    System.Collections.IEnumerator ReleaseRoutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        autoRelease = null;
        ReleaseToPool();
    }
}
