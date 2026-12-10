using System;
using UnityEngine;

// OBSERVER PATTERN
// Kênh sự kiện trung tâm. Bên phát (Player, PlayerCollision) chỉ thông báo
// "chuyện gì vừa xảy ra" mà không cần biết ai đang nghe. Bên nghe (GameManager,
// AudioManager...) tự đăng ký trong OnEnable và hủy đăng ký trong OnDisable.
// Muốn thêm hệ thống mới (thành tích, thống kê...) chỉ cần đăng ký thêm,
// không phải sửa Player hay PlayerCollision.
public static class GameEvents
{
    public static event Action<float, float> PlayerHealthChanged;   // (máu hiện tại, máu tối đa)
    public static event Action PlayerDied;
    public static event Action EnergyCollected;
    public static event Action UsbCollected;

    public static void RaisePlayerHealthChanged(float current, float max) => PlayerHealthChanged?.Invoke(current, max);
    public static void RaisePlayerDied() => PlayerDied?.Invoke();
    public static void RaiseEnergyCollected() => EnergyCollected?.Invoke();
    public static void RaiseUsbCollected() => UsbCollected?.Invoke();

    // Domain Reload đang tắt: xóa mọi đăng ký cũ mỗi lần bấm Play
    // để không gọi nhầm vào object của lần chơi trước.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetAll()
    {
        PlayerHealthChanged = null;
        PlayerDied = null;
        EnergyCollected = null;
        UsbCollected = null;
    }
}
