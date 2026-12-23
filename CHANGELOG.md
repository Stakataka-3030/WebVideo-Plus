# WebVideo+ 1.6.0

- 适配 Terre / WebGAL 4.7.1，包含新版富文本解析与对话框导出兼容。
- 4.7.0 的 1.5.x 结束维护，保留 1.5.1 安装器。

适用 Terre / WebGAL 4.7.1 官方 Windows ZIP。

# WebVideo+ 1.5.1

- 修复反复引用同一 Live2D 模型时重复扫描依赖，保留缺失资源的定位和修复提示。

# WebVideo+ 1.5.0

- 手动添加的预制动作和滤镜可从库中删除，不修改已写入剧本的效果。
- 适配 Terre 4.7.0 官方 Windows ZIP 与新版对话框。
- 4.6.7 的 1.4.x 结束维护，保留 1.4.1 安装器。

# WebVideo+ 1.4.1

- 在有损高质量档新增可选 H.265 / HEVC。H.264 仍是默认；无损与传统兼容档保持原编码。
- 修复服务重连后的 H.265 编码器探测；硬件编码不可用时回退至软件 H.265。

# 版本记录

## 待发布音频修复 / 内核 0.6.70

- 修复大量语音、音效和 BGM 混合时，FFmpeg 总命令行超过 Windows 长度限制导致导出失败的问题。
- 视频和纯音轨导出共用有界混合流程，保留音量、声道、循环标签、延迟、淡入淡出与静音区间，全局限幅只在最终混音执行。
- 同时整合此前暂缓的 MyGO 自定义插件参数兼容修复，保留 1500 ms 等设置。

## 1.3.12（2026-11-11）

- 修复 MyGO 插件仅调整动作淡入淡出等兼容参数后无法识别的问题。
- 项目引擎与回退基线统一按补丁结构检查，保留自定义设置。


## 1.3.11（2026-11-10 已发布）

安装器 1.3.11.0，内核 0.6.67，内部标识 0.8.17。相对公开 1.3.9 的改动包括下列通用修复及下方 1.3.10 尚未发布的全部功能；详见[完整发行说明](docs/releases/RELEASE_NOTES_1.3.11.md)与[发布前验收记录](docs/verification/common-port-466-20261110.md)。

