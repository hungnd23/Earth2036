using UnityEngine;

// SINGLETON PATTERN
// Đảm bảo mỗi manager chỉ có một bản duy nhất trong scene và có thể truy cập
// từ bất kỳ đâu qua T.Instance, thay vì phải kéo thả tham chiếu vào từng script.
//
// Lưu ý: project tắt Domain Reload (Enter Play Mode Options), nên biến static
// không tự reset khi bấm Play lại. Instance cũ đã bị hủy sẽ được Unity coi là null
// (so sánh bằng toán tử == của UnityEngine.Object), nên vẫn an toàn.
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"Có nhiều hơn một {typeof(T).Name} trong scene, hủy bản thừa.");
            Destroy(gameObject);
            return;
        }
        Instance = (T)this;
    }

    protected virtual void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
