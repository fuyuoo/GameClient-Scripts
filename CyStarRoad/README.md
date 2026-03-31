#  结构介绍

## Base 逻辑基础

- GameSystem 待全部删除
- DataTime 时间实现需统一

## Codes 历史遗留问题

## Container 发送消息及数据存储,
- 以前Global相关的，全部统一到GlobalContainer里面，容器注册统一到GameContainerManager
- LoginContainer 登录数据容器，后续需要统一成实现，本来就是消息收发，目前是一个BaseSystem

## Define 游戏定义

- GameEnumDefine 游戏枚举定义
- GameEventDefine 游戏事件定义

## Core 框架扩展

- GameNetWork 待统一，待优化到GameFramework里面
- GameUISystem 待统一，待优化到GameFramework里面
- GameShaderSystem 待优化

## Game 游戏GamePlay

里面大部分逻辑需要优化，但是不能继承自BaseSystem, 可参考Battle模块简单案例

## Gen 自动生成代码

- Proto 协议
- Table 表格

## Scene 场景

## UILogic 界面逻辑

# 后续优化方向

由于本次优化只涉及框架，最小化模板暂时未做太多调整，只做结构优化及部分给出优化调整方向
如需如有时间，期望最小模板能给出一份完整的最小开发流程案例，包含登录到主界面及几个最小化
核心功能开发