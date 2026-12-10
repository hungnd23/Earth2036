# Design patterns trong Earth2036

| Pattern | File | Thay thế cho |
|---|---|---|
| Singleton | `Assets/_Project/Scripts/Core/Patterns/Singleton.cs`, dùng bởi `GameManager`, `AudioManager` | Kéo thả `[SerializeField] GameManager/AudioManager` vào Player, Gun, PlayerCollision, GameUi |
| Observer | `Assets/_Project/Scripts/Core/Patterns/GameEvents.cs` | Player/PlayerCollision gọi thẳng `GameOverMenu()`, `AddEnergy()`, `WinGame()`, `PlayEnergySound()` |
| Object Pool | `Assets/_Project/Scripts/Core/Patterns/ObjectPoolManager.cs`, `PooledObject.cs` | `Instantiate`/`Destroy` đạn người chơi, đạn boss, hiệu ứng máu |

## Luồng sự kiện (Observer)

- `Player.Die()` → `GameEvents.PlayerDied` → `GameManager.GameOverMenu()`
- `PlayerCollision` nhặt Energy → `GameEvents.EnergyCollected` → `GameManager.AddEnergy()` + `AudioManager.PlayEnergySound()`
- `PlayerCollision` nhặt USB → `GameEvents.UsbCollected` → `GameManager.WinGame()`
- `Player` đổi máu → `GameEvents.PlayerHealthChanged` (chưa có ai nghe, để sẵn cho UI/thành tích sau này)

## Lưu ý

Project tắt Domain Reload (Project Settings > Editor > Enter Play Mode Options), nên biến `static`
giữ giá trị giữa các lần bấm Play. `GameEvents` tự xóa đăng ký cũ bằng
`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`; Singleton và pool kiểm tra object đã bị hủy
bằng toán tử `==` của Unity.

## Sửa lỗi đi kèm

- `BossEnemy.BanDanThuong()` dùng `AddComponent<EnemyBullet>()` trong khi prefab đã có sẵn component này,
  sinh ra 2 `EnemyBullet` trên mỗi viên đạn. Đã đổi sang `GetComponent`.
- `Player.Die()` có thể bị gọi nhiều lần liên tiếp khi đứng trong vùng sát thương; đã thêm cờ `isDead`.
- Pool tạo object dưới một cha đang tắt, để `OnEnable()` của đạn không chạy trước khi `PooledObject` được gắn
  (nếu không, đạn sẽ bị `Destroy` sau 0,5 giây trong khi pool vẫn giữ nó → `MissingReferenceException`).
