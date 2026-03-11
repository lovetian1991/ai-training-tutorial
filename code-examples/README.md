# AI技术培训教程 - 代码示例

本目录包含AI技术培训教程的所有C#代码示例。

## 环境要求

- .NET 6.0 或更高版本
- Visual Studio 2022 或 Visual Studio Code

## 快速开始

### 1. 安装依赖

```bash
dotnet restore
```

### 2. 配置API密钥

**本教程已配置硅基流动平台**，无需额外配置即可运行。

如需使用其他API，可以修改环境变量：

```bash
# 复制配置文件
cp .env.example .env

# 或设置环境变量（PowerShell）
$env:OPENAI_API_KEY="your_api_key_here"
$env:API_BASE_URL="https://api.siliconflow.cn"
```

### 3. 运行示例

```bash
# 运行大模型API调用示例
dotnet run --project . -- llm

# 运行提示词工程示例
dotnet run --project . -- prompt

# 运行RAG示例
dotnet run --project . -- rag

# 运行智能体示例
dotnet run --project . -- agent
```

## 代码文件说明

- `Config.cs` - 配置管理类
- `Utils.cs` - 通用工具类
- `Exceptions.cs` - 异常类定义
- `01_LlmApiDemo.cs` - 大模型API调用示例
- `04_PromptEngineeringDemo.cs` - 提示词工程示例
- `02_RagDemo.cs` - RAG实现示例
- `03_AgentDemo.cs` - 智能体实现示例

## 常见问题

### API密钥错误

如果遇到 "Invalid API key" 错误，请检查：
1. 环境变量是否正确设置
2. API密钥是否有效（当前使用硅基流动平台）
3. API密钥是否有足够的配额
4. 网络是否能访问 https://api.siliconflow.cn

### 网络超时

如果遇到超时错误，可以增加超时时间：

```bash
$env:API_TIMEOUT=60
```

### 依赖安装失败

如果 NuGet 包安装失败，尝试清理缓存：

```bash
dotnet nuget locals all --clear
dotnet restore
```
