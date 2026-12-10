using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// OBJECT POOL PATTERN
// Thay vì Instantiate/Destroy đạn liên tục (tốn CPU và sinh rác cho GC),
// ta giữ sẵn các object đã tạo và tái sử dụng: Spawn() lấy ra, Release() cất lại.
// Mỗi prefab có một pool riêng. Manager tự tạo khi cần, không phải thêm vào scene.
public class ObjectPoolManager : MonoBehaviour
{
    static ObjectPoolManager instance;

    readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    static ObjectPoolManager Instance
    {
        get
        {
            if (instance == null)
                instance = new GameObject("[ObjectPoolManager]").AddComponent<ObjectPoolManager>();
            return instance;
        }
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        var pool = Instance.GetPool(prefab);
        var go = pool.Get();
        go.transform.SetPositionAndRotation(position, rotation);
        go.SetActive(true);   // bật sau khi đặt vị trí để OnEnable/OnTrigger không chạy ở chỗ cũ
        return go;
    }

    // Cất object về pool. Object không đến từ pool thì Destroy như bình thường.
    public static void Release(GameObject go)
    {
        var pooled = go.GetComponent<PooledObject>();
        if (pooled != null && pooled.Pool != null && instance != null) pooled.ReleaseToPool();
        else Destroy(go);
    }

    // Thay cho Destroy(go, seconds)
    public static void ReleaseAfter(GameObject go, float seconds)
    {
        var pooled = go.GetComponent<PooledObject>();
        if (pooled != null && pooled.Pool != null) pooled.ReleaseAfter(seconds);
        else Destroy(go, seconds);
    }

    ObjectPool<GameObject> GetPool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;

        ObjectPool<GameObject> created = null;
        created = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                var go = Instantiate(prefab, transform);
                go.SetActive(false);
                go.AddComponent<PooledObject>().Pool = created;
                return go;
            },
            actionOnGet: go => { },                         // Spawn() tự bật sau khi đặt vị trí
            actionOnRelease: go => go.SetActive(false),
            actionOnDestroy: go => Destroy(go),
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 200);
        pools[prefab] = created;
        return created;
    }

    void OnDestroy()
    {
        // Scene bị load lại thì toàn bộ object trong pool cũng bị hủy theo
        if (instance == this) instance = null;
        pools.Clear();
    }
}
