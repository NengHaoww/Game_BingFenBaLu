# 演示 GIF

本目录存放主 `README.md`「演示」一节引用的 GIF，**顺序与文件名与 README 一致**：

| 文件 | 说明 |
| --- | --- |
| `01-start-menu.gif` | 主菜单、注意事项面板与关闭、选择角色 |
| `02-pickup.gif` | 受伤反馈 + 按住 F 拾取道具（松开取消） |
| `03-combat.gif` | 战斗与怪物 AI：巡逻 → 发现 → 追击 → 挥砍 |
| `04-skill-aim.gif` | 技能瞄准（鼠标出现、镜头固定）与释放、冷却 |
| `05-vision-cone.gif` | 45° 怪物视野机制：锥外不可见、进锥显形 |
| `06-clear.gif` | 击败 5 只骷髅 → 终点门解锁 → 通关 |

嵌入方式（主 README 已写好）：

```markdown
### 1. 主菜单、注意事项
![主菜单与注意事项](Docs/Gifs/01-start-menu.gif)

### 2. 受伤反馈、拾取道具（按住 F 读条，松开取消）
![拾取道具](Docs/Gifs/02-pickup.gif)

### 3. 战斗、怪物 AI
![战斗与怪物 AI](Docs/Gifs/03-combat.gif)

### 4. 技能瞄准与释放
![技能瞄准与释放](Docs/Gifs/04-skill-aim.gif)

### 5. 45° 怪物视野机制
![45° 怪物视野机制](Docs/Gifs/05-vision-cone.gif)

### 6. 通关：击败骷髅 → 终点门解锁
![通关](Docs/Gifs/06-clear.gif)
```

## 维护备注

- GIF 建议 960~1280 宽、10~15 fps、单条尽量 < 10 MB（GitHub 网页加载快）。`02-pickup.gif`、`03-combat.gif` 已压到 800w/720w、10~12 fps、约 8~13 MB；如需更小可再降宽或帧率重导。
- 现有 6 条之外的可选片段（未录）：`07-light-dispel.gif`（1 号技能光球驱散迷雾）、`08-pause-menu.gif`（Esc 暂停/继续/返回）、`09-camera-lock.gif`（E 固定镜头 + 瞄准锁镜头）。
