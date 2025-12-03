# 完整指令：2D 菱形网格建造类游戏

## 1. 网格实现：菱形网格
- 使用 Unity 原生的 **Tilemap** 组件，设置 Tilemap 为 **Isometric** 模式来实现菱形网格。
- 每个网格的大小为 **64×64 px** 或 **128×128 px**，确保在网格内不留空隙。
- 整个网格系统需要控制网格数量 100*100 个网格

### 坐标转换：
- 屏幕坐标 (sx, sy) ↔ 逻辑网格坐标 (gx, gy)
- 转换公式：
```csharp
screenX = (gx - gy) * (tileWidth / 2) + originX
screenY = (gx + gy) * (tileHeight / 2) + originY
```
- 反向转换：
```csharp
dx = sx - originX
dy = sy - originY
gx = (dy / (tileHeight / 2) + dx / (tileWidth / 2)) / 2
gy = (dy / (tileHeight / 2) - dx / (tileWidth / 2)) / 2
```

## 2. 新建建筑的步骤：点击建筑显示可建造区域
1. **新建建筑物选择**：
   - 玩家点击 UI 中的建筑图标，选择需要建造的建筑（例如农田、工厂等）。
   - 根据所选建筑的类型，显示该建筑物在网格上的 **可建造区域**（绿色高亮表示可建造，红色高亮表示不可建造）。

```csharp
void OnBuildingSelected(BuildingType selectedBuilding) {
    currentBuilding = selectedBuilding; // 设置当前选择的建筑类型
    ShowBuildingPlacementArea(currentBuilding);
}
```

2. **显示建筑物占地范围**：
   - 当玩家点击新建建筑时，显示建筑物的占地范围（例如 2x2 或 3x3 的网格区域），并显示绿色高亮表示该位置可以建造。
   - 使用 **Tilemap** 或 **SpriteRenderer** 来渲染占地区域并高亮显示。

```csharp
void ShowBuildingPlacementArea(BuildingType building) {
    Vector2Int buildingSize = building.GetSize(); // 获取建筑物的占地大小
    Vector3[] area = GetBuildingArea(selectedGrid, buildingSize);
    HighlightAvailableArea(area);
}

// 高亮显示可建造区域（绿色）
void HighlightAvailableArea(Vector3[] area) {
    foreach (var position in area) {
        HighlightTile(position, Color.green); // 可建造区域显示绿色
    }
}
```

## 3. 建筑物放置与状态管理
- 每个建筑物是一个 **GameObject**，使用 **SpriteRenderer** 渲染。
- 点击有效网格时，建筑物生成并放置。
    - 如果该区域不可建造（如水域或障碍物），禁止建筑放置并显示提示。
- 建筑物状态：
    - **建造中**：占位模型（如脚手架）。
    - **已完成**：切换为最终建筑模型并开始资源生产。

## 4. 工人路径寻找与建造
- 工人使用 **A* 寻路算法** 或 Unity **NavMeshAgent** 来计算最短路径，避免障碍并到达建筑物位置。
- 工人从 **工人帐篷** 或屏幕外的起始位置开始，计算路径并移动到建筑物。

## 5. 相机控制功能
- **双指捏合缩放**：
    - 获取两指间的距离变化，实时调整相机 **orthographicSize**。
    - 缩放范围：[最小值：5，最大值：30]。
    - 缩放代码示例：
```csharp
float pinchAmount = (touch1.position - touch2.position).magnitude;
camera.orthographicSize = Mathf.Clamp(camera.orthographicSize - pinchAmount * zoomSpeed, minSize, maxSize);
```

- **双指朝外滑动放大场景**：
    - 双指滑动时，根据两指的滑动距离变化来调整缩放。

- **单指移动镜头**：
    - 监听单指触摸，实时更新 **Camera.transform.position** 来实现相机平移。

## 6. 触摸输入与交互
- **单指操作**：点击并放置建筑，获取点击位置并将其转换为网格坐标。
- **双指操作**：双指捏合用于缩放，双指朝外滑动用于放大场景。
    - 双指滑动：通过触摸点的变化来实时调整相机缩放。
    - 单指拖动：实现场景的平移和视角控制。

## 7. 资源管理与建筑状态
- 每个建筑物会消耗一定资源（如木材、石料等）来建造。
- 建筑完成后，根据建筑类型（如农田、工厂等）产生不同的资源。
- 建筑状态：
    - **建造中**：显示占位模型（脚手架等）。
    - **完成**：资源产出开始，显示建筑的最终外观。

## 8. 性能优化
- **对象池**：使用对象池来管理建筑物、工人等物体，避免频繁创建和销毁。
- **场景剔除（Culling）**：使用 Unity 的 **Frustum Culling** 来剔除视野外的物体，减少不必要的渲染。
- **粒子优化**：对于远景时的特效，关闭粒子系统或减少效果，优化渲染性能。

## 9. 附加功能
- **建筑升级**：可选择支持建筑升级功能，每个建筑升级后带来更高的效率或新的功能。
- **多个工人建造**：支持多个工人同时工作，通过路径寻找和协作建造多个建筑。

## 10. 输入事件管理
- **单指点击**：通过触摸输入获取建筑物的点击位置并进行建筑物放置。
- **长按检测**：使用触摸输入来检测建筑物是否长按，如果是，则显示建筑物的占地范围并允许移动。
- **拖动建筑物**：用户长按后可以将建筑物拖动到新位置，并通过网格检查该位置是否合法。

## 11. 移动已经建造好的建筑
- **建筑物的移动功能**：
   - 当玩家 **长按建筑物** 时，显示该建筑物的占地范围。
   - 可以将建筑物拖动到一个新的未被占用的网格上。

- **显示建筑占地范围**：
   - 当玩家长按建筑物时，通过 **Tilemap** 或 **SpriteRenderer** 渲染建筑物的占地范围（如建筑物所占的多个网格格子）。
   - 可以使用半透明或不同颜色的网格背景来高亮显示占地范围，避免玩家放置到不合法的区域。
   - 计算占地范围时，需要考虑建筑物的大小（例如 2x2、3x3 网格大小）。

```csharp
// 假设建筑物大小为 2x2 格子
Vector2Int buildingSize = new Vector2Int(2, 2);  // 占地范围大小（例如 2x2）
Vector3[] buildingArea = CalculateBuildingArea(gx, gy, buildingSize);
HighlightOccupiedArea(buildingArea);
```

## 12. 长按建筑显示占地范围
- **显示绿色高亮**：在合法区域显示绿色。
- **显示红色高亮**：在不可放置区域显示红色。

```csharp
void HighlightTile(Vector3 position, Color highlightColor) {
    GameObject tile = new GameObject("TileHighlight");
    SpriteRenderer renderer = tile.AddComponent<SpriteRenderer>();
    renderer.sprite = highlightSprite;  // 需要一个透明的方块图像
    renderer.color = highlightColor;
    tile.transform.position = position;
}
```

## 13. 确认和取消建造
- **确认建造**：
   - 点击 **对号** 时，检查目标位置是否合法。如果合法，建筑物被放置，并更新其状态。

- **取消建造**：
   - 点击 **叉号** 时，取消当前建筑物的放置，恢复建筑选择界面，玩家可以重新选择位置。

```csharp
void OnConfirmButtonClicked() {
    if (IsPlacementValid(targetGrid, currentBuilding.GetSize())) {
        PlaceBuilding(targetGrid);  // 放置建筑并完成建造
    }
    RemoveHighlight(); // 清除高亮显示
    HideConfirmCancelButtons(); // 隐藏对号和叉号
}
```

