# Anatolia: Define

**Anadolu arkeoloji + turistik dükkan simülatörü.**
Unity 6.4 URP · Single-player · First-person · Steam için.

Oyuncu birinci şahıs arkeolog olarak karavanıyla Anadolu'daki kazı alanlarına gider, voxel/deforme zeminde eser çıkarır, karavanın yanındaki turistik dükkanda ürün satar, personel işe alıp delege eder, her bölgenin "değerli eserini" bulunca yeni bölgeye geçer.

Tür: Simulation / First-Person / Management — Dig Island × Supermarket Simulator melezi.

---

## Durum (18 Nisan 2026)

| Alan | Durum |
|------|-------|
| First Person Controller | ✅ Çalışıyor (Starter Assets: Character Controllers URP) |
| Temel kazma mekaniği (küp tabanlı) | ✅ Prototype çalışıyor, splatter efektli |
| Mesh deformation terrain (200m derinlik) | ✅ Script hazır, sahneye yerleştirilmeyi bekliyor |
| Core sistemler (GameManager, TimeSystem, EventBus, SaveSystem) | ✅ Skelet hazır |
| Player sistemleri (Stats, Interaction, Inventory) | ✅ Skelet hazır |
| Data layer (Item/Artifact/Product/Recipe/Region) | ✅ ScriptableObject tipleri hazır |
| HUD (Energy, Money, Clock, Inventory, Interact Prompt) | ✅ Script hazır |
| Çatalhöyük sahnesi | 🟡 Editor script var, menüden tek tıkla kurulur |
| Crafting | 🟡 Skeleton, UI eksik |
| Personel sistemi | ❌ Henüz yok |
| Dükkan mekaniği | ❌ Henüz yok |
| Voxel terrain (gerçek deformable) | ❌ 3 aday repo değerlendirmede |

---

## Klasör Yapısı

```
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Animations/
│   │   ├── Materials/
│   │   ├── Models/
│   │   ├── References/       ← Gemini referans görselleri buraya
│   │   └── Textures/
│   ├── Audio/
│   ├── Prefabs/
│   ├── Scenes/                ← Catalhoyuk.unity (menüden oluşur)
│   ├── ScriptableObjects/
│   │   ├── Artifacts/
│   │   ├── Products/
│   │   ├── Recipes/
│   │   └── Regions/
│   └── Scripts/
│       ├── Core/              GameManager, TimeSystem, EventBus, SaveSystem, GameConstants
│       │   └── Data/          ItemData, ArtifactData, ProductData, RecipeData, RegionData
│       ├── Crafting/          CraftingStation
│       ├── Editor/            CatalhoyukSceneBuilder, DefineItemDatabaseBuilder (menüler)
│       ├── Mining/            MiningController, DiggableTerrain, DiggableBlock, LootSpawner, PickupItem, BreakableBlock
│       ├── Personnel/         (boş, ileride)
│       ├── Player/            PlayerStats, PlayerInteraction, InventorySystem, IInteractable
│       ├── Region/            (boş, ileride)
│       ├── Shop/              (boş, ileride)
│       └── UI/                HUDController, InventoryUI, InteractPromptUI
├── Starter Assets/            ← Unity resmi FPS controller paketi (import edildi)
└── Scenes/
    └── SampleScene.unity      ← boş, kullanılmıyor
```

Starter Assets sample altında ayrıca `Playground.unity` var — geliştirme/test sahnesi. Bu sahneye dokunulmadı.

---

## Nasıl Çalıştırılır

### İlk kurulum (sabah ilk açılışta)

1. Unity Hub → projeyi aç (Unity 6000.4.3f1)
2. Editor açılınca compile bitsin (alt sağda spinner durur)
3. Menüden: **Define → Data → Build Example Items** (örnek ürün + eser + bölge dataları oluşur)
4. Menüden: **Define → Scene → Build Catalhoyuk** (Çatalhöyük sahnesi tek tıkla kurulur)
5. Sahne açılacak — üstteki Play butonuna bas

### MCP For Unity

Proje kökünde MCP For Unity kurulu. `Window → MCP for Unity` ile sunucuyu başlatıp Claude Code'a bağlayabilirsin. Bağlantı aktif olduğu sürece Claude sahneye doğrudan müdahale edebilir.

### Paket bağımlılıkları

Starter Assets: Character Controllers (URP) — import edilmiş.
Cinemachine, Input System, TextMeshPro, URP — hazır.
Ekstra paket kurulmadı.

---

## Bir Sonraki Büyük Adım

**Voxel terrain seçimi** (kullanıcı kararı bekliyor — `GECE_RAPORU.md` içinde 3 aday repo listesi var).

Voxel sistem entegre olunca mesh deformation (şimdi hazır olan `DiggableTerrain.cs`) gerçek voxel chunk sistemine geçirilir — Dig Island tarzı çukur kazma ve 200m derinlik gerçek anlamda mümkün olur.

---

## Lisans

Oyun içeriği sahibi: Gökay Küpeli. Kod/asset lisansları: bakılacak.
Third-party paketler kendi lisanslarıyla.