- 从 4.6.4 LL 开发分支选择性移植通用修复，不引入 LL 引擎、3D 模型、动作或资源协议。
- ID 补全默认不覆盖已有 ID；多套在场立绘时不猜测对白关联，保留 4.6.6 图片差分支持。角色映射表及别名数据未改；同名说话人仅在候选唯一时补全。
- 导出识别 Opus / Vorbis 循环标签，修正重复片段 PTS；离线预演与渲染保持静音。
- 计时结果优先读取排队时的 sourceHash；共享素材显示库名，错误响应保留允许来源的 CORS 头。
- Terre 便携安装为高级设置中的可选项，默认收起；常规安装和已安装模式保持不变。FFmpeg 更新加入有界重试与恢复。
- 修复 Nest 新工程首次制作配置保存及空备份历史：以父目录 `dirInfo/isDir` 证明缺失，保留权限、畸形响应、文件占位和并发冲突保护。
- 感谢 [NijiharaTsubasa](https://github.com/NijiharaTsubasa) 的 LoveLive 适配及性能排障线索；本线仅吸收通用优化，不引入 LL 引擎。

## 1.3.10（未发布，已纳入 1.3.11）

安装器 1.3.10.0，导出内核 0.6.66。开发阶段回归、旧候选证据与最终发行包验收分开记录，详见[发行说明](docs/releases/RELEASE_NOTES_1.3.10.md)。

- 补齐导出副本中的 Live2D 表情生命周期保护、当前请求等待和真实 20 秒超时，保留失败缓存重选与原生重试。详见[安全说明](docs/LIVE2D-EXPRESSION-SAFETY.md)。
- 导出副本跳过游戏自动快速存档，正常游戏与手动存档保留。详见[自动存档修复](docs/AUTOSAVE-PLANNING.md)。
- 视频、舞台、对话框、音轨和 SRT 五类弹窗打开时仅被动查看现有预览状态，不自动重开预览，也不把默认速度标为实时读取。明确重读或真正提交时仍读取实际设置；需要打开预览前在顶部显示告知。关闭弹窗或切换项目后丢弃旧异步状态，POST 前失效不入队；已经发出的 POST 不承诺取消。
- sceneOnly 在保留前文和目标语句的基础上裁去后文，以合成注释边界结束 planning；保持原恢复、预热、锚点和取整，保守回退条件及 HTML prefetch / 尾部音频限制见[说明](docs/scene-only-tail.md)。
- 感谢 [NijiharaTsubasa](https://github.com/NijiharaTsubasa) 提供 planning 阶段自动存档性能热点的反馈及禁用后加速的验证线索。

## 1.3.9

2026-11-02。安装器 1.3.9.0，导出内核 0.6.65。

- 修复前置场景恢复查询过早超时；成功清理本次诊断和工作缓存，最终失败仅保留文字诊断。
- 重试分次保留恢复脚本与源位置映射，清理失败明确报告。

## 1.3.8

2026-10-30。安装器 1.3.8.0，导出内核 0.6.64。

- 修复已结束姓名动画仍重复触发 DOM 捕获的问题，保留终态和重新变化时的缓存更新。
- 修复低速导出时速度及剩余时间估算不持续更新的问题。

## 1.3.7

- 新增对白 SRT 导出，可选择是否包含说话人。
- 补齐共享资源路径的简洁显示，包括右侧时间线。
- 调整工具菜单，保留两处字幕入口，将 Anogo 导入移至 AI 分组。
- 简化安装页，默认使用内置媒体工具，保留已有外部工具配置。
- 修复较长数据路径下的迁移与回滚处理。

## 1.3.6

- 修复安装缓存路径较长时，组件文件已解压却无法完成校验的问题。
- 修复导出窗口初始化被切换或关闭打断后，可能持续等待设置的问题。

## 1.3.5

- 修复 Terre 启动初期的进程归属确认与首次服务连接恢复。
- 修正背景音乐、音效和配音导出中的变量音量。
- 共享区域未登记文件夹时默认折叠；创建空白项目时默认共用所选引擎素材，可手动取消。
- 内置固定版本的 FFmpeg 和 ffprobe，安装器采用分组压缩。
- 补充依赖许可与对应源码获取说明。

## 1.3.4

2026-10-22。安装器 1.3.4.0，导出内核 0.6.60。

- 新增共享素材可选模块，同页浏览、引用与复制，导出和游戏打包会收集所需依赖。
- 创建游戏可选空白项目，并共享所选引擎自带素材；默认跟随创建流程，手动目录仅覆盖素材来源。
- 整理导出高级设置，新增默认关闭的“精确文本框循环动画”。
- 新增渲染设备选择与诊断，改善模型选项、预览和错误提示。
- 完善共享模块升级选择与安装恢复。

## 1.3.3

2026-10-21。安装器 1.3.3.0，导出内核 0.6.59。

- 回退了一项过严格的稳健性改动。

## 1.3.2

- 完善迁移、卸载、备份恢复和失败回滚的目录归属与事务处理，保留无法安全清理的恢复材料。
- 保存制作标记；完善批量编辑、Anogo 文本及条件语句处理，音乐配置使用并发校验并保留恢复副本。
- 为队列请求与子进程收尾设置期限，AI 批次保存本地检查点；补充中断、重启与取消回归。
- 对白等待按本次舞台/DOM输出与文本显示状态判断；WebView 进程异常时及时结束捕获等待。
- 新建配置的每 worker Cubism 内存默认值为 128 MiB，已有显式设置（包括 0）保留。
- 完善完整安装器构建、材料清单和第三方声明校验。

详细版本范围见 [1.3.2](docs/releases/RELEASE_NOTES_1.3.2.md)。

## 1.3.1

- 修复 [#31](https://github.com/Stakataka-3030/WebVideo-Plus/issues/31)：旧式配音参数之间多个分隔空格不再使导出声音和口型静默丢失。
- 资源路径按浏览器 URL 边界规则处理，在解码前剥离 URL 末尾原始 C0/ASCII 空格；保留内部空格、编码字符及全角空格，不改脚本解析器或对白。
- 缺失配音元数据、无效时长和无音轨资源给出明确错误；Windows 不支持的路径段末尾编码空格不会误配到无空格文件。
- 仅在 WebGAL 4.6.6 对应 1.3.1 修复；**1.1.x / 1.2.x 不回移此修复，#31 在这两个维护系列不予修复**。
- 保留 1.3.0 的 PNG、animation v2、Cubism2 纹理和切段恢复行为。

## 1.3.0

- 修正动态命名动画在规划中的登记，完整重放动画驱动及变更动作的模型历史，保留手动切点和输出帧数
- 修正模型退场年龄及分析完成后的短暂 WebView2 文件锁清理


- 适配官方 WebGAL / Terre 4.6.6 精确引擎与编辑器。
- 兼容模式支持可选 PNG 无损截图，默认 JPEG；最终 H.264 仍为有损。
- 支持 animation v2 关键帧与动画注册接口，保留 v1 时长行为。
- 适配 Live2D 内存预留，并保持 4.6.4 / 4.6.5 / 4.6.6 及 Craft 独立更新渠道。

## 1.2.1

- 修正动态命名动画在规划中的登记，完整重放动画驱动及变更动作的模型历史，保留手动切点和输出帧数
- 修正模型退场年龄及分析完成后的短暂 WebView2 文件锁清理


- WebGAL 4.6.5 最终稳定发行分支；兼容模式新增可选 PNG 无损截图，默认 JPEG 不变
- 截图格式进入保存设置、任务快照、worker 输入、FFmpeg 解码与缓存签名；其他编码档和图层/音轨语义不变
- PNG 截图无损不代表最终 H.264 视频无损；验证结果以本版发行说明为准
- 修正 WebGAL 4.6.5 Cubism2 预加载纹理上传，在导出快照中复用受保护的 flip-Y 上传，不改原项目及现代 Moc3 纹理

以下保留原有候选阶段记录；[正式 1.2.0](https://github.com/Stakataka-3030/WebVideo-Plus/releases/tag/v1.2.0) 已于 2026-10-04 发布。

## 1.2.0 适配候选（未发布）

- 在稳定 1.1.6 基础上整合 Terre / WebGAL 4.6.5 适配，保留 4.6.4 与 MyGO 3.2.1
- 修正跨版本运行时选择、图片差分状态、离线资源队列与预览语言传递
- 验证边界与待验收项见 `WEBGAL_4_6_5_ADAPTATION.md`

## 1.1.6 / 安装器 Win32 版本 1.1.6.0 / 内部版本 0.8.10 / 导出内核 0.6.50

- 手动切点新增现有时间线语句多选和独立 `;CutHere` 注释，两种来源合并到实际语句边界，不增加自动切点；保留旧版数值输入。
- 舞台导出新增默认开启的“包含立绘”，与“包含背景”独立组合；排除输出中的 `changeFigure` 立绘，同时保持模型更新和剧本时序。
- 缓存签名和导出诊断记录新的切点与图层选择，默认请求保持原行为。详见 [1.1.6 发行说明](docs/releases/RELEASE_NOTES_1.1.6.md)。

## 1.1.5 / 安装器 Win32 版本 1.1.5.0 / 内部版本 0.8.9 / 导出内核 0.6.49

- Live2D 分段动作时间轴遵循 WebGAL 同名动作不重播的语义；更换模型身份仍重新起算，并正确处理空动作停止后的保持姿态。
- 高级导出设置新增强制手动切点，支持帧号、秒数及时间码；启用后只使用指定位置，不受自动安全切点或重放成本限制，空列表保持单段。
- 并行数改为限制同时运行的分段任务数；手动切点不会为了凑并行数而添加、移动或删除。
- 更新导出管线修订，避免复用修复前的规划和分片缓存。验证范围及限制见 [1.1.5 发行说明](docs/releases/RELEASE_NOTES_1.1.5.md)。

## 1.1.4 / 安装器 Win32 版本 1.1.4.0 / 内部版本 0.8.8 / 导出内核 0.6.48

- 修复逐字显现时样式字形超出排版框而被裁切的问题，包含跨行斜体文字；双行文字能放入单页图集时使用带留白的独立字形捕获。
- 安装器和 Terre 共用更新提醒设置，可暂停到下一正式版、下一主版本或永久关闭自动提醒；两处均可手动检查。

## 1.1.3 / 安装器 Win32 版本 1.1.3.0 / 内部版本 0.8.7 / 导出内核 0.6.47

- 高级设置新增每进程 Live2D Core 初始内存手动选项（16–1024 MiB）；默认不改变引擎内存行为。
- 时间分析和各并行渲染进程在首次加载模型前应用设置，并保留独立的生效诊断；不支持该接口时给出明确错误。

## 1.1.2 / 安装器 Win32 版本 1.1.2.0 / 内部版本 0.8.6 / 导出内核 0.6.46

- 跟随 Terre 当前自定义或便携用户数据目录查找游戏工程、场景和 MyGO 引擎，不再局限于默认 `.webgal_terre` 位置。
- 自动纠正旧安装遗留的默认游戏目录；同名工程同时存在时优先使用 Terre 当前目录中的版本。
- 入队前的路径查找失败及 MyGO 引擎缺失会写入可通过导出面板打开的服务日志，报错提示也区分项目与场景缺失。

## 1.1.1 / 安装器 Win32 版本 1.1.1.0 / 内部版本 0.8.5 / 导出内核 0.6.45

- 分段优先选择真实对白边界，只在不足时使用安全的背景/场景边界；内部自动继续、等待结束、文本框操作和动画保护区不再作为切点。
- 普通模式避开有状态演出窗口；严格模式还避开其余动画窗口。安全切点不足时降低实际并行数，避免强行切入持续演出。
- 提升导出管线标识，旧任务重试重新规划切段并重新验证已保存片段。

## 1.1.0 / 安装器 Win32 版本 1.1.0.0 / 内部版本 0.8.4 / 导出内核 0.6.44

- 透明舞台与对话框导出新增 MOV（ProRes 4444）和 WebM（VP9 Alpha）显式选择；默认 MOV，界面说明文件体积、剪辑软件兼容性及 WebM 有损压缩的取舍。
- 完整扫描缓存重复引用的模型依赖，模板资源不再二次整目录复制，并改进素材复制与媒体检查的阶段提示。
- 合并后的成片改用快速元数据检查，保留各分段的逐帧检查及透明通道核验，避免收尾时再次遍历整部成片。
- 安装器与 Terre 启动后新增非阻断 GitHub 更新检查；依据正式发行版的 WebGAL 兼容标记选择对应的 WebVideo+，旧引擎优先推荐兼容旧版，检查失败可手动重试，更新只打开发行页。

## 1.0.4 / 安装器 Win32 版本 1.0.4.0 / 内部版本 0.8.3

- 安装器高级设置新增可选的 FFmpeg 目录。可选择同时包含 `ffmpeg.exe`、`ffprobe.exe` 的目录，或含 `bin` 子目录的上一级目录；验证两个程序的版本输出后，使用该目录完成安装并保存在当前 Terre 实例配置中，不修改系统 PATH，也不删除用户所选文件。
- FFmpeg 下载失败时可直接改选本地目录；手动目录无法读取或验证失败时可改用自动检测 / 下载。下载缓存继续保留以供重试，WebView2 的下载授权与检测保持不变。响应式高级设置同步容纳新字段和说明文字。
- 产品版本升至 1.0.4；导出内核保持 0.6.43。详见 [1.0.4 发行说明](docs/releases/RELEASE_NOTES_1.0.4.md)。

## 1.0.3 / 安装器 Win32 版本 1.0.3.0 / 内部版本 0.8.2 / 导出内核 0.6.43

- 外部 WebGAL 运行时只有在导出器所需的预览命令、剧本解析器和舞台探针均已存在时才用于导出；缺少完整探针的工程或 Terre 模板运行时会回退内置 WebGAL 4.6.4。此前仅从内置 bundle 复制了 `core/store` 的第一条赋值，漏掉 `parseScene` 与 `stageManager`，可能在规划阶段等待引擎就绪直至超时。
- 引擎启动超时时，日志现在分别记录解析器、预览命令、舞台和 Pixi 应用的就绪状态，以及运行时来源、回退原因与本地 HTTP 4xx 资源线索。HTTP 4xx 仅供诊断，不直接视为故障原因。
- 多 Worker 前文恢复改用 WebGAL 解析后的有效语句索引，而不是拼接临时剧本的物理换行数；这避免最后一行是多行语句续行时，WebGAL 已完成快进却被导出器误判为未到目标而等待超时。恢复超时会记录当前场景、语句索引和快进状态，并更新流水线修订以避免沿用旧分片缓存。
- 产品版本从 1.0.2 升为 1.0.3，详见 [1.0.3 发行说明](docs/releases/RELEASE_NOTES_1.0.3.md)。

## 1.0.2 / 安装器 Win32 版本 1.0.2.0

- 修复勾选生成式 AI 组件时，Manager 向 Terre 的 `video-export.next-*` 暂存目录复制 `ai-runtime`，遇到过深的 TypeScript 类型声明路径导致安装失败的问题。仅跳过 `dist-types`、`.d.ts` 和 source map 等非运行文件；运行入口与必需 JS 复制失败仍会报错，其他模块继续按原有严格复制逻辑处理。
- 产品版本从 1.0.1 升为 1.0.2；导出内核仍为 0.6.42。详见 [1.0.2 发行说明](docs/releases/RELEASE_NOTES_1.0.2.md)。

## 1.0.1 / 安装器 Win32 版本 1.0.1.0

- 正式产品版本从 1.0.0 更新到 1.0.1；内部开发标识仍为 0.8.1，导出内核仍为 0.6.42。
- 汇总 1.0.0 发布后的 Cubism 3/4 分段恢复、多行对话逐字字幕及安装器错误提示修复，详见 [1.0.1 发行说明](docs/releases/RELEASE_NOTES_1.0.1.md)。
- 多动作组的显式动作在不同 Worker 中使用一致索引；异步启动后的动作队列起点对齐剧本事件时间。恢复时若启动调用返回假值，但目标动作确已入队，仍按队列状态完成时间对齐。
- Haru 多动作场景的单/双进程切点逐帧对照，以及一个 Cubism 4 模型的待机、眨眼、非循环动作场景验证通过；该验证不覆盖所有模型与特殊配置。

## 1.0.0 / 安装器内部版本 1.0.0.0

### 内部版本 0.8.1 / 导出内核 0.6.42

- 多行普通对话改用同一张原位文字截图参与逐字合成，避免 `-concat` 刷新时第二行跨文字图集分页的字符单独上下跳动。单行对话与 intro 动画继续使用文字图集。
- 完成 Cubism 3/4（`.model3.json` 共用 Cubism4 runtime）的分段恢复审计，并补齐此前只覆盖 breath 的主要时间轴缺口。Planning 的 Live2D lifetime 现在除 `motionEvents` 外还记录 `expressionEvents`、`blinkEvents` 与 `focusEvents` 的绝对事件时刻；motion / expression / blink / focus 更新仍不会错误地重启模型 lifetime。
- Cubism 3/4 显式 motion 与自动 Idle 现在按绝对模型时间恢复。导出器读取运行时 motion 元数据，重建当前 group/index，并直接 rebase CubismMotionQueueEntry 的秒制 start/fade/end 时钟；循环 motion 使用当前周期内的 modulo phase，且在 `loopFadeIn=false` 时保留原始 fade 年龄，避免恢复后一帧又跳回循环起点或重新淡入。
- 非循环 Cubism 3/4 motion 已经结束且模型没有 Idle 时，不再因 prefix restore 把旧动作从头重播。恢复器会用原生 Cubism4 queue 在参数层执行一次终态求值并保存参数，然后清空队列；不会增加整段 GPU replay。
- Cubism 3/4 自动眨眼不再依赖各 Worker 新实例自己的 `Math.random()` 与局部计时器。导出时按模型 lifetime / 最近一次 blink 配置事件建立确定性的绝对 blink 时间线，并继续沿用模型自己的 interval/random/closing/closed/opening 参数。这样不同 Worker 在同一绝对时刻得到相同眨眼相位；代价是导出中的随机眨眼序列现在是确定性的，未承诺与一次实时游玩的随机抽样完全相同。
- Cubism 3/4 expression queue 会按最近一次 expression 事件的绝对时间 rebase fade 时钟，避免 prefix restore 把长驻表情重新当作刚开始淡入。非常规超长 expression 交叉淡化的“前一个表情”历史，以及 physics / pose / focus 的积分状态仍继续使用现有 3 秒 bounded warmup 收敛，不恢复 whole-lifetime replay；严格切片模式的硬保护语义保持不变。
- Live2D per-part 诊断扩展为同时记录 Cubism 3/4 motion seek、expression seek、绝对 breath、确定性 blink 与 focus controller 状态；Cubism2 原有 motion / natural-age 恢复路径保持不变。
- 构建期生命周期回归新增 Cubism 3/4 queue 秒制 rebase、loop phase、deterministic blink、expression/blink/focus epoch metadata 与 renderer hook 检查。pipeline revision 更新为 `cubism34-seam-wrapped-dialogue-0.8.1`，旧分片缓存自动失效。

### 内部版本 0.8.0 / 导出内核 0.6.41

- 修复 GPU DOM 文字图集里的逐字字幕位置：移动字符到图集时保留原始小数像素相位，贴回原画面时只平移整数部分，避免两行不同基线的小数被重复量化而呈现相反方向的细小错位。
- 更新导出缓存修订，旧任务重试会重新规划和渲染，避免沿用带偏移的缓存片段。产品版本与安装器文件版本仍保持 1.0.0。


### 内部版本 0.7.52 / 导出内核 0.6.40

- 补齐 0.7.51 分层导出模块化改动的第二处安装阶段门控列表，确保实际 staging 不会尝试读取不存在的 `features/modules/layerExport.js`。
- 更新分层导出回归断言：顶栏三个分层入口现在必须由 `layerExport` 控制，同时校验“导入与导出”菜单存在对应模块门控，避免以后再次退回到 `exporter`。
- 本次不修改分层导出运行实现与导出内核，仅完成安装器模块化接线的构建闭环。

### 内部版本 0.7.51 / 导出内核 0.6.40

- 将“分层导出”补入安装器模块目录，新增独立可选模块 `layerExport`，界面显示为“分层导出（舞台/对话框/音轨）”。
- `layerExport` 依赖“导出视频”模块；安装器会自动补齐并灰选其依赖，不复制第二套导出实现，继续复用现有导出面板、`LayerExport.cs` 与导出内核。
- WebVideo+ 顶栏和导入与导出菜单改为仅在安装 `layerExport` 时显示“导出舞台 / 导出对话框 / 仅音轨”；普通“导出视频”仍由 `exporter` 单独控制。
- 升级旧安装时，如果原先已安装“导出视频”，会自动补入 `layerExport`，避免升级后原本可见的分层导出入口突然消失。
- 安装阶段把 `layerExport` 作为功能门控模块处理，不要求不存在的独立前端 JS 文件；后端实现继续随导出内核提供。

### 内部版本 0.7.50 / 导出内核 0.6.40

- 完成 1.0.0 发布收尾：正式构建的 `product.json` 标记为 stable，不再沿用 experimental 状态。
- 正式构建写入包内 `version.json` 时移除 `productInternalVersion`；只有显式 `-InternalBuild` / `-InternalVersion` 构建才携带内部版本与 internal channel 元数据。
- WebVideoPlus.Manager.exe 与 WebVideo+-Setup-*.exe 统一嵌入 `WebVideo+_icon.ico`，使管理器、安装器及由其派生的 Windows 图标显示一致。
- README、BUILDING、许可说明与发布入口同步到 1.0.0 / 内部 0.7.50 / 导出内核 0.6.40，并新增 1.0.0 发行说明。
- 修复 README 中两处误写成字面量 `\n` 的换行，清理发布页展示瑕疵。

### 内部版本 0.7.49 / 导出内核 0.6.40

- 修复 Cubism2 分片恢复的时钟错位：先推进本帧离线时钟再 rebase motion，并按实际帧执行的整数毫秒计算 motion 起点和当前相位。
- 对齐 Cubism2 自带呼吸的模型年龄，覆盖迟上场、没有显式 motion 或标准 idle 的人物，不为静止人物强行启动动作。
- 非循环 motion 已结束且无 idle 时，通过原生队列和独立参数代理重建结束后的保存参数，不重新播放该动作；只计算动作参数，不增加整段 GPU 画面 replay，保留现有3秒物理预热和并行切段。
- 增加 naturalAgeAligned / completed-motion 诊断，并使旧分片缓存失效。


### 内部版本 0.7.48 / 导出内核 0.6.39

- 修复 0.7.45 安装器 stdout/stderr 管道收尾补丁在旧 .NET Framework C# 编译器上的构建失败。此前使用 `var outputClosed=...,errorClosed=...` 在一个隐式类型局部变量声明中包含两个声明符，会触发 `CS0819: 隐式类型的局部变量不能有多个声明符`。
- 将两个 `ManualResetEventSlim` 局部变量拆成独立声明，运行时语义不变；stdout/stderr EOF 的 1 秒有界等待和取消异步读取逻辑继续保留。
- 回归测试新增 C# 5 兼容断言，明确禁止恢复该多声明符 `var` 写法。本次仅修安装器构建，导出内核保持 `0.6.39`，0.7.47 Live2D 诊断与 3 秒 bounded physics warmup 不变。

### 内部版本 0.7.47 / 导出内核 0.6.39

- 根据 0.6.37 用户成片重新定位 Live2D 接缝。用户报告约 7:50 的跳变对应实际分段边界 `28430 / 60 = 473.833s`（7:53.833）：前一分片在 28430 结束，后一分片从 28430 开始，而两条 Live2D lifetime 均从 24781 帧持续跨过该切点；切点本身没有 Live2D state-change，下一次状态变化要到 28579 帧。确认剩余跳变来自同一模型在新 worker 的历史状态恢复，而非脚本主动换动作。
- Cubism2 2.1 `PhysicsHair` 是显式历史积分系统：保存粒子位置、速度、加速度、上一帧位置及上一更新时间；新实例第一次 update 只初始化时间并返回。其积分还会把小于 33ms 的步长抬到 33ms，因此 60fps 下仅 1 秒 warmup 不能保证持续 motion 驱动的物理状态已经收敛到前一 worker 的轨道。
- Live2D physics bounded warmup 从 1 秒恢复为 3 秒，但继续保持 0.7.34 之后的关键性能优化：不恢复从模型出生点全量 replay，也不重新引入逐帧全舞台 Live2D 扫描。按本次 8 worker / 1270.5 秒成片的实际切段估算，隐藏 replay 由约 10.4 秒增加到约 21.9 秒，且分布在并行 worker 中，远小于旧 whole-lifetime replay 的成本。
- 新增 per-part Live2D 恢复诊断：记录每个 Live2D child 的 runtime 类型、motion seek 的 group/index/offset/rebaseMode、Cubism2 physics hair 数量以及 blink 当前状态；同时记录 `firstSimulationFrame` 与实际 warmupFrames。最终 sidecar JSON 的 `renderParts[].live2dDiagnostics` 会保留这些信息，后续若仍有 seam 可以直接确认是 motion rebase、physics 还是 blink。
- pipeline revision 更新为 `layer-alpha-live2d-physics-0.7.47`，旧分片缓存自动失效。同步修正 BUILDING.md 中此前落后的内部版本标记。

### 内部版本 0.7.46 / 导出内核 0.6.38

- WebVideo+ 页“导入与导出”分组补齐 **导出舞台 / 导出对话框 / 仅音轨** 三个入口，与 Terre 导出页顶部入口复用同一个 `webvideo:open-export` 事件和 `exportKind` 参数，不复制导出实现。
- 分层导出的高级设置按模式重新裁剪：仅音轨隐藏视频 GPU/Alpha/Live2D/Pixi 切段项；对话框保留文字过渡与 GPU 偏好，但隐藏舞台专用切段项；舞台保留 Live2D/Pixi 切段项。舞台含背景重新显示导出质量选择；透明舞台/对话框固定 ProRes 4444。
- 透明模式新增“透明 Alpha 捕获”：默认 **GPU RGBA（推荐）**，兼容模式保留原逐帧浏览器 PNG 截图。设置写入统一导出设置并在后端校验。
- 透明舞台快路径直接从 Pixi/WebGL framebuffer 通过 WebView2 SharedBuffer 读取 RGBA，再送入 ProRes 4444；不再每帧做 `Page.captureScreenshot → PNG → image2pipe`。
- 透明对话框复用现有 GPU DOM overlay：仅当 DOM/有限动画/视频画面实际变化时更新截图纹理，每帧则临时只渲染 DOM overlay 后直接 SharedBuffer 读取 RGBA。为避免舞台缩放污染，overlay 在读回帧内临时脱离 stage 以 1:1 渲染，再恢复原索引。
- WebGL context 使用 premultiplied alpha 时，SharedBuffer RGBA 在送入 ProRes 前按查表方式反预乘，避免透明边缘发黑；若 WebGL context 无 Alpha 或 DOM-only GPU 渲染接口不可用，会自动回退逐帧截图兼容路径。
- pipeline revision 更新为 `layer-alpha-fast-0.7.46`，避免旧透明分片缓存跨新 Alpha 捕获路径复用。

### 内部版本 0.7.45 / 导出内核 0.6.37

- 修复安装完成并勾选“启动 Terre”后，Terre 已经正常打开但安装器仍长期停留在忙碌状态的问题。安装器会异步重定向 Manager 的 stdout/stderr；Manager 的 `launch` 只负责启动长期运行的 Terre 后立即退出，但旧进程包装器在确认 Manager 退出后又调用无超时的 `WaitForExit()` 等待异步管道 EOF。若 Terre 或其启动链继承了这些管道句柄，EOF 要等 Terre 关闭才会出现，因此安装器看起来像“卡死”。
- 安装器现在仍严格等待直接子进程退出并保留退出码、安装日志与 `[FORCE_AVAILABLE]` 错误捕获，但 stdout/stderr 的退出后收尾各最多等待 1 秒；若长寿命后代仍持有管道，就取消对应异步读取，不再让安装器无限等待。
- 新增安装器回归断言，要求异步 stdout/stderr 收尾有明确上限，并禁止恢复退出后的无界 `WaitForExit()`。

### 内部版本 0.7.44 / 导出内核 0.6.37

- 修复 GPU DOM 逐字文字 atlas 在完整 DOM 刷新时偶发“单字先完整闪现 1 帧、随后消失并重新淡入”的问题。atlas 捕获此前为了抓取完整字形会临时给字符节点设置 `animation:none!important`；捕获结束移除该规则后，浏览器会重建 WebGAL 的逐字 CSS Animation，新动画又已经错过本帧固定时钟的 pause/seek，因此下一输出帧会从动画起点重新开始。
- atlas 捕获现在只临时强制 `opacity:1!important`，不再修改任何 `animation-*` 属性；仍然可以缓存完整字形，同时保持原 CSS Animation 对象与时间轴连续。新增生命周期回归断言，禁止 atlas 路径重新引入 `animation:none`。
- pipeline revision 更新为 `text-atlas-animation-preserve-0.7.44`，旧规划与分片缓存自动失效。


### 内部版本 0.7.43 / 导出内核 0.6.36

- “导入与导出”新增三个独立入口：**导出舞台**、**导出对话框**、**仅音轨**，继续复用现有导出任务、故事范围、精确选区、进度与缓存机制。
- 导出舞台只保留 WebGAL 舞台。可关闭背景；关闭时仅在临时导出快照中把 `changeBg` 的背景资源改为内置透明像素，原命令参数和时序保留，用户工程不被修改。含背景继续走现有 GPU Raw；透明舞台输出带 Alpha 的 ProRes 4444 MOV。
- 导出对话框复用现有 DOM 捕获链路，隐藏 Pixi 舞台与效果背景，只保留 WebGAL 实际渲染的对话框、角色名、文字、富文本及其他 DOM UI，并输出带 Alpha 的 ProRes 4444 MOV。
- 仅音轨直接复用 WebGAL workload 生成的 BGM、语音、音效与视频原声时间线，输出 48 kHz PCM WAV；服务端强制绕过 WebVideo+ 的导出音乐、BGM 替换与字幕后处理。
- 新增分层导出回归检查；透明视频路径兼容当前 .NET Framework 旧 C# 编译器。同步修正既有严格 Live2D `segment-smoke` 的过期测试夹具，只补上当前切段器读取的 `live2dLifetimes`，不改变运行时切段算法。
- 保留 0.7.42 新增的 Cubism2 queue timing runtime probe；pipeline revision 更新为 `cubism2-queue-probe-layer-export-0.7.43`，避免旧规划/分片缓存跨导出模式复用。

### 内部版本 0.7.42 / 导出内核 0.6.35

- 根据最新接缝录屏继续定位 Cubism2 motion 相位恢复。约 8.67 秒处右侧 Live2D 在相邻两帧间发生约 35px 的人物轮廓横向位移，左侧人物和舞台背景没有同幅度位移，确认仍是单个模型内部 motion 状态跳变，不是 NVENC 关键帧、整张舞台 transform 或单纯眨眼。
- 修复 0.7.32–0.7.39 queue timing 字段探测的根本兼容漏洞。WebGAL 使用的 pixi-live2d-display-webgal 会在 `patch-motion.ts` 中包装 `Live2DMotion.prototype.updateParam`；因此运行时 `motion.updateParam.toString()` 只看得到 wrapper 对 `originalUpdateParam.call(...)` 与 `entry.isFinished()` 的调用，无法再看见 Cubism2 core 内部被混淆的 start / fade-in start / end 私有字段。旧源码解析路径在这类真实运行时会返回 null，导致已经计算出的 seek offset 无法真正写入 queue。
- 新增真实 queue entry 动态探测 fallback：启动目标 motion 后先记录 entry 中初始为负数的数值字段，让当前 core 的 `updateParam` 初始化一次，再观察哪些字段被写成当前 core 时间以及 motion 结束时间。两个被初始化为当前时间的字段作为 start/fade-in start，一并回拨到目标 offset；非循环 motion 同时回拨探测到的 end 字段。随后再执行一次 updateParam，使第一张正式捕获帧前模型参数已经处于目标相位。
- 公开 setter 路径与旧源码解析路径仍优先保留；只有两者都不可用时才使用 runtime probe。诊断 `__webVideoIdleSeekLast.rebaseMode` 会记录 `public/source/probe`，以后可以直接确认实际命中了哪条兼容路径。
- Cubism2 motion 元数据同时优先读取 `motion.isLoop()`（若该 core 暴露），再回退到 duration / loopDuration 语义，避免某些变体对循环 motion 的 duration 表现不同。
- 回归新增与上游 `patch-motion.ts` 同形的 wrapper 测试，明确要求源码解析失败时 runtime probe 仍能把模拟 queue 的 5000ms 起点回拨到 3750ms，并把结束时间同步到 6750ms。pipeline revision 更新为 `cubism2-queue-probe-0.7.42`，旧分片缓存自动失效。

### 内部版本 0.7.41 / 导出内核 0.6.34

- 修复 0.7.40 生命周期构建兼容修复后遗留的回归测试误报。旧断言把 shutdown 清理实现写死为 `CleanupServiceFiles(...);await CleanupStaleServiceFiles(...)`，而 0.7.40 为兼容 C# 5 已将 finally 中的 await 改为同步等待，因此即使实际仍按“删除 owned discovery → stale sweep”顺序执行也会错误触发 `Export lifecycle regression checks failed`。
- 回归测试现在限定在 `finally` 区域内按源码位置验证两步清理的先后关系，不再依赖具体的 await / 同步等待语法。运行时 lifecycle、Cubism2 0.7.39 motion seek 与导出内核均不变，因此 kernel 保持 `0.6.34`。

### 内部版本 0.7.40 / 导出内核 0.6.34

- 修复 0.7.38 Terre PID handoff 生命周期补丁在旧 .NET Framework C# 编译器上的构建失败。项目仍使用 `Framework64/v4.0.30319/csc.exe`；该编译器对应的 C# 语言级别不允许在 `finally` 块中直接使用 `await`，因此新增的 stale service sweep 会导致 Native component build 失败。
- 生命周期 `finally` 中的最终 stale sweep 改为同步等待既有异步清理任务，并保持 best-effort 异常隔离；正常主循环和服务重启路径仍继续异步 `await`，运行语义不变。
- 本次仅为编译器兼容修复，导出内核保持 `0.6.34`，Live2D/Cubism2 0.7.39 接缝修复不变。

### 内部版本 0.7.39 / 导出内核 0.6.34

- 根据多 Worker 成片逐帧复核继续修复 Cubism2 接缝跳变。用户录屏在接缝前后连续两帧中出现人物眼睛、头部与躯干同时换姿态，确认不是普通眨眼，而是后一个 Worker 恢复后当前 Live2D motion 相位与前一 Worker 不一致。
- 修复 0.7.31–0.7.35 deterministic idle 方案的两个缺口：此前 hook 只接管“以后发生的 `startRandomMotion()`”，但 prefix restore 创建 Cubism2 模型时 WebGAL 已经先启动当前 motion；另外只要脚本出现过显式 `-motion`，整个 lifetime 会被排除在 seek 之外。因此恢复段仍可能从 motion 第 0ms 开始。
- Planning 现在在每个真实 `live2dLifetime` 内记录 `motionEvents`，包含显式 motion 的绝对开始时间、group、index 与优先级；motion 变化继续不会重建模型 lifetime。
- Cubism2 hook 改为异步绑定，并在模型首次绑定/恢复完成的当下立即解析绝对状态：若显式 motion 仍在播放，直接 seek 到该 motion 的正确毫秒偏移；若显式 motion 已结束，则从其结束时刻开始计算确定性的 auto-idle 序列；空 motion 事件则把该时刻视作新的 auto-idle 起点。循环 motion 按周期取模。
- seek 会先清掉 prefix restore 已经启动但相位错误的 queue motion，再启动目标 group/index，并复用既有 MotionQueueEnt start/fade/end 时间回拨，使第一张正式帧前就落到正确相位；不再等待“下一次随机 idle”才纠正。资源加载后的重新绑定同样会 await 完成后再允许该帧进入捕获。
- motion 时长元数据由原先仅缓存 idle 扩展为按 group 的 per-model Promise Map；正常连续帧仍不扫描舞台，1 秒 bounded warmup 与 0.7.35 的性能优化保持不变。
- lifecycle 回归新增显式 motion epoch、motion 切换不重启 lifetime、恢复时立即 seek、异步绑定必须在帧捕获前完成等检查。pipeline revision 更新为 `cubism2-motion-seek-0.7.39`，旧分片缓存自动失效。

### 内部版本 0.7.38 / 导出内核 0.6.33

- 修复 MyGO 等 Terre 分发版重启后前端提示“无法连接本地导出服务”的生命周期问题。用户诊断包显示 lifecycle 与 QueueService 均能正常启动，但最初 `Process.Start()` 返回的 Terre PID 会在几十秒内退出并把监听端口交棒给另一个长期进程；旧逻辑使用 `while (Commands.Alive(backendPid))`，因此错误地把 launcher PID 退出当成 Terre 已关闭，并在 `finally` 中主动杀掉 Video+ service。
- lifecycle 现在在已记录 backend PID 消失时先重新读取 `/assets/video-export-instance.json` 校验当前 `instanceId`，再通过实际 Terre 端口的 LISTENING PID 接管新后端。PID handoff 最多允许 8 秒窗口，成功时记录 `backend-adopted`；只有实例身份和监听进程都无法恢复时才认为 Terre 真正退出。
- attach/reuse 同样不再把历史 `backendPid` 死亡本身视为 takeover 依据，避免新旧 launcher 交接窗口把仍健康的 Terre 实例误停。
- 修复 service discovery 清理的 PID 层级错误。`Commands.Start()` 返回的是 `process-guard.exe` PID，而 `video-export-service.json / service-state.json` 记录的是真正 QueueService PID；旧 `CleanupOwned` 因两者不相等会留下死亡端口。现在强制清理优先按唯一 `serviceId` 所有权删除，并在 guard 结束后再次执行健康性 stale sweep。
- `lifecycle.json` 新增 `serviceGuardPid`，同时保留 discovery 中的实际 `servicePid/serviceId`，以后日志可直接区分 guard 与 QueueService 本体。
- 新增 lifecycle 回归断言，禁止恢复为“原始 backend PID 一死就结束”的实现，并要求 PID 接管、serviceId 清理和 stale sweep 均存在。

### 内部版本 0.7.36 / 导出内核 0.6.32

- 修复导出任务“本阶段已用”计时被后端状态写入/轮询返回节奏阻塞的问题。任务状态仍由 `/api/jobs` 提供可信的阶段、帧数、百分比与 ETA；纯计时显示改为以前一次服务端 `stageElapsedSeconds` 为基准，由导出面板自己的 500 ms 时钟独立外推。即使某一轮规划、编码或状态请求暂时没有返回，秒数仍会持续刷新，不会伪造业务进度。

### 内部版本 0.7.35 / 导出内核 0.6.32

- 继续收敛 0.7.31 Cubism2 deterministic idle 的运行时成本。每个模型的 idle motion 时长/循环元数据现在只构建一次并缓存为 Promise，首次加载使用并行 `Promise.all`；后续每次自动 idle 切换直接复用缓存，不再重新遍历整个 idle 定义表并逐个 await。
- 与 0.7.34 的关键性能修复配套：Live2D 舞台扫描已从每帧热路径移除，额外 3 秒 warmup 已撤回。pipeline revision 更新为 `live2d-bind-on-load-0.7.35`。

### 内部版本 0.7.34 / 导出内核 0.6.31

- 修复 0.7.29–0.7.32 Live2D 接缝方案带来的明显性能回退。此前 `bindLive2DDeterminism()` 被放进每帧热路径，即使模型已经通过 WeakSet 完成绑定，仍会每帧重新枚举舞台对象并遍历 Live2D children；长片与多人物场景会持续损失渲染吞吐。
- Live2D hook 发现现在只在两个时机运行：每个 Worker 的首个恢复帧一次，以及包含资源加载事件（如 `changeFigure`）完成并等待资产就绪后一次。普通连续帧不再扫描整个舞台；Cubism4 breathe 与 Cubism2 deterministic idle 的已绑定 hook 仍逐帧正常工作。
- 撤回额外的 3 秒 Live2D physics warmup，恢复到原有 1 秒 replay warmup。Cubism2 接缝的核心修复依靠 idle motion 相位直接定位，不需要用额外 2 秒逐帧渲染换连续性；因此每个非首段不再额外多跑约 `2 × fps` 个隐藏帧。
- 回归新增热路径禁止逐帧 Live2D 全舞台扫描、仅首帧/加载后重新绑定，以及 1 秒 warmup 成本检查。pipeline revision 更新为 `live2d-bind-on-load-0.7.34`。

### 内部版本 0.7.33 / 导出内核 0.6.30

- 修复 0.7.32 新增 Cubism2 motion queue 回归测试的 Node VM 跨 realm 断言问题。浏览器脚本在 `vm.createContext` 中返回的普通对象具有 VM realm 原型，而 `node:assert/strict` 下的 `deepEqual` 实际按 deep-strict 语义比较原型，因此即使 `{start:'a',fade:'b',end:'c'}` 字段完全正确也会误判失败并触发 `Export lifecycle regression checks failed`。
- 回归改为逐字段比较 `start/fade/end`，继续验证混淆字段推断结果，同时不再依赖跨 realm 对象原型一致性。运行时导出逻辑与导出内核不变，因此 kernel 继续保持 `0.6.30`。

### 内部版本 0.7.32 / 导出内核 0.6.30

- 完成 0.7.31 Cubism2 idle seek 的运行时兼容补丁。Cubism2 C++ API 文档虽然提供 `MotionQueueEnt.setStartTimeMSec/setFadeInStartTimeMSec/setEndTimeMSec`，常见 Web 版 core 会把这些 setter 与内部字段混淆，不能假设方法名仍存在。
- 导出器现在从当前 motion 的可见 `updateParam` JavaScript 函数体中按访问顺序动态识别 queue entry 上三个初始为负数的时间字段（start / fade-in start / end），再写入连续播放应有的绝对时间；因此不需要写死 `_$z2`、`_$bs`、`_$Do` 等某一版 core 的私有混淆名。
- 若某个 core 恰好仍保留公开 setter，则继续优先使用公开 API；无法识别时间字段时才退回 `setOffsetMSec`（若存在），否则保持原引擎行为，不因兼容探测失败终止导出。
- 回归新增混淆字段动态识别与 queue entry 时间回拨测试。pipeline revision 更新为 `cubism2-idle-seek-0.7.32`。

### 内部版本 0.7.31 / 导出内核 0.6.29

- 根据用户素材确认接缝人物主要为 Cubism2 后补充真正对应的连续性修复。Cubism2 的内建 `PARAM_BREATH` 本身按绝对 `now` 计算，因此 0.7.29/0.7.30 的 Cubism4 breathe 相位校正不会作用于 Cubism2；Cubism2 更可能出现的是自动 `idle` motion 在新 Worker 重建模型后重新随机选择并从第 0ms 开始，视觉上表现为“随机呼吸/身体轻微起伏”在切段处跳一下。
- 对没有显式 `-motion` 命令的 Cubism2 lifetime 启用模型局部确定性 idle 时间线。序列仍会在多个 idle motion 之间变化，不会固定成同一个姿势；选择仅由 target、lifetime 起点、模型来源和 idle 序号确定，因此所有 Worker 对同一个模型年龄得到同一条随机序列。
- 新 Worker 不再为了得到正确 idle 姿态回放模型全部历史。导出器会读取已加载 Cubism2 motion 的 `getDurationMSec()/getLoopDurationMSec()`，用模型年龄快速算出当前应播放的 idle 及其毫秒偏移；一小时模型通常只需几百次纯数值迭代。若 motion 是循环动作，则直接按循环周期取模。
- 启动目标 idle 后优先通过 Cubism2 `MotionQueueEnt.setStartTimeMSec/setFadeInStartTimeMSec/setEndTimeMSec` 把 motion queue 的动作相位、淡入相位和结束时间一起回拨到连续播放应处的位置；运行时缺少这些公开方法时退回 `AMotion.setOffsetMSec`，而不是硬失败。
- 为避免改变用户显式动作语义，只要某个 lifetime 出现过 `-motion`，该 lifetime 就不使用合成的 auto-idle 时间线，继续走原引擎动作恢复/有限 warmup。Cubism4 的绝对 model-age breathe 修复与 3 秒 physics warmup继续保留。
- 回归新增确定性 idle schedule、循环 idle 取模、显式 motion 自动退出、纯 auto-idle lifetime 识别，以及 Cubism2 motion queue 相位重定位检查。pipeline revision 更新为 `cubism2-idle-seek-0.7.31`。

### 内部版本 0.7.30 / 导出内核 0.6.28

- 对 0.7.29 的 Live2D 接缝修复做提交后校正。Cubism4 breath wrapper 现在允许在调用原始 `updateParameters(core, dt)` 前把 `_currentTime` 暂时设为 `modelAge - dt`，而不把该预补偿值截到 0；原函数加回本帧 `dt` 后恰好落在当前 `modelAge`，因此人物刚出现的第一个 tick 也不会比连续播放提前一帧呼吸相位。
- Live2D lifetime 的 physics warmup 判定统一使用半开区间 `[start, end)`：人物恰好在切点被移除时，后一个分段不再无意义地增加 3 秒 physics warmup。
- 修复新增回归断言所在 block 漏声明 `segmentSource` 的测试夹具错误，并新增 breathe 预补偿精确落点检查。
- pipeline revision 更新为 `live2d-seam-continuity-0.7.30`，最终版本为内部 0.7.30 / 导出内核 0.6.28。

### 内部版本 0.7.29 / 导出内核 0.6.27

- 修复多 Worker 切段处 Live2D/WMDL 人物呼吸相位出现轻微跳变的问题。此前 Cubism4 的 `CubismBreath` 使用模型实例内部 `_currentTime += dt` 累积相位；后续 Worker 通过 prefix restore 重建模型后，该内部时间从 0 重新开始，因此即使画面脚本状态相同，接缝前后的 `PARAM_BREATH` 也可能处于不同相位。
- Planning 现在记录真正的 `live2dLifetimes`：只有人物首次创建、资源/位置/bounds 身份变化或人物移除才开始/结束一个 lifetime；`motion`、`expression`、`blink`、`focus` 等参数更新不再被误当成模型重新出生。
- 导出渲染器只对 Cubism4 的 breath 累积器做局部注入：每帧按 `modelAge = 当前模拟时间 - lifetime.startMs` 校正 `_currentTime`，随后仍调用原始 `updateParameters`。呼吸仍按原周期连续变化，不会固定姿势，也不改变显式 motion/expression；Cubism2 原本已按绝对 `now` 计算自然呼吸，因此不额外改写。
- 普通模式不再把整个 Live2D lifetime 作为 replay window。切点处若人物仍存活，只固定回放最近 3 秒用于 Live2D physics/pose 等真正带历史的状态收敛；人物持续一小时也不会因此强制从人物出现处重放。严格切片模式仍会把活动中的 Live2D lifetime 作为硬保护区，保持其“正确性优先、允许降并行”的原语义。
- 保留现有全局确定性随机机制，本版不重写随机 idle / blink 的语义，避免为了修呼吸接缝而改变模型自身的随机动作分布。后续若仍观察到随机 idle/眨眼在接缝处换轨，可在独立补丁中按模型局部状态处理。
- 生命周期回归新增：长驻 Live2D 不再产生全寿命 replay、motion 切换不重启 lifetime、lifetime 结束点采用半开区间、渲染器必须按绝对模型年龄校正 Cubism4 breathe、SegmentPlan 必须使用有界 Live2D physics warmup。pipeline revision 更新为 `live2d-seam-continuity-0.7.29`，旧分片缓存自动失效。

### 内部版本 0.7.28 / 导出内核 0.6.26

- 修复 0.7.27 新增的生命周期回归测试夹具。`verify-export-lifecycle.mjs` 通过 `vm.createContext` 加载浏览器渲染脚本，但测试上下文此前只注入 `console`；新增的 bounded dialogue wait 用例首次真正执行 `queueMicrotask(check)`，因此在 Node VM 中会触发 `ReferenceError: queueMicrotask is not defined`，导致构建阶段误报 `Export lifecycle regression checks failed`。
- 测试 VM 现在显式注入 Node 的 `queueMicrotask`、`setTimeout` 与 `clearTimeout`。这只修复测试环境与浏览器环境的 API 差异，不改变 0.6.26 导出内核逻辑。

### 内部版本 0.7.27 / 导出内核 0.6.26

- 给普通 `say` 的 DOM 同步增加 2.5 秒真实墙钟上限，但不改变正常情况下的严格判定。绝大多数对白仍要求 target stage、TextBox mutation 与字符 DOM 数量全部满足后立即继续。
- 只有严格等待超时且 **stage 的 `currentDialogKey/showText` 已确认仍是当前目标对白，同时本轮确实观察到 TextBox mutation** 时，才允许把 `span[id]` / 逻辑字符计数不一致视为 DOM 形态差异并降级继续。这覆盖零宽空格、富文本、emoji/组合字符和自定义主题可能造成的节点计数差异，而不会掩盖真正的对白状态错位。
- 如果等待超时后 stage key/text 仍不匹配，则继续抛出硬错误；不会为了兼容特殊字符而放松真正的状态一致性检查。
- 超时/降级诊断现在记录 target/stage/DOM 文本摘要、字符数、`span[id]` / `.Textelement_start` 数量、mutation serial，以及前三者的 Unicode code point 序列。U+200B 等不可见字符可以直接从诊断中识别。
- bounded wait 使用 Playwright clock embedder 的真实 wall-clock timer，不受导出虚拟时间冻结影响；GPU DOM 结果的 `dialogueWaitDiagnostics` 会保留降级记录。
- pipeline revision 更新为 `dialogue-wait-bounded-0.7.27`，旧分片缓存自动失效。

### 内部版本 0.7.26 / 导出内核 0.6.25

- 根据 0.6.24 用户实测继续修复多 Worker prefix restore。新日志已经明确证明失败不再是 Promise 卡死，而是部分接缝在 `sync-scene` 已完成后，连续 5 秒仍无法满足 `__exportDialogueDomReady(true)`；失败稳定发生在第 3、4、6、7 段，说明 `span[id]` 数量 / TextBox DOM 形态不能作为 worker 恢复正确性的硬前置条件。
- prefix restore 现在只对稳定 TextBox DOM 做 750ms 的短暂机会性等待；超时仅记录诊断，不再终止 worker。随后仍通过强制 `textSettle` 同步 WebGAL TextBox 与 GPU DOM 状态，再继续 warmup。普通播放中的 `say` 仍保留严格的 DOM mutation 等待，不降低逐帧对白同步要求。
- 新增 `__exportDialogueDomSnapshot()`，记录 stage/target 是否匹配、TextBox 是否存在、`span[id]` 与 `.Textelement_start` 数量、目标字符数、mutation serial 及 strict/stable ready 状态；每个非首段写入 `restore-dialogue.json`，以后可以直接解释不同主题/富文本/隐藏文本框为何未满足旧判定。
- 保留 0.6.24 的终止失败 fail-fast：分段重试后仍失败会立即取消兄弟 worker，不再浪费整轮渲染时间。
- pipeline revision 更新为 `prefix-dialogue-softwait-0.7.26`，旧分片缓存自动失效。

### 内部版本 0.7.25 / 导出内核 0.6.24

- 安装器在安装、更新与卸载流程结束后主动清理当前 payload ZIP 和解包目录，并带短暂重试；修复安装器临时 payload 未正确删除的问题。该版本未修改导出内核。

### 内部版本 0.7.24 / 导出内核 0.6.24

- 修复多 Worker 接缝恢复中的确定性页面脚本超时。prefix `sync-scene` 完成后，如果 WebGAL 的 stage `currentDialogKey/showText` 与 TextBox 字符节点已经完整匹配，恢复流程现在允许直接接受这个稳定 DOM，不再强制要求 `__exportBeginDialogueTransition()` 之后必须额外观察到一次新的 MutationObserver 事件。
- 普通播放中的 `say` 同步仍保持严格模式：`__exportWaitDialogueDom()` 仍要求新的 TextBox mutation，避免旧对白 DOM 被误认为新对白；只有 worker prefix restore 使用 stable-state 兜底。
- prefix restore 不再在一个可能永久 pending 的 `__exportWaitDialogueDom()` Promise 上等待 5 秒，而改为宿主轮询 `__exportDialogueDomReady(true)`。即使后续仍遇到异常，也能明确区分“DOM 状态未就绪”和“页面脚本本身卡死”。
- `BrowserHost.Eval` 的超时信息新增超时时间与被执行脚本的截断预览；`Wait` 的单次 CDP evaluate 最多等待 5 秒，避免一个状态检查反过来突破外层 wait 的总超时。
- 原生进程 stdout/stderr 显式使用无 BOM UTF-8，修复 `页面脚本超时` 等中文异常在 runner.log 中被错误解码成乱码。
- 任一分段在自动重试一次后仍失败时，现在立即取消同批其余 worker，并保留首个终止异常；不再让已经注定失败的任务继续把健康分段全部渲染完。
- pipeline revision 更新为 `prefix-dialogue-stable-0.7.24`，旧分片缓存自动失效。

### 内部版本 0.7.23 / 导出内核 0.6.23

- 修复 `VideoWorkflow.Segments()` 遗留的 `warmup > selected * 0.60` 原始 replay 上限。0.7.17 已将正式 Planner 的 replay 成本改为 `warmupFrames × 0.35` 并允许最多 150% 的加权成本，但外层故事范围/选区裁剪仍按原始 warmup 的 60% 再次降 Worker，导致同一份计划在 `SegmentPlan` 已成功选择 8 段后又被错误压到 3 段。
- 故事范围层现在复用 `SegmentPlan.ReplayPenaltyWeight` 与 `SegmentPlan.MaxWeightedReplayOverheadRatio`，因此完整故事与选区使用同一套 replay 成本模型。完整故事不会再被旧 raw 60% 阈值覆盖；很短选区如果为了恢复前置状态产生的加权 warmup 仍超过 150%，仍会以 `range-replay-overhead` 安全降并行。
- `segmentDiagnostics` 与 scope attempt 新增/补齐 `rawReplayRatio`、`weightedReplayFrames`、`weightedReplayRatio`、`replayCostWeight`、`maxWeightedReplayOverheadRatio`、`maxWeightedReplayFrames`，以后可以直接区分“原始回放很多但便宜”和“加权回放成本确实过高”。
- `segment-smoke` 新增外层 `VideoWorkflow.Segments()` 回归：15 分钟持续 Live2D phase 的 8 Worker 用例原始 replay 明确超过 60%，但加权 replay 仍低于 150%，必须保持 8 Worker，防止旧阈值再次回归。
- pipeline revision 更新为 `weighted-range-replay-cap-0.7.23`。

### 内部版本 0.7.22 / 导出内核 0.6.22

- 修复硬件编码器探测与运行时回退造成的整轮重跑。实测 0.6.21 在 RTX 4060 + Intel 核显机器上自动选择了 QSV；8 个 Worker 中部分 QSV 会话初始化失败，但 JobRunner 使用 `Task.WhenAll` 等待其余 Worker 全部结束后才看到异常，约 450 秒后才切到 CPU x264，从而把已经完成的一整轮渲染全部作废。
- 推荐编码器的轻量能力探测从 64×64 @ 30fps 改为 640×360 @ 30fps。极小尺寸本身可能不被某些硬件 H.264 编码路径接受，不能代表目标 720p/1080p/4K 是否可用；NVENC → AMF → QSV 的优先级保持不变，因此 NVIDIA 机器不会再因为异常小的探测尺寸轻易误落到 QSV。
- 单路任务预检现在使用与正式 GPU Raw 更接近的 `RGBA → vflip/scale → NV12` 过滤链，并连续编码 3 帧，而不是只验证一个已是 NV12 的 lavfi 黑帧。
- 分段完成、已知 `effectiveWorkers` 后新增并发硬件编码预检：按目标分辨率、帧率、画质档同时启动与实际 Worker 数相同的短编码会话。若 QSV/NVENC/AMF 在该并发度下无法全部初始化，会在正式渲染前直接回退 CPU x264，并复用已经完成的 planning，而不是几分钟后才重跑。
- 运行时仍保留硬件编码回退作为第二道保险，但改为 fail-fast：任一 Worker 报 `[ENCODER_UNAVAILABLE]` 或硬件兼容错误时，立即取消同批其余 Worker 的子进程；不再等待成功的长分段全部跑完才触发回退。
- 导出状态新增 `encoder-preflight` 阶段与 `encoderPreflightWorkers`，可直接看到实际检查了多少路并发硬件编码。pipeline revision 更新为 `encoder-preflight-failfast-0.7.22`。


### 内部版本 0.7.21 / 导出内核 0.6.21

- 根据 0.6.20 实测继续处理长故事末段性能与全屏文字（`intro`）层级错误。0.6.20 已将最后一段的 DOM 截图从 5358 张降到 1494 张，其中 1288 次走 base-only；但该段仍有约 101 秒 `Page.captureScreenshot`、39 秒 PNG 解码/纹理上传，持续 intro 淡入区间仍会掉到约 8 fps。
- 新诊断明确最后的持续动画全部来自全屏文字的 CSS opacity 淡入：`lastAnimation.className=_fadeIn_...`、`properties=["opacity"]`，共 6257 个 animation sample。WebGAL/MyGO 的 `introContainer` 本身位于 z-index 11，而普通文本框位于 z-index 6；Video+ 旧 DOM 合成却固定把 generic base texture 放在文本框下面，因此全屏文字出现时缓存的对话框仍被画在最上层。
- 对只含 opacity 动画的 `intro` 行启用现有文字 atlas 快路径：将每一行静态字形只捕获一次，逐帧直接读取浏览器计算后的 opacity 并在 Pixi sprite 上更新 alpha。这样 fadeIn 不再每一帧触发 `Page.captureScreenshot`；slide/typing/pixelate/reveal 等含 transform/filter/clip/尺寸变化的 intro 动画仍保留原捕获路径。
- 新增独立 `introTextContainer`。intro 活动时 generic base（包含 intro 背景）按真实 DOM 层级放到普通 textbox 上方，intro 文字 atlas 再放在 base 上方；intro 结束后恢复正常的 base → textbox 顺序。默认黑色全屏文字因此会真正遮住旧对话框，半透明背景也按捕获到的 alpha 正常覆盖。
- base DOM 截图会排除已经进入 intro atlas 的文字，避免同一行同时烘焙在 base texture 和 atlas 中。intro atlas 的 opacity 不受普通对白 `textSettled` 强制 1 的逻辑影响。
- 诊断新增 `handledIntroOpacitySamples`、`introActiveFrames`、`introAtlasEntries`。预期同一 15 分钟样例的最后 Worker 中 `baseOnlyRefreshes` 将从约 1288 显著下降，而这些 intro opacity sample 转入 atlas 逐帧 alpha 更新。
- pipeline revision 更新为 `intro-overlay-atlas-0.7.21`。


### 内部版本 0.7.20 / 导出内核 0.6.20

- 针对长故事末段持续 DOM animation 将导出拖到约 2–4 fps 的情况，拆分 GPU DOM 刷新范围。此前任意有限 DOM 动画只要发生一帧变化，就会固定串行截取 base、textbox、final text 和 text atlas（通常 4 张完整 PNG），再全部解码上传到 Pixi；实测样例最后一段 1337 次刷新产生 5358 张 DOM 截图，单次刷新约四张。
- 新增 `__gpuDomCapturePlan`。持续动画如果目标与 TextBox 无祖先/后代关系，且元素为 absolute/fixed 或动画属性仅属于 opacity/transform/filter/background/color/shadow 等局部绘制属性，则判定为 `base` 刷新；TextBox 内部、TextBox 祖先、可能影响布局的动画仍保持 `full`，不牺牲画面一致性。
- 新增 `__gpuDomOverlayUpdateBase`：base-only 动画帧只截取一张透明 base PNG，并只替换 Pixi 的 base texture；已有 textbox、final text、atlas、逐字 opacity mask 全部复用。普通对白 mutation、结构变化和无法证明局部安全的动画继续走原四层完整刷新。
- 视频元素同样按与 TextBox 的关系决定 base/full；初始帧仍强制 full，因此 base-only 路径不会在 overlay 尚未建立时工作。若运行时发现 base overlay 未初始化，会回退完整刷新。
- 结果与进度诊断新增 `domFullRefreshCount`、`domBaseOnlyRefreshCount`、最后一次 `domCapturePlan`；JS stats 新增 base/full animation/video sample 与 refresh 计数及最后触发元素/属性，方便继续定位剩余的持续动画热点。
- 这项优化不会让 CDP `Page.captureScreenshot` 本身变成 60 fps：OBS/WGC 是直接抓 Windows/DXGI 合成表面，不经过“PNG 编码 → base64 IPC → Image.decode → 再上传 GPU”的往返。本版先把常见持续动画从每帧约 4 次截图降到 1 次；要接近 OBS 级吞吐仍需要后续改为 compositor/surface capture 或把可识别动画完全搬到 Pixi/GPU 侧。
- pipeline revision 更新为 `layered-dom-refresh-0.7.20`。


### 内部版本 0.7.19 / 导出内核 0.6.19

- 修复导出刚进入渲染阶段时“预计剩余几万分钟，随后快速下降”的假 ETA。旧公式直接用 `renderStart.Elapsed × (remaining / completed)`，把浏览器启动、页面导航、状态恢复以及 Live2D phase warmup 的前置耗时全部摊到最开始的极少数输出帧上；第一批帧越少，外推结果越夸张。
- 新增独立的 `RenderEtaEstimator`。ETA 不再从渲染阶段开始时刻做全程平均，而是从“第一次真正产生输出帧”后才开始采样，并使用最近约 12 秒的实际输出吞吐估算剩余时间；启动/预热期间保持未知，不再显示荒谬的超大数值。
- 为避免一两帧或瞬时抖动就产生 ETA，至少需要约 4 秒采样窗口，并要求窗口内累计输出达到 `max(2 秒额定帧数, 总帧数的 0.25%)`。满足条件前界面显示“正在估算剩余时间”。
- 吞吐率使用指数平滑（65% 历史 + 35% 当前窗口），多 Worker 陆续结束 warmup、开始输出时 ETA 会逐步收敛，而不是每秒大幅跳动。进入混音/合并阶段会清空渲染 ETA，避免旧剩余时间残留。
- 状态诊断新增 `etaFps` 和 `etaSampleSeconds`；回归 smoke 覆盖“启动 120 秒后才出现第一帧也不得立即外推出巨大 ETA”“获得稳定吞吐样本后应给出合理 ETA”“无输出进度时不得估算”。
- pipeline revision 更新为 `stable-render-eta-0.7.19`。


### 内部版本 0.7.18 / 导出内核 0.6.18

- 修复 0.7.17 之后长故事仍可能提示“安全切点不足”并停在 4 Worker 的另一层限制。旧 Planner 虽然只允许语义安全切点，但候选集合几乎只来自 source-event 时间；如果大量 `-next` / `-notend` / 连续对白使 source event 落在上一条 say 的 hard no-cut 窗口内，就会把这些事件全部判为 unsafe，即使几百毫秒后已经存在完全安全的 perform 结束边界。
- 安全候选现在增加真实运行时控制边界（`__settleNonHold`、`__nativeNext`、`__singleLineEnd`、`__finishVideo` 等）以及 hard no-cut / 单行提示窗口的结束帧。仍然绝不在保护窗口内部切片；新增的是“保护结束后的第一处确定安全边界”，不是重新允许任意中点帧。
- 分段选择从逐段贪心改为全局动态规划。旧算法可能前几段各自选了局部最优切点，却把后续剩余区间逼到没有候选，然后直接把整个目标 Worker 数判为失败；新算法会一次联合选择全部 `N-1` 个切点，保证最小段长和最后一段可行，再在可行方案中综合 workload 平衡、Live2D replay 成本和切点类型评分。
- 普通模式仍优先避开 Live2D soft window；只有完全找不到无 soft-cut 的全局方案时才允许使用 soft boundary。对白 source boundary 仍具有最高偏好，其次是其它 source event、运行时 control boundary，最后才是保护窗口结束边界。
- diagnostics 新增 `plannerMode=global-safe-dp`、`controlCutCount`、`protectedBoundaryCutCount`、`candidatePoolCount`，每次尝试记录 `safeCandidateCount`、`softCandidateCount`、`usedSoftCuts` 和最终 `cuts`。因此以后“安全切点不足”只应表示在 hard no-cut 规则下确实无法凑出请求段数，而不再是候选采样或贪心路径造成的假不足。
- 新增 15 分钟密集保护窗口回归：7 个理想 source event 全部故意落在 say hard no-cut 内，旧算法没有可用 source cut；新算法必须使用这些窗口结束后的安全边界保持 8 Worker。0.7.16 的 Live2D phase-origin replay、0.7.14 的真实 Pixi warmup render 和 0.7.17 的加权 replay cap 均保持不变。
- pipeline revision 更新为 `global-safe-cut-dp-0.7.18`。


### 内部版本 0.7.17 / 导出内核 0.6.17

- 修正 0.7.16 完整 Live2D phase replay 带来的长故事并行度回退。此前 replay 安全阈值直接按“预热帧总数”限制为成片帧数的 150%；若一个 Live2D phase 从故事开头持续到结尾，均匀切成 N 段时累计 warmup 约为 `(N-1)/2` 个完整故事长度，因此该硬阈值在数学上会把这类工程固定压到最多约 4 段。
- replay/warmup 帧与正式输出帧成本并不等价：0.7.14 起 warmup 只推进逻辑并真实 render Pixi stage，不做 DOM capture、GPU readback、宿主拷贝、编码和写盘。Planner 原本在候选打分里已经使用 `ReplayPenaltyWeight = 0.35` 表示这种成本差异，但最终 hard cap 却仍按原始帧数计算；现在 hard cap 也统一使用同一 0.35 权重。
- 150% 阈值现在解释为“加权 replay 成本上限”。持续单一 Live2D phase、8 个均匀 Worker 的原始 warmup 约为成片 350%，加权后约 122.5%，因此在语义安全切点足够时可以保留 8 段；更极端的 Worker 数仍会因加权 replay 成本过高而自动降低。
- 只调整性能启发式，不改变 0.7.16 的正确性链路：切点仍回到当前 Live2D phase 起点，GPU Raw + DOM 模式仍逐帧真实 render warmup，严格模式 hard no-cut、对白 hard no-cut 和语义切点规则均保持。
- segment diagnostics 的每次尝试新增 `rawReplayRatio`、`weightedReplayFrames`、`weightedReplayRatio`、`maxWeightedReplayFrames`，顶层记录 `replayCostWeight` 与 `maxWeightedReplayOverheadRatio`，方便判断实际降并行究竟是安全切点不足还是加权 replay 成本过高。
- 新增 15 分钟持续 Live2D phase 的 8 Worker 原生 smoke；该用例的原始 warmup 明确超过旧 150% 帧数阈值，但新加权模型必须保留 8 段。pipeline revision 更新为 `weighted-replay-overhead-0.7.17`。


### 内部版本 0.7.16 / 导出内核 0.6.16

- 在 0.7.14 已修复“warmup 逻辑推进但 Live2D/Pixi 未实际 render”的基础上，恢复 0.7.5 的 Live2D / WMDL phase-origin replay，但不恢复 0.7.12 的额外 1 秒前置回放。
- 普通模式会持续跟踪每个 Live2D/WMDL 目标当前 phase：模型建立、模型替换、显式 `motion` 或 `animationFlag` 变化会开启新的 phase。若 Worker 切点位于该 phase 内，`replayFrame` 回退到这个 phase 的真实起点，再由 0.7.14 的 `__webviewWarmupStep` 对每个预热帧真实 render Pixi stage。这样无论动作在切点前已经运行 68 帧还是更久，都按完整相位重放到切点，而不是只从固定 1 秒 warmup 后开始。
- 相邻 motion phase 不会无条件串回更早历史：phase 1 的结束点等于 phase 2 的起点，现有 ReplayAnchor 的严格重叠判断会在 phase 2 起点停止。因此切点位于第二个 motion 时只从第二个 motion 起点重放。
- 严格切片模式继续保留：同样的 phase window 在严格模式下标记为 hard no-cut；安全切点不足时降低 Worker，不进行跨阶段切片。
- 保留 0.7.14 的 `warmupStageRenders` 诊断。正常跨 Live2D phase 的第二 Worker 应同时看到 `replayKinds` 含 `changeFigure-phase`，且 `warmupStageRenders == warmupFrames`（GPU Raw + DOM 合成开启时）。
- 新增原生 segment smoke 与 JS 回归：覆盖持续 Live2D phase replay、多个 motion phase 只回到当前 phase 起点、短片并行不被无关 hard no-cut 过度压缩，以及严格模式退回安全单段。
- pipeline revision 更新为 `live2d-phase-render-replay-0.7.16`，旧规划与分片缓存自动失效。


### 内部版本 0.7.15 / 导出内核 0.6.15

- 修复 Terre 在系统浏览器原本未运行时拉起 Chrome 等默认浏览器后，关闭 Terre 会把整个浏览器一并结束的问题。根因是 Terre 生命周期此前复用了导出 Worker 的 `process-guard`，从而让 Terre 后端及它新启动的浏览器继承了 `KILL_ON_JOB_CLOSE` Job Object；生命周期结束时浏览器也会被 Windows 一起回收。
- Terre 生命周期现在直接启动原生 lifecycle，不再进入导出 Worker 的 kill-on-close Job Object；导出 Worker 自身仍继续使用 `process-guard`，其 Chromium/WebView2 子进程隔离与异常清理行为不变。
- 为保留异常退出清理，lifecycle 继续监视 `wrapperPid`；若 Terre 启动器异常消失，会主动结束生命周期。同时停止 Terre 后端时不再使用 `taskkill /T` 递归杀整个子进程树，只终止 Terre 后端根进程，避免误伤已经被用户用于其他页面的外部浏览器。
- 新增静态回归检查，确保 Terre launcher 不再接入 `process-guard`、wrapper 失联仍能触发收尾，并禁止生命周期恢复 `/T /F` 的递归进程树终止。


### 内部版本 0.7.14 / 导出内核 0.6.14

- 根据 0.6.13 实测重新定位多 Worker 接缝处的 Live2D/WMDL 动作重置。该样例第二段从 frame 342 输出、从 frame 274 预热，replayKinds 只有 say，已确认 0.7.13 不再发生 `changeFigure-phase` 回放；但成片 frame 342 仍直接回到模型初始动作并重新播放，因此上一轮 phase replay 不是根因。
- 根因在 GPU Raw + DOM 合成的 warmup：`__stepExportFrame` 在 `__gpuDomState` 存在时会跳过 `app.render()`，而分片预热此前只调用 `__webviewStep`。于是逻辑时钟虽然从 replayFrame 推进到了 startFrame，Live2D/WMDL 的 Pixi 模型却没有经历对应的逐帧 render/update；新 Worker 第一张真正输出的帧才开始渲染模型，视觉上就表现为“切点回原始姿态，然后动作重新播放”。
- 新增 `__webviewWarmupStep`：在正常逻辑步进后强制执行一次 Pixi stage render。GPU Raw 在 DOM 合成开启时，所有 replay/warmup 帧改用该路径；这些帧仍不截图、不编码、不上传 DOM，只用于让 Live2D/WMDL、physics 与 Pixi 运行时真正推进到切点状态。
- `gpuRawDom=false` 时保持原路径，避免重复 render。结果侧车新增 `warmupStageRenders`，可直接确认本次 Worker 预热实际执行了多少次舞台渲染。
- 新增静态回归，禁止再次出现“warmup 只推进逻辑时钟但不 render Pixi stage”的状态。pipeline revision 更新为 `render-live2d-warmup-0.7.14`，旧分片缓存自动失效。


### 内部版本 0.7.13 / 导出内核 0.6.13

- 回退 0.7.5 引入、0.7.12 又继续强化的 Live2D / WMDL `phase replay`。实测表明接缝处的动作重置不是 fading 窗口不足，而是“从最近一次 motion phase 起点重新真实重放”本身会让部分模型在新 Worker 中回到原始姿态再开始动作。
- 普通模式恢复到 0.7.1 / 0.7.2 的策略：Worker 使用 WebGAL fast-preview / stage state 恢复当前立绘与 motion 配置，只保留局部 replay warmup 和状态变化后的 soft-cut 避让；不再为持续 Live2D 生成 `changeFigure-phase` replay window，也不会把 `replayFrame` 拉回 motion 起点。
- 保留 0.7.5 之后与本问题无关的改进：语义 source-event 切点、对白动画 hard no-cut、DOM/文字接缝修复、worker 诊断等均不回退。
- “严格切片模式”继续保留，但只在用户显式开启时跟踪 Live2D phase，并将其作为 hard no-cut；普通模式完全不使用 phase replay。
- 新增回归检查，明确默认模式不得生成 `changeFigure-phase` replay window，语义分段 smoke 也要求非严格模式不得回退到故事起点。
- pipeline revision 更新为 `revert-live2d-phase-replay-0.7.13`，旧规划与分片缓存自动失效。


### 内部版本 0.7.12 / 导出内核 0.6.12

- 修复多 Worker 接缝处 Live2D / WMDL motion 切换可能出现的动作重置：每个 Live2D phase 现在记录独立的 `replayStartMs`，默认在 phase 起点前额外真实预热 1 秒，再执行 motion / animationFlag 状态切换。这样不会把相邻 phase 无限制串成整段历史重放，同时给 motion fading 与 physics 留出前态稳定时间。
- 分段器将 Live2D phase 从普通重放窗口的传递闭包中单独处理：当前 phase 仍会从自己的 replay anchor 重放，但不会因为 anchor 落入上一个 phase 而递归回退到更早的 motion 起点。旧规划没有 `replayStartMs` 时继续按 phase 起点处理。
- 导出高级设置新增“严格切片模式（优先保证复杂演出连续性）”，默认关闭。开启后持续 Live2D / WMDL phase 作为 hard no-cut，状态变化后的 soft window 也按硬保护处理；安全切点不足时自动降低实际 Worker 数，不用错误接缝换并行度。
- sidecar / segment diagnostics 新增 `strictSegmentCuts` 与 `livePhasePrerollMs`，Worker 降级原因可显示“严格模式下持续 Live2D / WMDL”。CLI 同步支持 `--strict-segment-cuts true|false`。
- 新增回归检查，覆盖 phase pre-roll、motion 切换后的 1 秒前态重放、严格模式 hard no-cut、前后端默认值与高级设置入口。
- pipeline revision 更新为 `live2d-phase-preroll-strict-cuts-0.7.12`，旧规划与分片缓存自动失效。



### 内部版本 0.7.11 / 导出内核 0.6.11

- 将 0.7.8 引入的 `-notend -next → … → wait` 视觉收尾改为用户可选兼容行为，而不是强制改写自定义引擎时序。导出高级设置新增“平滑自定义引擎 -notend 连续对白过渡（推荐）”，**默认勾选**。
- 开启时保持现有 Video+ 兼容策略：对明确的 `say -notend -next` 链补足最低文字淡入收尾，并同步抬高链尾普通 wait 的规划时长；关闭时不应用该 visual floor，严格采用当前引擎提供的原始 `-notend` / wait 时序。
- 该选项后端默认同样为开启，因此旧配置文件没有此字段时会自动沿用推荐行为；用户显式取消后则保存并尊重关闭状态。CLI 同步增加 `--notend-visual-tail=true|false`。
- 导出 sidecar 顶层新增 `notendVisualTail`，可直接确认本次任务是否启用了这一兼容策略；原有 `timelineDiagnostics.visualNotendWaitFloors` 继续记录实际应用到的链路。关闭时不会生成新的 visual-floor 记录。
- 新增回归检查，覆盖后端默认开启、前端默认勾选、高级设置入口以及 planner 仅在选项未关闭时才应用视觉下限。
- 同步当前源码版本标识到 0.7.11 / 0.6.11；此前并行修复已将主分支版本推进至 0.7.10 / 0.6.10，本次不回退版本号。pipeline revision 更新为 `notend-visual-option-0.7.11`。



### 内部版本 0.7.10 / 导出内核 0.6.10

- 进一步收紧重启接管时的并发边界：`lifecycle.lock` 现在由当前 lifecycle 在整个存活期持续持有文件句柄，并禁止其他进程删除该锁；不再是“写完 PID 就立即关闭句柄”的松散标记。
- 新启动实例通过 `FileMode.CreateNew` 原子取得所有权；如果两个启动请求同时等待同一个旧实例退出，只有一个能够获得锁，另一个会重新读取新的 owner 并进入健康复用/等待流程，避免 TOCTOU 下误删刚创建的新锁并启动两个 lifecycle。
- 锁持有覆盖 backend/service 的完整生命周期；退出时先完成服务与 backend 清理，再释放并删除仅属于当前 PID 的锁文件。增加相应静态回归检查。



### 内部版本 0.7.9 / 导出内核 0.6.9

- 修复关闭 Terre 后立即重新打开时偶发的导出服务失联。新的启动器不再只凭 `lifecycle.lock` 中的旧 PID 判断“已有实例可复用”，而会同时验证 Terre 实例标识与本地导出服务 `/health`，并进行短暂稳定性确认；旧实例已经进入退出阶段时会等待其完成清理，再由新实例接管。
- 对仍存活但长时间不健康的旧 lifecycle 增加受控接管：先写入 stop 控制并等待旧 owner 退出，确认旧锁已释放后才启动新 backend/service，避免两个 lifecycle 同时争用同一 Terre 与 discovery 文件。
- `video-export-service.json` 与 `service-state.json` 现在携带 service PID 和唯一 `serviceId`。服务正常退出以及 lifecycle 强制终止服务时，只清理由该服务自己拥有的 discovery/state，避免残留旧随机端口/token，也避免误删已经启动的新服务。
- 新 lifecycle 获得锁后会清理确认已失效的旧 service discovery；导出前端把底层网络异常从裸 `Failed to fetch` 转换为明确的“无法连接本地导出服务”诊断，并指向 lifecycle/service 错误日志。
- 增加生命周期静态回归检查，防止重新引入“PID 存活即直接 return”的旧路径，以及无所有权信息的 service discovery。




### 内部版本 0.7.8 / 导出内核 0.6.8

- 修正 `-notend -next` 后接普通 `wait` 时的视觉收尾。0.6.7 已经消除了错误的 stale continuation，但实测仍可见前一句最后几个字尚在淡入时，下一句就立即替换。侧车显示该类短句的 say 自身在约 568ms 结束，而下一句恰好同一时刻开始，因此这是剩余的视觉时序问题，不再是异常 settle。
- 仅对“`say -notend -next`，中间可穿过若干 `-next` 非对白指令，最终落到一个普通 wait”这一明确链路增加 Video+ 视觉下限。下限使用该 say 原 nominal duration 加上 WebGAL 当前 `textAnimationDuration / 2`；对应 wait 的实际规划 duration 同步提升到至少同一值。这样最后字符能完成主要淡入，又不会给所有 `-notend` 统一增加额外停顿。
- 如果原 wait 本身已经更长，则完全保留原值；如果 `-next` 链中间出现另一条 say，则不会把上一句的视觉下限错误传递过去。
- 最终 sidecar 的 `timelineDiagnostics` 新增 `visualNotendWaitFloors`，记录原 say 时长、视觉下限和对应 wait 行号，便于继续核对特殊脚本。
- 新增回归测试，覆盖与本次实测一致的“say -notend -next → changeFigure -next → wait”链，以及“中间出现新 say 时不得继承旧 visual floor”的反例。
- pipeline revision 更新为 `notend-visual-floor-0.7.8`，旧规划与分片缓存全部失效。



### 内部版本 0.7.7 / 导出内核 0.6.7

- 根据 0.6.6 实测侧车再次定位首个短句跳变：`blockedPrematureAutoNext=0` 证明 0.7.6 的 autoplay guard 没有命中；真正把该句提前结束的是 `5234ms` 的 `settle-nonhold`。对应 say 的 nominal duration 约 1221ms，但实际只运行约 68ms。这个时间差与 WebGAL `PerformController.goNextWhenOver` 在遇到 `blockingNext` 时每 100ms 重试完全吻合。
- 根因是 Video+ Planner 为了防止自动播放跳过普通 `wait`，曾把普通 wait 同时强制改成 `blockingAuto=true` 和 `blockingNext=true`。在“前一句 `-notend -next` 与普通 wait 同一 forward”时，前一句结束后会因为这个人工 `blockingNext` 留下一个 100ms 的内部 continue 重试；wait 自己先结束并进入下一句后，这个旧重试才触发，于是 `continueSentence()` 把已经开始的新 say 结算掉。现在普通 wait **只额外阻塞 autoplay，不再人工阻塞 next**；`-nobreak` 仍完全使用 WebGAL 原生 blockingNext 语义。
- 保留 0.7.6 的 autoplay 防御检查，但它不再被当成本问题主修复。
- 多 Worker 策略进一步放宽：最小分段时长从 5s 降到 2.5s，累计 replay 预热阈值从成片时长的 60% 放宽到 150%。正确性相关 hard no-cut、语义 source-event 切点和 Live2D phase replay 不变；本次只减少性能启发式导致的过度降级。
- 新增与实测短片相近的分段 smoke：约 11.4 秒、持续 Live2D、请求 8 Worker 时应能保留至少 3 个实际 Worker（若语义切点允许），而不是被固定 5 秒阈值压到 2。
- 新增静态回归，明确禁止 Planner 再把普通 wait 改成 blockingNext。pipeline revision 更新为 `wait-stale-continue-0.7.7`，旧规划与分片缓存全部失效。



### 内部版本 0.7.6 / 导出内核 0.6.6

- 根据 0.6.5 实测侧车重新定位“是歌词吗？！”仍然瞬间完成的问题：GPU 文字合成本身已经记录到逐帧 opacity，但该句在约 4 个输出帧后就被引擎 settle，说明剩余问题不在 DOM 捕获，而在自动推进时序。Planner 现在在 WebGAL autoplay 调用 next 时再次检查当前 perform 的 `blockingAuto`；只要当前对白仍阻塞自动播放，就拒绝这次过早 next，不记录控制事件，也不允许它提前结算当前 say。最终 renderer 对回放的 `__nativeNext` 同样执行该保护，避免旧规划中的过早 auto-next 再次打断当前对白。
- 时间线侧车新增 `blockedPrematureAutoNext`、原始 control events 和每条 say 的 nominal duration / start / stop 摘要。若仍存在异常，可以直接区分“自然结束”“被 next 提前结束”与“后续 source event 提前执行”，不再靠成片反推。
- 修复 0.6.5 多 Worker 安全切点判定的 1 帧取整偏差。source event 切点使用首个可执行帧（ceil），但 replay/no-cut 窗口起点此前使用 floor，导致本应恰好位于 say 开始边界的合法切点被误判成已经进入 say 区间。replay window 起点现在与实际首个渲染帧统一使用 ceil。
- 新增与该实测形状一致的原生分段回归：带小数毫秒起点的 say no-cut 窗口不再吞掉同一语句的合法 source-event 边界。14.58 秒一类短片仍受 5 秒最小分段长度限制，因此最多会选择 2 Worker；本次修复针对的是错误回退到 1 Worker，而不是强行把极短片切成 8 段。
- pipeline revision 更新为 `auto-next-cut-rounding-0.7.6`，旧规划和分片缓存全部失效。



### 内部版本 0.7.5 / 导出内核 0.6.5

- 根据同一实测样例重新定位 0.7.3 / 0.7.4 未命中的两处问题，不再继续围绕 `textSettle` 猜测。逐字显示异常的直接风险点在最终 GPU DOM 合成：say 状态提交后 React TextBox 可能尚未把新的逐字节点挂到 DOM，而宿主已经开始本帧捕获；等到下一次 DOM 刷新时，文字动画可能已接近或到达终态。最终渲染现在在每次 say 周围显式跟踪 `#textBoxMain` 真实 DOM mutation，并在新的文字节点数量与当前 stage `showText/currentDialogKey` 对齐后，才继续建立文字 atlas / opacity 动画基线。
- Worker 接缝不再允许落在任意按时长均分得到的帧。分段候选只来自真实 WebGAL source-event 时间点，并优先选择对白边界；活动中的 say perform 作为 hard no-cut 区间，避免在逐字显示过程中切段。原来的工作量均衡仍参与这些合法候选之间的选择。
- Live2D / WMDL 不重新回到“整个在场生命周期禁止切段”的 0.7.0 策略，而改为 **phase replay**：允许切段，但如果切点处仍有持续模型，Worker 的 replay anchor 会回退到该模型最近一次建立 / 重新 motion 的时刻，再真实重放到输出切点。这样保留多 Worker 的可能性，同时避免仅靠 prefix stage-state 重建导致 motion / physics 从相位 0 重新开始、在接缝处出现明显姿势跳变。
- prefix fast-preview 恢复同样改为等待实际 TextBox DOM mutation，而不是只等待 scene pointer 或一个已有的 `span[id]`；恢复出的旧对白在 DOM 确认完成后才强制 settle。
- 诊断侧车新增每个分段的起止帧、replayFrame、segmentRanges，以及 GPU 文字合成的简化 opacity transition 记录。若仍有项目差异，可以直接判断是切点、重放还是文字合成阶段，而不再只凭成片猜测。
- 新增无需 WebView2 的原生分段 smoke：验证两 Worker 不会选择任意中点帧，并验证持续 Live2D 的 replayFrame 会回到 phase origin。GitHub 托管 Windows 环境无法稳定启动 WebView2 页面，因此 CI 不再把该环境当作视觉 E2E 结论。
- pipeline revision 更新为 `dialogue-dom-seams-0.7.5`，旧规划和分片缓存全部失效。



### 内部版本 0.7.4 / 导出内核 0.6.4

- 修正 0.7.3 的 `textSettle` 修复层级：不再只让 WebVideo+ 自己的 GPU DOM listener 忽略过期事件，而是在 `WebGAL.events.textSettle.emit` 源头做 owner 校验。旧 say perform 的 settle 若已经不是当前活动对白，会直接被拦截，因此 WebGAL 原生 TextBox listener 也不会再把新对白瞬间切成 settled 状态。
- Worker prefix 恢复不再只等待 scene pointer / fast-preview 状态结束；若当前舞台存在对白，会继续等待实际 `#textBoxMain` 文字 DOM 挂载完成，再执行一次强制 settle。这样 prefix 恢复出的旧对白不会在新 Worker 接缝处重新播放文字动画。
- GPU DOM 仍在 prefix 恢复前安装；强制 prefix settle 会同时到达 WebGAL TextBox 与 GPU DOM 状态。warmup 中真正新开始的对白不使用 force，仍按正常动画播放。
- 导出任务卡新增“内核 x.y.z”显示，方便实测时直接确认当前任务实际运行的导出内核，避免源码已拉取但安装/挂载仍指向旧内核时难以判断。
- 新增回归：使用伪 WebGAL event 验证 stale settle 不会送达任何 listener、当前 owner 正常送达、prefix force 可绕过 owner；同时检查 prefix settle 必须晚于实际文字 DOM ready。旧缓存通过 `text-settle-source-0.7.4` 自动失效。



### 内部版本 0.7.3 / 导出内核 0.6.3

- 修复 `-notend -next` / `wait` 链后旧对白的 `textSettle` 仍可能在新对白已经开始后触发的问题。导出器现在给每个 say perform 分配独立 ownership token；旧对白结束时只有 token 仍属于当前活动对白才允许把文字标记为 settled，避免上一句把下一句瞬间全部显示。
- 修复多 Worker 接缝处当前对白重新播放文字动画的问题。GPU DOM 文字状态现在在 prefix fast-preview 恢复之前就建立监听；prefix 恢复完成后只对恢复出的当前对白执行一次显式 settle。若新的对白是在 warmup 期间真正开始，仍会按正常文字动画继续，不会被前缀恢复强制完成。
- 新增回归检查，覆盖“旧 dialogue key 不能 settle 新 dialogue key”、显式 prefix settle 仍可生效，以及 GPU DOM 初始化必须早于 prefix restore。旧 0.7.2 规划/分片缓存通过新的 pipeline revision 自动失效。



### 内部版本 0.7.2 / 导出内核 0.6.2

- 高级设置新增“允许装饰性 Pixi 跨段”，默认关闭。开启后仅对白名单内的 WebGAL 内置 `rain`、`snow`、`heavySnow`、`cherryBlossoms` 允许跨 Worker 切段；恢复时会重新建立粒子演出，因此切点附近粒子相位可能变化。未知或自定义 Pixi 继续保持严格 no-cut。
- 多 Worker 分段新增可解释诊断：记录请求/实际 Worker 数、硬保护窗口、软避让窗口、候选切点拒绝数、重放预热开销和降级原因。界面会区分持续 Pixi、重放成本过高、时长不足、安全切点不足等原因，不再只显示笼统的并行回退。
- Live2D / WMDL 的 motion、expression、blink、focus 等状态变化后增加约 1 秒软避让窗口：优先不在模型刚发生状态变化时切 Worker，但没有其它安全切点时允许使用，不会再次把角色整个在场生命周期封成 no-cut。
- 完整扫描新增非阻塞兼容性提示：识别未知/自定义指令、运行时变量插值以及项目、模型、模板、CSS 中的外链资源。深度定制引擎仍按实际运行时尝试执行，但不会承诺其隐藏状态可跨 Worker 恢复；外链内容不会被 WebVideo+ 自动下载或固化。
- `unlockCg`、`unlockBgm`、`callSteam` 等与成片无关的副作用指令在导出副本中跳过，并保留扫描提示，不修改原项目。
- 视频素材在正式时序规划前增加 WebView2 解码与 seek 预检，提前区分“FFmpeg 能读取”与“实际浏览器渲染环境可逐帧定位”。失败时会在规划阶段给出明确错误。
- 导出内核与规划缓存标识更新，旧任务不会复用 0.7.1 的分段判断结果。



### 内部版本 0.7.1 / 导出内核 0.6.1

- 修复 0.7.0 的多 Worker 安全判定过度保守：此前把 Live2D / WMDL / JSON 模型以及带眨眼、motion、focus 等参数的立绘整个在场生命周期都标记为不可切分，常见项目中角色会长期在场，因此几乎所有候选切点都会被拒绝，最终自动退回 1 Worker。
- 持续立绘本身不再形成整段 no-cut 窗口。WebGAL 的 fast-preview 舞台恢复会从 stage state 重新创建立绘，并通过 `syncLive2d` 重新应用当前 motion、expression、blink、focus 等状态；Worker 仍保留至少 1 秒真实 warmup，用于让恢复后的运行时稳定。
- 立绘/背景真正的入场、退场、`setTransform` / `setAnimation` / `setTempAnimation`、视频、intro 与有限 DOM 动画仍按其动态时间窗回退 replay anchor；任意 Pixi perform 仍保持 no-cut，因为其内部状态没有通用可恢复表示。
- 立绘退场窗口现在只要求从“触发退场的那条语句”开始真实重放，不再错误地退回到该角色最初登场时刻，避免长时间在场角色造成巨量 warmup 和 Worker 数下降。
- 新增回归测试，明确保证一个 Live2D/WMDL 角色贯穿整段剧情时不会仅因“角色仍在场”而阻止多 Worker 分段。旧 0.7.0 规划缓存通过新的 pipeline revision 自动失效。



### 内部版本 0.7.0 / 导出内核 0.6.0

- 修复跨语句演出在导出时的生命周期偏差：`-notend` / `-continue` / `wait` 触发的内部继续现在会显式重放非 hold 演出的结算，不再只推进下一条语句；旧对白的 `textSettle` 也不会再串到后续对白并把新文字瞬间显示完。
- 修复多行 WebGAL 语句在最终渲染与缺失资源继续导出时只处理首物理行的问题，续行中的 `-next`、`-keep`、`-parallel`、`-duration`、`-target`、`-notend` 等参数会按完整逻辑语句保留。
- `-next` 连续语句的最终渲染改为按同一次 forward 收集 perform 后统一提交，减少规划阶段与成片重放阶段的事务语义差异；对白 perform 使用规划阶段的实际持续时间，避免离线配音后文本计时漂移。
- 多 Worker 分段改为生命周期感知的重放锚点：切点若穿过动画、视频或 intro，会自动向前回退到对应演出的安全重放起点；持续 Live2D/WMDL/图片眨眼状态与任意 Pixi 演出属于不可证明可确定恢复的运行时状态，分段器不会在其活动区间内切段。可用安全切点不足或重放成本过高时会自动降低实际 Worker 数，而不是牺牲成片一致性。
- `-keep` 动画在已经完成动态阶段后通过静态终态 + dormant hold 身份恢复，后续仍可被同目标动画正常卸载，但不会在新 Worker 起点重新播放一次。
- GPU DOM 合成在 Worker warmup 之前建立文字状态监听，保证预热期间发生的文字结算也能同步到合成状态。旧规划缓存通过新的 pipeline revision 自动失效。


### 内部版本 0.6.13 / 导出内核 0.5.8

- 放宽项目级引擎版本限制：当前游戏内的 MyGO / WebGAL 运行时即使版本号不同于导出适配基线，也会先按实际结构尝试接入；只要导出补丁锚点仍然兼容，就直接使用该游戏自己的运行时，不再因为版本号不同而提前拒绝。
- 项目级运行时结构确实不兼容时改为自动回退：MyGO 回退到已校验的 3.2.1 derivative-engine 基线，标准 WebGAL 回退到 Terre 模板或内置 4.6.4 快照。回退原因写入导出引擎元数据，不再把可回退情况直接作为“导出未完成”。
- 即使发生引擎回退，仍继续优先保留单个游戏自己的项目配置与素材覆盖：`game/config.txt`、模板、用户样式、自定义动画原有复制逻辑保持不变；Live2D 运行库查找顺序改为当前游戏优先、回退引擎兜底，避免项目级 `lib/live2d*.js` 被全局 MyGO 覆盖。
- 导出内核推进到 `0.5.8`，旧任务不会复用此前严格版本拒绝逻辑下生成的规划缓存。

### 内部版本 0.6.12 / 导出内核 0.5.7

- MyGO 专版导出现在优先使用当前游戏目录内随衍生引擎复制下来的实际运行时，而不是直接回到全局 derivative-engines 中的 MyGO 基线。Terre 创建衍生游戏时本来就会把整套引擎壳复制进单个游戏目录，因此游戏内单独修改的 Live2D 默认淡入淡出、背景/立绘转场、文字动画、CSS、拆分 JS chunk 等运行时配置现在会随该游戏进入导出。
- 项目内 MyGO 仍要求描述文件为 MyGO 3.2.1 / WebGAL 4.6.4，并在真正建立工作副本前完整试跑导出器的结构补丁；允许常量、lazy chunk 甚至主 bundle 中不影响补丁锚点的项目级定制，但结构已经不兼容时直接报错，不再静默换成全局 MyGO 运行时。
- 全局 derivative-engines 中的 MyGO 发现逻辑继续保持严格主 bundle 哈希校验，作为未带项目级运行时或项目级运行时不可用时的保守基线。引擎结果元数据会区分 `mygo-project-runtime` 与 `mygo-derivative-runtime`，并记录实际主 bundle 哈希与是否仍为 canonical MyGO。
- 导出内核推进到 `0.5.7`，旧 0.5.6/更早任务不会复用旧的规划缓存；重试会按新的项目级 MyGO runtime 选择逻辑重新规划。

### 内部版本 0.6.11 / 导出内核 0.5.6

- 导出 WebGAL 4.6.4 时不再一律使用 WebVideo+ 内置的固定引擎快照。若项目自身或 Terre 模板中存在结构兼容的 WebGAL 4.6.4 运行时，会优先复制该运行时的引擎壳（主 bundle、拆分 JS、CSS、图标、Live2D 库等）到任务工作副本，再只注入导出所需探针。这样项目对 Live2D 默认淡入淡出、背景/立绘默认转场、文字速度/动画、内置样式等运行时默认值的修改会随实际游戏进入导出。
- 外部运行时在写入任务副本前会完整试跑现有结构补丁；官方 WebGAL 4.6.4 描述存在但结构已改到无法安全接入时会直接报错，不再静默退回固定快照生成与游戏表现不同的成片。未检测到可用项目运行时时仍回退到固定 4.6.4 快照。
- 导出计划的引擎元数据新增 `sourceKind`、`runtimeParity` 与适配器版本，便于区分项目运行时、Terre 模板、内置快照和 MyGO 运行时并诊断一致性问题。
- 导出内核推进到 `0.5.6`，使旧任务的 `native-version.json` 不会复用 0.5.5 时代的固定运行时规划缓存；重试会按新的运行时一致性策略重新规划。

### 内部版本 0.6.10 / 导出内核 0.5.5

- 修复 0.6.9 安装器增强脚本在生成 `SetupEngine` 时多写入一个类级右花括号，导致生成的 `installer/Installer.cs` 在旧 C# 编译器下报 `CS1022`（第 123 行附近）并使安装器构建失败。

### 内部版本 0.6.9 / 导出内核 0.5.5

- 调整安装器存储路径策略：导出工作缓存位于 Terre / 游戏目录内部时不再被拒绝；磁盘根目录、Terre / 游戏根、用户目录根、Windows 系统目录以及存储目录重叠等高风险情况改为明确警告，用户可选择继续。
- 自定义安装缓存目录即使已有其它文件也可继续使用。卸载和缓存迁移改为保守清理：共享 / 高风险安装缓存不递归删除通用目录，导出工作缓存只按已记录任务路径清理，无法确认归属的数据目录会保留。
- 导出服务的工作缓存目录接口同步取消 Terre / 游戏目录内的硬性限制，并返回风险提示信息。

### 内部版本 0.6.8 / 导出内核 0.5.5

- 修复原生字幕文件选择器在旧 .NET Framework 编译器下因 `Contains` LINQ 扩展不可见而无法编译的问题。字幕扩展名校验改为不依赖 LINQ 的直接比较，行为保持不变。

### 内部版本 0.6.7 / 导出内核 0.5.5

- 修复字幕“选择…”按钮能触发但 Windows 文件选择窗口不可见的问题。字幕文件选择不再使用 WinForms `OpenFileDialog`，改为与现有目录选择器一致的原生 Windows `IFileDialog` COM 路径，并将当前前台 Terre 窗口作为对话框 owner，避免隐藏服务进程创建的无主窗口被压在 Terre 后面。
- 字幕文件对话框要求文件实际存在，并在返回后继续校验 SRT / ASS / SSA 扩展名。

### 内部版本 0.6.6 / 导出内核 0.5.5

- 修复“导出后处理”中的字幕文件“选择…”按钮在导出服务连接状态尚未写入前端时被直接禁用的问题。文件选择按钮现在仅在真正忙碌状态下禁用；点击时会主动读取/恢复本机导出服务连接，再打开系统字幕文件选择器。外部字幕编辑器入口同样使用这一连接恢复路径。

### 内部版本 0.6.5 / 导出内核 0.5.5

- 修复安装/应用模块时把“字幕后处理”误当成独立前端脚本模块，进而查找不存在的 `features/modules/subtitles.js` 的问题。字幕仍是安装器中可独立选择的功能模块，但前端实现由导出组件承载，不再要求单独的 JS 文件。
- 安装器侧缓存清理同步纳入 `subtitle-snapshot` 与 `subtitle.log`，与导出内核的字幕缓存生命周期保持一致。

### 内部版本 0.6.4 / 导出内核 0.5.5

- “字幕后处理”继续作为可独立拆卸模块，但默认安装。全新安装时默认勾选；从 0.6.2 之前的安装首次升级到支持字幕的版本时也会自动补勾一次。用户在 0.6.2 及之后主动取消字幕模块后，后续安装器会尊重该选择，不再自动重新启用。

### 内部版本 0.6.3 / 导出内核 0.5.5

- 修复字幕烧录硬件编码回退路径在旧 .NET Framework C# 编译器下无法编译的问题：不再在 `catch` 子句中使用 `await`，保持原有“硬件编码兼容性失败后回退 CPU x264”的行为不变。

### 内部版本 0.6.2 / 导出内核 0.5.5

- 导出界面移除旧的“播放速度与预览同步”展示残余，原位置改为“导出后处理…”三级设置入口。播放速度仍默认从预览读取；读取失败提示移动到高级设置中的速度区域。
- 新增可独立安装/拆卸的“字幕后处理”模块。安装器高级选项会单独显示该模块；未安装时后处理入口保留说明，不影响普通视频导出。
- 字幕支持 SRT、ASS、SSA。可选择 MP4 可开关软字幕（`mov_text`，视频/音频流不重新编码）或 FFmpeg/libass 烧录；烧录会按当前编码档再次编码视频并保留 ASS/SSA 样式。字幕后处理失败时不会废弃基础成片，而是保留无字幕原视频并在任务状态中给出警告。
- 字幕时间基准支持四种来源：字幕自身 0 秒、复用现有 WebGAL 时间线选择器选择单条语句、绑定已保存的后处理音乐轨开始位置、手动输入成片时间。时间线/音乐锚点在任务执行时解析为最终成片时间，因此后处理音乐移动后重新导出会跟随新的位置。
- 字幕文件通过 Windows 原生文件选择器读取；“用外部字幕编辑器打开”交给系统文件关联，可使用 Subtitle Edit、Aegisub 等现有工具。WebVideo+ 不新增自有字幕样式编辑器，也不捆绑这些第三方编辑器。
- 成片音乐快照现在保留轨道 ID 与名称，供字幕等后处理功能稳定引用；字幕快照纳入任务缓存生命周期，成功任务会随其它重型缓存一并清理。

### 内部版本 0.6.1 / 导出内核 0.5.5

- 导出界面的“使用已配置的导出音乐”继续默认启用；启用后新增默认勾选的“使用导出音乐替换 WebGAL 剧本中的 BGM”。关闭第二项时，成片音乐会与剧本 `bgm:` 同时混音；关闭第一项时第二项自动隐藏且不参与导出。
- `replaceGameBgm` 改为每次导出任务的显式选项。项目音乐配置不再为新配置强制写死该值，旧配置字段仍保留兼容；旧前端未传新字段时后端继续按“替换 BGM”处理。

### 内部版本 0.6.0 / 导出内核 0.5.5

- 安装器主窗、高级目录字段与卸载确认窗改用实际文字测量布局，说明自动换行增高，模块自适应分列；小窗口保留滚动，避免高 DPI 下文字裁切和标签遮挡输入框。

- 修复自动/手动导出规划中普通 `wait` 被提前推进截短的问题；等待自然结束，显式 `wait -next` 仍保持非阻塞。
- 修复 GPU DOM 分层截图将模板隐藏的描边等子元素强制显示的问题；保留原有可见性和脚本主动指定的描边，捕获结束恢复临时属性。
- 升级后重试旧任务会重新规划和渲染，避免复用旧时序或带错误描边的片段缓存。
- 产品版本仍为 `1.0.0`，安装器文件版本仍为 `1.0.0.0`；本次仅提升内部开发版本。


- 同步生成的滤镜预设：83 项，包含 11 项贡献预设及既有条目的分类、别名等更新。

### 内部版本 0.5.24 / 导出内核 0.5.5

**安装 / 更新 / 卸载从“严格拒绝”改为“严格默认 + 显式强制”。** 正常路径仍校验 Terre 入口、WebVideo+ 启动器、原程序备份与安装记录；发现入口被其他程序修改、备份丢失、hash 不一致或完整性记录缺失时，不再让安装器永久锁死，而是向用户显示“强制修复 / 强制拆卸”。强制操作会先建立事务性临时回滚副本，成功后立即删除；能够通过结构锚点、已知原 bundle、Terre 本地原程序副本或恢复副本确认的内容会优先自动重建。无法安全合并的外部修改在强制模式下可能恢复为已知原版基线，仍无法确认原版时则停止而不盲目覆盖。

**长期恢复备份改为可选。** 安装器默认勾选“保留 Terre 原始文件的长期恢复备份”，副本统一放在所选 WebVideo+ 数据目录的 `recovery` 中；用户可以关闭。无论是否保留长期副本，本次安装/更新/拆卸仍使用临时事务副本保护回滚。旧 `install-backup` 成功升级后会清理，避免在 C 盘长期重复保存原文件。

**三类存储目录全部可调。** 安装器高级设置新增 WebVideo+ 数据目录、导出工作缓存目录、安装缓存目录。数据目录迁移会停止服务、复制到空目标、逐文件 SHA-256 校验，操作成功后才删除旧目录；失败会回滚。角色映射、滤镜、预制效果、Anogo 动作与 AI 配置迁入 `stateDir/user-data`，并兼容首次复制旧版 `%LOCALAPPDATA%\WebVideoPlus` 数据。工作缓存和安装缓存路径对后续任务/下载生效。

**卸载清理由用户决定。** 点击“卸载 WebVideo+”后弹出独立确认窗，而不是把清理选项藏在高级设置：默认勾选“删除 WebVideo+ 缓存和临时文件”，默认不勾选“删除 WebVideo+ 配置和用户数据”。前者清理导出工作缓存、WebView 临时数据、临时音乐和安装下载/解包/运行依赖缓存；后者在 Terre 恢复成功后再删除设置、任务历史、日志、自动备份、项目内 WebVideo+ 成片音乐配置、滤镜/角色映射/预制效果/AI 配置、长期恢复副本以及旧版全局配置。两项都勾选即完整清理 WebVideo+ 产生的数据；已导出的 MP4 与 WebGAL 游戏工程本体不删除。保留数据时会留下一个很小的最近安装指针，便于以后重装重新找到自定义数据目录。

**导出质量前移并重命名。** 质量选择从高级设置移到主导出界面，四档改为 **推荐 / 高质量、超高质量、完全无损、传统 / 兼容**。推荐档继续使用约 Q/CRF 21，超高质量约 Q/CRF 18，完全无损为 x264rgb CRF 0，传统/兼容使用旧 JPEG 捕获链路；界面明确提示“完全无损文件可能特别大”和“传统/兼容导出速度明显变慢”。

### 内部版本 0.5.23 / 导出内核 0.5.4

**编码体积与跨 GPU 自动硬编。** 默认导出从“NVENC 可用则 NVENC，否则 x264rgb 真无损”改为四档画质模型。推荐 / 录屏级使用约 Q21 的高质量有损 H.264，高质量 / 后期使用约 Q18，无损母版才启用 `libx264rgb -crf 0`，传统 / 兼容继续保留 JPEG CapturePreview 路径。推荐和高质量档会并行实测 NVIDIA NVENC、AMD AMF、Intel Quick Sync，并按 NVENC → AMF → QSV 选择可用硬件编码器；均不可用时使用 CPU x264。硬件编码任务在开始前按目标分辨率预检，运行中若仍出现设备/驱动错误，会保持原画质档回退 CPU x264，不再意外回退到巨大无损文件。

NVENC 正常成片从原先速度极端优先的 P1/CQ19 调整为推荐档 P4/CQ21、高质量档 P5/CQ18；AMF 使用 balanced/quality + CQP，QSV 使用 veryfast/medium + global quality，CPU x264 使用 veryfast/fast + CRF。最终合并仍为 `-c:v copy`，不会二次压缩已经编码好的分片。

**工作缓存从 C 盘状态目录拆出。** `stateDir/jobs/<id>` 现在只保留 request、status、日志和必要分析结果等轻量历史；planning、parts、混音 WAV、音乐快照和渲染期 WebView2 profile 改写入独立 `workDir/<id>`。首次升级/安装默认使用当前成片目录下的 `.webvideo-cache`，导出面板高级设置可随时修改工作缓存目录，新任务立即生效。

成功导出与时间分析完成后会自动删除重型工作缓存；失败或取消任务保留分片和素材快照以支持继续重试。规划进程和每个渲染 worker 的 WebView2 profile 正常结束即清理；进程被强制终止时，服务会在任务退出或下次启动时补扫残留 profile。升级后服务启动也会尝试清理历史“已完成”任务遗留的旧重型缓存。 面板临时导入的 BGM 会在建任务时复制进该任务工作缓存，`stateDir/media` 的全局上传副本在服务启动/退出时按未完成旧任务引用关系回收，媒体探测失败也会立即删除半成品。

旧编码偏好升级到 schema v2：传统 / 兼容模式继续保留，其余旧 NVENC/x264rgb 自动选择结果统一迁移到新的“推荐 / 录屏级”，避免非 NVIDIA 机器继续因为历史默认值生成超大无损成片。CLI 同步支持 `auto/recommended`、`quality`、`lossless`、`traditional`，以及显式 `nvenc/amf/qsv/x264/x264rgb`。


**首个正式发布版基线。** WebVideo+ 产品版本进入 `1.0.0`，安装器 Win32 文件版本使用 `1.0.0.0`；首发基线导出内核为 `0.5.3`。后续内部开发继续保持正式产品版本 `1.0.0` 不变，并单独推进内部版本与导出内核。

安装器改为可调整窗口大小，并重新整理主界面布局：Terre 路径改为独立标签加完整路径行，“自动查找 / 选择”按钮不再与标签争抢宽度；生成式 AI 选项保持在高级选项之外并独占一行；空闲时隐藏多余的“关闭”按钮，保留明确的“卸载 WebVideo+”入口。窗口同时增加最小尺寸、状态文本空间、模块说明空间和高级区域滚动容错，降低 Windows 高 DPI / 显示缩放下文字被裁切的概率。安装器启动时会优先复用历史/默认 Terre 路径；无有效记录时快速检查桌面与开始菜单快捷方式，并在常见安装位置浅层搜索 `WebGAL_Terre.exe` / `WebGAL Terre.exe`。若仍未找到，会明确提示用户手动选择；手动入口同时接受 Terre 文件夹、主程序 EXE 和 `.lnk` 快捷方式。稳定版安装器文件名使用面向用户的产品版本（`WebVideo+-Setup-1.0.0.exe`）。

现有 0.5.x 安装记录会被 1.0.0 安装器识别为可升级版本，可直接用于升级流程演示并作为首个正式发布版本。

## 0.5.3 / 安装器内部版本 0.5.3.0

完整发行说明：[RELEASE_NOTES_0.5.3.md](docs/releases/RELEASE_NOTES_0.5.3.md)

**4K 导出提示与稳定 readback。** 保留 0.5.2 的 DOM workload 成本切点优化，但撤回未观察到可见收益的 PBO ring 正式路径，GPU raw 导出恢复直接 `gl.readPixels(..., sharedUint8Array)` → SharedBuffer → host → ffmpeg。移除 PBO 专用结果字段，继续保留 readback / host copy / pipe 等稳定性能统计。

导出界面在选择 2160p（4K）时显式提示：4K 像素量约为 1080p 的 4 倍，预期导出速度明显下降，过高并行数可能进一步恶化性能，建议 2–4 worker；若原始素材本身不是 4K，通常不会获得更多实际细节，常规成片优先推荐 1080p 或 1440p。

## 0.5.2 / 安装器内部版本 0.5.2.0

**4K 导出调度与回读优化。** 保持分片数量不超过有效 worker 数，不增加 WebView2 冷启动；Planner 复用既有时序预演采集 DOM workload，SegmentPlan 按“基础帧成本 + DOM refresh 估算成本”选择最近的安全对白切点，减少 DOM-heavy 分片造成的长尾。

GPU raw 正式管线在 WebGL2 可用时默认尝试 3-slot PBO ring：`readPixels` 先进入 `PIXEL_PACK_BUFFER`，通过 fence 延迟回收，再用 `getBufferSubData` 写入既有 WebView2 SharedBuffer，从而允许 GPU 渲染、GPU readback 与宿主/FFmpeg 消费发生流水重叠。初始化会先探测 SharedBuffer 作为 `getBufferSubData` 目标的兼容性；不支持时自动回退原同步 SharedBuffer `readPixels`。结果 JSON 新增 readback mode、enqueue/drain/wait 分阶段计时。

## 0.5.1 / 安装器内部版本 0.5.1.0

**GPU 导出清理版本。** 产品版本、安装器和导出内核统一推进到 `0.5.1`。

### 导出设置与兼容性

移除已完成使命的 Windows Graphics Capture 实验诊断及其 UI、原生探针、构建脚本和 capture-only benchmark。正式成片继续使用现有 GPU raw / x264rgb / NVENC 管线；SharedBuffer readback 与端到端编码 benchmark 保留。

新增一次性管线偏好迁移。升级自 0.5.0 实验构建且尚未带新偏好版本标记时，先前保存的 x264rgb/传统模式不会继续冒充“默认值”，而是恢复到自动选择：实测 `h264_nvenc` 可用时默认 NVENC，否则默认 x264rgb。迁移完成后，用户后续手动选择会继续正常保存。

## 0.5.0 / 安装器内部版本 0.5.0.0

**GPU 导出正式版本。** 产品版本为 `0.5.0`，导出内核为 `0.5.0`。安装器构建名为 `WebVideo+-Setup-0.5.0.exe`。

### GPU 捕获 PoC

新增独立的 Windows Graphics Capture / D3D11 探针 `gpu-capture-probe.exe`。导出面板可开启“GPU 捕获实验诊断”；当前成片仍按原 JPEG → H.264 路径生成，探针仅在后台捕获同一 BrowserHost，统计实际 capture FPS、唯一逻辑帧、重复帧、跳帧、回退帧、SystemRelativeTime 间隔、捕获尺寸和 D3D11 adapter。

为避免诊断 marker 污染正常视频，帧编号条由 WinForms 作为 WebView2 的同级顶层控件绘制；Windows Graphics Capture 可以看到它，而 `CoreWebView2.CapturePreviewAsync` 只捕获 WebView2 内容。探针不可用或失败时只写入诊断错误，不改变正常导出结果。

实验分支构建新增 Visual Studio 2022 C++ Build Tools 与 Windows SDK 依赖；后续是否切换到 CompositionController → CreateFromVisual → GPU 编码，将以本轮真实工程测得的捕获吞吐和逐帧可靠性决定。

根据首轮 RTX 4060 / 1080p60 实测，现有 JPEG `CapturePreviewAsync` 占单 worker 渲染时间约九成。新增 `--gpu-benchmark N` capture-only 模式，不再为了测 WGC 而完整编码视频；同时用 WebView2 的 ANGLE renderer 字符串匹配 DXGI adapter，优先让 WGC D3D11 device 与 WebView 使用同一 GPU。第二轮 8 worker 实测确认 WGC 与 WebView 均可稳定落在 RTX 4060，但屏外 HWND 的 WGC 到帧率只有约 6–7 fps。

benchmark 帧编号现直接写入 Pixi 最终 WebGL framebuffer，与画面共享同一 GPU surface；另新增 `--gpu-benchmark-visible true` 单窗口可见模式，用于和屏外 HWND 做 DWM/compositor 节流对照。

可见/屏外对照确认 WGC 到帧率与窗口可见性几乎无关，compositor 路线不适合作为离线逐帧帧源。因此新增 `--gpu-readback-benchmark N`：通过 WebView2 SharedBuffer 把宿主共享内存直接暴露为页面 ArrayBuffer，每帧用 `gl.readPixels` 写入共享内存，单独测量 raw RGBA readback 的 fps、带宽以及与逻辑渲染合并后的吞吐；该路径完全绕过 JPEG、FFmpeg 与 Windows.Graphics.Capture。

单 worker 实测进一步确认 WebGAL/Pixi 原生 framebuffer 为固定 2560×1440 舞台，而导出视口可为 1920×1080。对比发现 WebGL2 framebuffer blit 到 1920×1080 后再 readPixels 反而比直接读取 2560×1440 默认 backbuffer 更慢，因此 SharedBuffer benchmark 默认回到 direct 原生 readback，并保留 `scale` 作为诊断对照。新增 `renderer` 模式：直接将 Pixi renderer resize 到输出尺寸，并对 2560×1440 逻辑舞台施加等比例全局 stage 缩放，测试能否省掉 1440p backing buffer 和二次 blit。单 worker 1080p + host copy 实测达到约 96.7 fps，宿主 SharedBuffer 全帧读取约 14 GB/s。新增 `--gpu-encode-benchmark N --gpu-encode-codec x264rgb|nvenc`，把 renderer 1080p raw RGBA 真正送入 ffmpeg：x264rgb 用于 RGB 无损基线，nvenc 用于 RTX 硬件编码速度测试；编码结果会 count-frames 验证帧数与尺寸。首轮 x264rgb 成片出现色彩显示异常，因此实验管线现显式写入 full-range GBR / BT.709 primaries / sRGB transfer 色彩元数据，NVENC 则显式做 PC→TV、BT.709 YUV 转换；同时生成编码前的 `reference-first-frame.png` 并记录 WebGL premultiplied-alpha / drawing-buffer color-space，用于区分 raw frame 与播放器/编码元数据问题。

## 0.4.11 / 安装器修订 0.4.11.0

**待发布。** 当前主分支产品版本为 `0.4.11`，导出内核为 `0.3.16-internal`；下一次正式构建将生成 `WebVideo+-Setup-0.4.11.0.exe`。

### 导出性能

原生导出短场景不再强制所有并行片段从第 0 帧恢复，而是与长场景统一使用剧情安全点恢复，减少无意义的重复预演，同时保持分片数量不超过有效并行数，避免额外资源冷启动。

临时视频分片不再执行仅对最终成片有意义的 faststart 重排。最终合并文件改为直接写入目标目录的临时文件，完整校验通过后同盘移动到正式文件名，避免此前先在任务缓存生成整片、再完整复制一遍的额外磁盘 I/O。

任务状态会报告实际有效并行数；渲染结果新增 WebView 启动、导航初始化、剧情恢复、逐帧推进、截帧、管道写入和编码收尾的分阶段耗时，为后续 GPU 直传编码实验提供基准。

### 生成式 AI 稳定性与可诊断性

“小说转剧本骨架”现在明确要求单个显示段落控制在 100 个字符以内；模型未遵守时，程序会在进入第二轮舞台安排前按现有语义 unit 边界自动拆分超长段落，避免硬截断正文，也避免后处理拆分导致背景和人物行号错位。

AI 错误链改为保留并解释结构化失败信息，尽量区分模型拒答/内容过滤、真实超时、上游主动中止、认证失败、额度不足、限流、上下文超限、输出截断、网络/代理问题、响应格式异常、服务商 5xx、模型或接口不存在以及空响应。可用时会显示脱敏后的错误码、HTTP 状态、请求 ID 和 Retry-After。模型直接返回拒答文本而不是 JSON 时，也会识别为拒答而非普通格式错误。

第二轮基础舞台不再沿用约 45–55 秒的短任务时限；正文识别和舞台安排均按长任务处理，避免慢模型在正常生成过程中被宿主或 runtime 过早中止。

## 0.4.10 / 安装器修订 0.4.10.2

**已发布：`v0.4.10.2`**

发布安装器：`WebVideo+-Setup-0.4.10.2.exe`

SHA-256：

```text
a31a3d0ba1c76a3dd033d8027b7998c98de24a668db2501038196f8da1fe9378
```

正式发布前已完成标准 Terre、MyGO 分发版和 Steam 版的本机安装/卸载回归。

### 安装兼容性修正

安装器不再要求 Terre 前端 bundle 与已知 Terre 4.6.4 基线整文件 SHA-256 完全一致。官方基线哈希仍用于识别完全匹配的版本；对于便携版、Steam 版或其他仅对前端做无关修改的分发版本，改为执行结构锚点兼容性校验。所有目标锚点仍必须存在且唯一，任一锚点不匹配时安装会在写入 Terre 文件前中止。

根据 MyGO 分发版实测，剧情编辑器的 `editor:update-scene` 挂载点不再依赖其周围经压缩/混淆后的局部变量名。该补丁限定在 `GraphicalEditor` 结构范围内，用正则匹配稳定的调用关系，并继续要求范围内唯一，以兼容前端重新打包而不放弃定位校验。

Steam 版首次安装时不再把主程序文件名固定为 `WebGAL_Terre.exe`；同时识别 `WebGAL_Terre.exe` 与 `WebGAL Terre.exe`，并对仅空格、下划线或连字符差异的 `WebGAL Terre` 文件名做唯一匹配兜底。检测到的实际文件名会写入安装记录，后续启动、更新和卸载沿用该名称。

### 构建与发布

新增 `build-product.ps1 -Fast` 开发构建模式，复用已 staged 的 AI `node_modules`，并用无压缩（不支持时 Fastest）ZIP 直接从 `package/` 生成开发安装器 payload，减少兼容性调试时的重复复制和压缩时间。

正式构建流程会清理旧的 `package/`、`.build/` 和正式解包输出，避免删除过的旧文件残留进安装器。最终用户发布物只需要 `WebVideo+-Setup-0.4.10.2.exe`，无需同名 `.exe.config` sidecar。

公开构建脚本现可直接使用已发布的 0.4.10.2 安装器作为固定运行资源 bootstrap，同时继续接受发布前维护环境使用的旧 bootstrap 哈希。

### 仓库许可证

发布后仓库正式补齐根许可证：除 `LICENSES.md` 中列出的第三方或独立许可材料外，WebVideo+ 原创源代码、构建脚本、项目特定实现和原创数据采用 **Mozilla Public License 2.0（MPL-2.0）**。GitHub 已识别仓库主许可证为 `MPL-2.0`。

`LICENSES.md` 同时记录混合来源边界：Terre/WebGAL 上游继续按 MPL-2.0；`anogo-actions.factory.json` 中来自 Anogo 的默认动作词表继续按 AGPL-3.0；js-yaml 继续按 MIT；已归属的 `webgal-skill`/社区资料保留原有许可和署名。`v0.4.10.2` 标签创建早于许可证文件，因此标签快照本身不包含根 `LICENSE`；对 WebVideo+ 0.4.10 系列原创部分的 MPL-2.0 授权已在 `main` 的 `LICENSES.md` 中明确，后续发布标签应直接包含这些许可文件。

## 0.4.9

### AI 接入修正

OpenCode Go 请求使用真实 WebVideo+ 客户端标识与当前配置会话 ID。模型按已核对目录自动匹配协议和地址；服务端只返回 ID 时合并本地协议表，混合协议提供商的未知模型要求显式手动配置。自定义设置可关闭自动匹配。失败显示脱敏后的错误码、HTTP 状态和原因。未使用用户 Key 进行实测。

启动时后台刷新已配置 Key 的所有提供商模型目录，最多并行两个请求，不触发文本生成。成功列表缓存在本机 `ai/model-lists.json`；失败保留旧缓存。配置页显示缓存并在后台刷新结束时更新，不改当前模型或未保存 Key。Google 与 Mistral 使用各自目录接口。

生成不再额外指定 8192 token 上限，也不把未知模型强制设为 4096 token；未知模型的默认输出目标为 272000 token，有明确能力信息的按模型目录及剩余上下文限制。当前批次遇到中断自动重试一次，成功批次保留，手动取消、总超时、认证和额度类错误不自动重试。连接测试仍使用独立的小额度，避免测试耗费大量 token。截断会明确报告 `MODEL_OUTPUT_LIMIT`。

修复本机角色别名表的字典类型读取错误，避免已有角色文件夹被误判为零立绘。

排除所有角色目录中的 `.mtn_exp` 辅助模型入口。角色表补充正文角色和昵称，并已按维护决定清除重复 ID，当前共 137 行。
修复 x264rgb 色彩诊断版启动失败：`-colorspace gbr` 会被 libx264rgb 私有选项解析器拒绝，导致 ffmpeg 提前退出并在宿主侧表现为 broken pipe。现改用 `-x264-params fullrange=on:colorprim=bt709:transfer=iec61966-2-1`，同时保留 RGB 自动 GBR matrix；raw pipe 写入失败时会直接附带 ffmpeg stderr。

新增 GPU DOM/UI 缓存合成 PoC：`--gpu-encode-dom true` 使用 MutationObserver + 可见动画/视频状态检测 dirty，仅在 DOM 视觉变化时隐藏 Pixi canvas 并通过 CDP 截透明 DOM-only PNG，再把 overlay 缓存为 Pixi 顶层 texture；后续 raw readback 因此仍然只读取一张完整 framebuffer。结果记录 DOM capture/upload 次数与耗时，并保留首张 overlay PNG 便于检查 alpha 和定位。

DOM/UI PoC 继续优化：确认 WebGAL 逐字显示主要由 `.Textelement_start` 的 opacity 动画和逐字 delay 驱动。现将这类动画从 DOM dirty 判定中剥离；DOM refresh 时缓存 static/final 两张 overlay，之后通过 Pixi GPU alpha mask 按浏览器实时 computed opacity 还原每字淡入，避免为同一句文字每帧重新截图。诊断继续使用 frame 100，并新增 domRefreshCount/domAnimationSeconds/textEntries 等指标。

修复 DOM static/final 捕获会重置逐字文字动画的问题：此前诊断样式对 `.Textelement_start` 临时设置 `animation:none`，在其他 UI/回想动画频繁触发 DOM refresh 时会反复销毁并重建文字 CSS animation，表现为首句逐字淡入启动过晚或无法播完。现在捕获只通过 visibility/opacity 隔离 static/final 层，不再修改 animation 属性，因此浏览器文字动画时间轴保持连续。

DOM GPU 合成继续拆层：将默认 TextBox 根容器约 0.7 秒的 opacity showSoftly 动画也从 DOM screenshot 中剥离。缓存现为 base/textbox/text 三层；Pixi 每帧用真实 TextBox computed opacity 控制整个对话框 GPU container alpha，同时逐字文字继续使用 alpha mask。这样默认对话框淡入不再产生约 40 余次截图；非 opacity 的自定义 TextBox 动画仍走正确性优先的 DOM refresh fallback。

修复 GPU DOM 三层缓存的两个 correctness 问题：逐字文字在 WebGAL 结算时会从 `.Textelement_start` 切换到 settled class，旧实现因此在 refresh 后把 final text 层误判为空；现为文字节点添加稳定的 `data-gpu-text-char` 标记，class 变化后仍保持身份。另修复 textbox 捕获层 selector specificity 被 `#root *` 压制的问题，提升到 `#root [data-gpu-textbox-root]`，恢复对话框背景、姓名和头像等静态内容。

完整 GPU raw 导出已接入正常 JobRunner：每个分片可使用 output-size Pixi + DOM 三层 GPU 合成 + SharedBuffer raw RGBA + ffmpeg 编码，同时保留原有多 worker 分段、fast restore、音频混合、最终 concat、retry/cache 与 count-frames 校验。默认模式改为硬件感知自动选择：NVENC 实际可用时默认 NVENC，否则默认 x264rgb；旧 JPEG CapturePreview 路径保留为“传统/兼容模式”。缓存签名包含 raw pipeline/codec/DOM 模式。

完整 GPU raw JobRunner 增加并行扩展统计：输出实际渲染墙钟时间、聚合 FPS、实时倍速、各 part 渲染秒数之和、实测并行度与并行效率；每个 part 也记录自身输出 FPS/实时倍速。新增 `compare-gpu-scaling.ps1`，用于直接比较 1/4/8/16 worker 完整导出结果并计算相对首个 run 的 speedup。

Terre 导出 GUI 提供“视频渲染管线”选项：x264rgb、NVENC、传统/兼容模式。NVENC 实际可用时默认 NVENC，否则默认 x264rgb；传统/兼容模式不默认选中。并行数继续由用户在 1–32 范围内自行选择，不根据单一开发机写死甜点位。问号提示说明 x264rgb 的普遍兼容性、NVENC 的 NVIDIA 限制，以及传统模式作为渲染问题回退路径。

修复构建元数据版本漂移：staged product.json/component.json 现在统一读取 version.json，不再被 build-timeline/build-feature-assets 覆盖成旧 0.4.x/0.3.x 常量。
