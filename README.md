# AI技术培训教程

欢迎来到AI技术培训教程！本项目提供全面的AI技术学习材料，涵盖大模型、提示词工程、RAG和智能体技术。

## 📚 项目结构

```
.
├── tutorial/              # 教程文档（Markdown格式）
│   ├── README.md         # 教程主文档
│   ├── 01-llm-basics.md  # 大模型基础知识
│   ├── 04-prompt-engineering.md  # 提示词工程
│   ├── 02-rag-technology.md  # RAG技术
│   ├── 03-agent-technology.md  # 智能体技术
│   └── references.md     # 参考资料
│
├── code-examples/        # 代码示例（C#/.NET）
│   ├── Config.cs         # 配置管理
│   ├── Utils.cs          # 工具类
│   ├── Exceptions.cs     # 异常定义
│   ├── 01_LlmApiDemo.cs  # 大模型示例
│   ├── 04_PromptEngineeringDemo.cs  # 提示词工程示例
│   ├── 02_RagDemo.cs     # RAG示例
│   ├── 03_AgentDemo.cs   # 智能体示例
│   ├── Program.cs        # 主程序
│   └── README.md         # 代码说明
│
└── README.md             # 本文件
```

## 🚀 快速开始

### 1. 学习教程

打开教程主文档开始学习：

```bash
# 查看教程
tutorial/README.md
```

或直接访问各模块：
- [大模型基础知识](tutorial/01-llm-basics.md) - 45分钟
- [提示词工程](tutorial/04-prompt-engineering.md) - 50分钟
- [RAG技术](tutorial/02-rag-technology.md) - 40分钟
- [智能体技术](tutorial/03-agent-technology.md) - 50分钟

### 2. 运行代码示例

**本教程已配置硅基流动平台，可直接运行！**

```bash
# 进入代码目录
cd code-examples

# 安装依赖
dotnet restore

# 直接运行示例（已配置API密钥）
dotnet run -- llm      # 大模型API调用
dotnet run -- prompt   # 提示词工程
dotnet run -- rag      # RAG系统
dotnet run -- agent    # 智能体
```

详细说明请查看 [code-examples/README.md](code-examples/README.md)

## 📖 教程内容

### 模块1：大模型基础知识（45分钟）

- 大模型定义和发展历史
- Transformer架构
- AI模型分类：
  - 大语言模型（LLM）：GPT、Claude、Gemini等
  - 文本转语音（TTS）：OpenAI TTS、Azure等
  - 语音识别（ASR）：Whisper、Azure等
  - 多模态模型：GPT-4V、Gemini Vision等
  - 文生图模型：DALL-E、Midjourney、Stable Diffusion等
- 训练过程和关键参数

### 模块2：提示词工程（50分钟）

- 提示词工程基本原理
- 提示词基本结构
- 核心技巧：
  - 清晰明确的指令
  - 提供上下文
  - Few-Shot学习
  - 思维链（Chain of Thought）
  - 角色扮演
  - 输出格式控制
- 高级技巧：自我一致性、思维树、ReAct、提示词链
- 常见场景最佳实践
- 提示词优化流程

### 模块3：RAG技术（40分钟）

- RAG基本原理
- 向量数据库和文本嵌入
- 完整实现流程
- RAG vs 微调对比

### 模块4：智能体技术（50分钟）

- AI智能体概念
- ReAct模式
- 工具调用（Function Calling）
- 多智能体协作
- 框架对比

## 🛠️ 技术栈

- **文档**：Markdown
- **代码**：C# / .NET 6.0+
- **依赖**：
  - Azure.AI.OpenAI
  - Microsoft.SemanticKernel
  - Qdrant.Client

## 📋 环境要求

- .NET 6.0 或更高版本
- 已配置硅基流动平台API（无需额外配置）
- 4GB+ 内存
- 稳定的网络连接

## 🎯 学习路径

```mermaid
graph LR
    A[大模型基础] --> B[提示词工程]
    B --> C[RAG技术]
    C --> D[智能体技术]
    D --> E[实际应用]
```

建议按顺序学习，每个模块都有配套的代码示例。总学习时间约 **3小时5分钟**。

## 📚 参考资料

详细的参考资料和延伸阅读，请查看 [tutorial/references.md](tutorial/references.md)

## 🤝 贡献

欢迎提交Issue和Pull Request来改进本教程！

## 📄 许可证

本教程采用 MIT 许可证，可自由使用和分享。

---

**开始学习** → [教程主文档](tutorial/README.md)
