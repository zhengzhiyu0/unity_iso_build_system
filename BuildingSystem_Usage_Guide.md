# 建筑系统配置与使用指南

本文档详细说明如何配置 `BuildingData` 以及如何在场景中搭建完整的建造测试环境。

## 1. 创建建筑数据 (BuildingData)

`BuildingData` 是一个 ScriptableObject，用于定义每种建筑的属性（名称、图标、大小、造价、产出等）。

### 步骤：
1.  在 Unity 编辑器的 **Project 窗口** 中，导航到你存放数据的文件夹（建议：`Assets/Data/Buildings`）。
2.  **右键点击** -> **Create** -> **IsoGame** -> **Building Data**。
3.  为新创建的文件命名（例如：`FarmData` 或 `FactoryData`）。
4.  在 **Inspector 面板** 中配置参数：

| 属性名 | 说明 | 示例值 |
| :--- | :--- | :--- |
| **Building Name** | 建筑的显示名称 | `农田` |
| **Size** | 建筑占用的网格大小 (X, Y) | `(2, 2)` 表示占用 2x2 的格子 |
| **Prefab** | 建筑在场景中生成的预制体 | 拖入制作好的 `FarmPrefab` (见下文) |
| **Icon** | UI 上显示的图标 | 拖入一个 Sprite 图片 |
| **Construction Time** | 建造所需时间（秒） | `5` |
| **Wood Cost** | 木材消耗 | `100` |
| **Stone Cost** | 石料消耗 | `0` |
| **Produced Resource** | 产出资源类型 | `Food` |
| **Production Amount** | 每次产出数量 | `10` |
| **Production Interval** | 产出间隔时间（秒） | `10` |

---

## 2. 制作建筑预制体 (Building Prefab)

每个建筑都需要一个对应的 Prefab，用于在场景中显示。

### 步骤：
1.  在场景中创建一个新的 **Sprite** (Right click -> 2D Object -> Sprites -> Square/Isometric Diamond)。
2.  设置好它的 Sprite 图片（建议使用菱形底座的建筑图片）。
    *   *注意：确保图片的 Pivot 点设置在底部中心，以便正确对齐网格。*
3.  挂载 **Building** 脚本：
    *   选中物体，点击 **Add Component**，搜索并添加 `Building`。
    *   *注意：不需要手动在 Inspector 中给 `Building` 脚本赋值，代码会在生成时自动初始化。*
4.  调整 **Sorting Layer**：
    *   建议将建筑的 `Order in Layer` 设为较高值，或者使用自定义 Sorting Axis (Y轴排序) 以处理遮挡关系。
5.  将制作好的物体拖入 Project 窗口制成 **Prefab**。
6.  **重要**：将这个 Prefab 拖回到第 1 步创建的 `BuildingData` 的 **Prefab** 字段中。

---

## 3. 场景环境搭建

为了测试建造系统，场景中必须包含以下核心组件。

### A. GridManager (网格管理)
1.  创建一个空物体，命名为 `GameManager`。
2.  挂载 `GridManager` 脚本。
3.  **配置参数**：
    *   **Tilemap**：拖入场景中的 Tilemap（如果有）。
    *   **Tile Width**：菱形网格的宽度（例如 `1.28` 对应 128px）。
    *   **Tile Height**：菱形网格的高度（例如 `0.64` 对应 64px）。
    *   **Origin**：网格原点，通常保持 `(0, 0)`。

### B. BuildingManager (建造管理)
1.  在 `GameManager` 物体上，继续挂载 `BuildingManager` 脚本。
2.  **配置参数**：
    *   **Ground Tilemap**：拖入地面的 Tilemap（用于检测是否点击在地图上）。
    *   **Buildings Container**：在场景中创建一个空物体命名为 `Buildings`，然后拖入此项。所有新建筑都会生成在这个物体下，保持层级整洁。
    *   **Highlight Prefab**：
        *   制作一个半透明的绿色菱形 Sprite（大小匹配网格）。
        *   制成 Prefab 并拖入此处。
        *   用于显示鼠标移动时的建造预览格。
    *   **Valid Color**：合法位置颜色（绿色半透明）。
    *   **Invalid Color**：非法位置颜色（红色半透明）。

### C. InputManager (输入管理)
1.  在 `GameManager` 物体上，挂载 `InputManager` 脚本。
2.  **Main Camera**：拖入主相机（默认为空会自动获取）。

### D. CameraController (相机控制)
1.  选中场景中的 **Main Camera**。
2.  挂载 `CameraController` 脚本。
3.  调整缩放和移动速度参数。

### E. BuildScene (测试脚本)
1.  在 `GameManager` 物体上，挂载 `BuildScene` 脚本。
2.  **Test Buildings 数组**：
    *   设置 Size 为 4（对应按键 1-4）。
    *   将步骤 1 中创建的 `BuildingData` 文件（如 `FarmData`, `FactoryData` 等）分别拖入 Element 0, 1, 2, 3。

---

## 4. 开始测试

1.  点击 Unity 编辑器的 **Play** 按钮。
2.  按下键盘 **1**：鼠标跟随会出现预览框。
    *   移动鼠标，预览框会吸附网格。
    *   绿色表示可建造，红色表示不可建造（如重叠）。
3.  **左键点击**：放置建筑。
4.  按下 **ESC**：取消当前建造状态。
5.  **右键拖动**：平移视角。
6.  **滚轮滚动**：缩放视角。

---

## 常见问题

*   **点击没反应？**
    *   检查 `InputManager` 是否挂载且处于激活状态。
    *   检查是否有 UI 遮挡了射线检测。
*   **建筑位置不对齐？**
    *   检查 `GridManager` 中的 `Tile Width` 和 `Tile Height` 是否与你的美术资源匹配。
    *   检查 Prefab 的 Pivot 是否在底部中心。
*   **高亮框不显示？**
    *   检查 `BuildingManager` 中是否配置了 `Highlight Prefab`。
