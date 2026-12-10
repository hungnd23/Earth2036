# Earth 2036

Game bắn súng 2D góc nhìn từ trên xuống làm bằng Unity. Người chơi tiêu diệt quái, thu thập năng lượng
để triệu hồi Boss, hạ Boss và nhặt USB để chiến thắng.

## Cách chơi

| Điều khiển | Tác dụng |
|---|---|
| WASD / Mũi tên | Di chuyển |
| Chuột | Ngắm |
| Chuột trái | Bắn |
| Chuột phải | Nạp đạn |
| Esc | Tạm dừng |

**Luật chơi:** tiêu diệt **EnergyEnemy** để rơi Energy → nhặt đủ 3 Energy thì **Boss** xuất hiện →
hạ Boss để rơi **USB** → nhặt USB là thắng. **HealEnemy** hồi máu khi chết, **ExplosionEnemy** phát nổ gây sát thương xung quanh.

Boss có 5 kỹ năng ngẫu nhiên: bắn thẳng, bắn vòng tròn 12 tia, hồi máu, gọi quái con, dịch chuyển tới chỗ người chơi.

## Chạy project

1. Mở bằng Unity Hub. Phiên bản ghi trong `ProjectSettings/ProjectVersion.txt`.
2. Mở scene `Assets/_Project/Scenes/Main.unity` và bấm Play.

## Cấu trúc thư mục

```
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Animations/   Animation clip & Animator controller
│   │   ├── Cursors/      Con trỏ chuột (thường, bắn, nạp đạn)
│   │   ├── Sprites/      Hình nhân vật, quái, đạn, vật phẩm
│   │   ├── Tiles/        Tile & tile palette của bản đồ
│   │   └── UI/           Hình nền menu
│   ├── Audio/
│   │   ├── Music/        Nhạc nền thường & nhạc Boss
│   │   └── SFX/          Tiếng súng, nạp đạn, nhặt năng lượng
│   ├── Prefabs/
│   │   ├── Enemies/      Basic, Mini, Energy, Heal, Explosion
│   │   ├── Projectiles/  Đạn người chơi, đạn Boss
│   │   ├── Pickups/      Energy, USB
│   │   ├── Effects/      Máu, vụ nổ
│   │   └── UI/           Thanh máu
│   ├── Scenes/
│   │   └── Main.unity
│   └── Scripts/
│       ├── Core/         GameManager, AudioManager
│       │   └── Patterns/ Singleton, GameEvents, ObjectPoolManager, PooledObject
│       ├── Player/       Player, PlayerCollision, Gun, PlayerBullet
│       ├── Enemies/      Enemy (lớp cha) + các loại quái, Boss, EnemySpawner, EnemyBullet
│       ├── Effects/      Explosion
│       └── UI/           GameUi, CursorManager
├── Settings/             Cấu hình URP 2D
└── TextMesh Pro/         Font & tài nguyên của TextMesh Pro
```

`_Project` có dấu gạch dưới để luôn nằm trên cùng, tách nội dung của game khỏi asset của Unity và package.

## Design pattern

| Pattern | File | Dùng để |
|---|---|---|
| **Singleton** | `Core/Patterns/Singleton.cs` | `GameManager.Instance`, `AudioManager.Instance` thay cho kéo thả tham chiếu |
| **Observer** | `Core/Patterns/GameEvents.cs` | Player phát sự kiện chết / nhặt Energy / nhặt USB; GameManager và AudioManager tự lắng nghe |
| **Object Pool** | `Core/Patterns/ObjectPoolManager.cs` | Tái sử dụng đạn người chơi, đạn Boss, hiệu ứng máu |

Chi tiết và luồng sự kiện: xem [DESIGN_PATTERNS.md](DESIGN_PATTERNS.md).

### Lưu ý khi sửa code

- Project **tắt Domain Reload** (Project Settings → Editor → Enter Play Mode Options), nên biến `static`
  giữ giá trị giữa các lần bấm Play. Các class pattern tự reset hoặc kiểm tra object đã bị hủy.
- Object lấy từ pool chạy lại `OnEnable()` mỗi lần được lấy ra. Khởi tạo lại trạng thái ở đó, không dùng `Start()`.
