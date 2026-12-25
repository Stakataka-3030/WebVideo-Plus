<!-- webvideo-compat: {"product":"terre","webgal":["4.6.4"]} -->
# WebVideo+ 1.1.23

- 修复选区、仅本场景导出可能从剧本开头不必要地预演的问题；按实际输出起点重新计算前置恢复。
- 适配 WebGAL LoveLive 0.3.0 公测版：新增可关闭的 3D 布料物理选项，优化分段恢复时的 3D 模型加载和等待；完善多人说话口型、便捷运镜、灯光、晃动镜头、风场、立绘染色与姿势等演出支持。
- 补齐 LoveLive 小说转剧本骨架的 3D 素材选择，以及编辑器的角色入场、离场、切换动作快捷入口。
- 兼容通过结构验证的 MyGO 3.2.1 派生引擎，保留不兼容时的回退与提示。

适用 Terre / WebGAL 4.6.4、MyGO 3.2.1 和 LoveLive（LL）维护通道。北风猫 1.2 派生引擎为尝试性适配。LoveLive 0.3.0 未另行完成实机成片验收。

感谢 [NijiharaTsubasa](https://github.com/NijiharaTsubasa) 的适配贡献（[#38](https://github.com/Stakataka-3030/WebVideo-Plus/pull/38)）。
