# Design Document: AI技术培训教程

## Overview

本设计文档描述了AI技术培训教程系统的技术架构和实现方案。该系统旨在为公司员工提供全面的AI技术培训材料，涵盖大模型基础知识、RAG技术和智能体技术三个核心模块。

### 设计目标

- 创建结构化的Markdown教程文档，便于阅读和复习
- 提供可运行的Python代码示例，支持实践学习
- 确保内容循序渐进，适合不同技术背景的学员
- 在周三培训前完成所有交付物

### 技术栈

- **文档格式**: Markdown
- **编程语言**: C# (.NET 6.0+)
- **代码示例依赖**:
  - OpenAI SDK for .NET / Anthropic SDK（大模型调用）
  - Semantic Kernel / LangChain.NET（RAG和智能体框架）
  - Qdrant.Client / Microsoft.Extensions.VectorData（向量数据库）
  - Microsoft.ML.Tokenizers（文本嵌入）

## Architecture

### 系统架构

教程系统采用模块化设计，由三个独立但相互关联的教学模块组成：

```mermaid
graph TD
    A[AI技术培训教程] --> B[大模型基础知识模块]
    A --> C[RAG技术模块]
    A --> D[智能体技术模块]
    
    B --> B1[理论文档]
    B --> B2[API调用示例]
    
    C --> C1[理论文档]
    C --> C2[RAG实现示例]
    
    D --> D1[理论文档]
    D --> D2[智能体实现示例]
    
    B2 --> E[代码库]
    C2 --> E
    D2 --> E
    
    E --> F[requirements.txt]
    E --> G[配置管理]
    E --> H[错误处理]
```

### 模块依赖关系

1. **大模型基础知识模块**：作为基础模块，不依赖其他模块
2. **RAG技术模块**：依赖大模型基础知识（需要理解API调用和嵌入概念）
3. **智能体技术模块**：依赖前两个模块（需要理解大模型调用和RAG检索）

### 文档组织结构

```
.kiro/specs/ai-training-tutorial/
├── design.md                    # 本设计文档
├── requirements.md              # 需求文档
├── tutorial/                    # 教程内容目录
│   ├── README.md               # 教程主文档（包含三个模块）
│   ├── 01-llm-basics.md        # 大模型基础知识
│   ├── 02-rag-technology.md    # RAG技术
│   ├── 03-agent-technology.md  # 智能体技术
│   └── references.md           # 参考资料和延伸阅读
└── code-examples/              # 代码示例目录
    ├── AITrainingDemo.sln      # Visual Studio解决方案
    ├── AITrainingDemo.csproj   # 项目文件（包含NuGet依赖）
    ├── Config.cs               # 配置管理
    ├── Utils.cs                # 通用工具类
    ├── 01_LlmApiDemo.cs        # 大模型API调用示例
    ├── 02_RagDemo.cs           # RAG实现示例
    ├── 03_AgentDemo.cs         # 智能体实现示例
    └── appsettings.json        # 应用配置文件
```

## Components and Interfaces

### 1. 文档生成组件

#### 1.0 大模型基础知识模块内容规划

大模型基础知识模块需要包含以下AI模型分类的详细介绍：

**1. 大语言模型（Large Language Model, LLM）**
- 主流厂商：
  - OpenAI（GPT-3.5、GPT-4、GPT-4 Turbo）
  - Anthropic（Claude 3系列：Opus、Sonnet、Haiku）
  - Google（Gemini Pro、PaLM 2）
  - Meta（LLaMA 2、LLaMA 3）
  - 百度（文心一言）
  - 阿里（通义千问）
  - 智谱AI（ChatGLM）
- 应用场景：文本生成、对话系统、内容创作、代码生成、文本分析、翻译、问答系统

**2. 文本转语音（Text-to-Speech, TTS）**
- 主流厂商：
  - OpenAI（TTS-1、TTS-1-HD）
  - Microsoft Azure（Neural TTS）
  - Google Cloud（Text-to-Speech API）
  - Amazon Polly
  - ElevenLabs
  - 科大讯飞
- 应用场景：有声读物、语音助手、无障碍阅读、客服系统、教育培训、导航播报

**3. 语音识别（Automatic Speech Recognition, ASR）**
- 主流厂商：
  - OpenAI（Whisper）
  - Microsoft Azure（Speech to Text）
  - Google Cloud（Speech-to-Text API）
  - Amazon Transcribe
  - 科大讯飞
  - 阿里云（智能语音交互）
- 应用场景：会议记录、字幕生成、语音输入、客服质检、语音搜索、智能家居控制

**4. 多模态模型（Multimodal Model）**
- 主流厂商：
  - OpenAI（GPT-4V、GPT-4 Turbo with Vision）
  - Google（Gemini Pro Vision、Gemini Ultra）
  - Anthropic（Claude 3系列支持图像）
  - 百度（文心一言4.0）
  - 阿里（通义千问VL）
- 应用场景：图像理解、视觉问答、OCR增强、医疗影像分析、商品识别、文档解析

**5. 文生图模型（Text-to-Image）**
- 主流厂商：
  - OpenAI（DALL-E 3）
  - Midjourney
  - Stability AI（Stable Diffusion系列）
  - Adobe（Firefly）
  - 百度（文心一格）
  - 阿里（通义万相）
- 应用场景：创意设计、广告制作、产品原型、游戏美术、建筑可视化、电商图片生成

#### 1.1 Markdown文档结构

每个模块的Markdown文档包含以下标准结构：

```markdown
# 模块标题

## 目录
- 自动生成的章节链接

## 1. 概述
- 模块介绍
- 学习目标
- 预计学习时间

## 2. 核心概念
- 理论知识讲解
- 技术术语解释（中英文对照）
- 图表和流程说明

## 3. AI模型分类（仅大模型基础知识模块）
- 大语言模型（LLM）：厂商、应用场景
- 文本转语音（TTS）：厂商、应用场景
- 语音识别（ASR）：厂商、应用场景
- 多模态模型：厂商、应用场景
- 文生图模型：厂商、应用场景

## 4. 技术细节
- 深入技术原理
- 实现方法
- 最佳实践

## 5. 代码示例
- 示例说明
- 代码展示（带注释）
- 运行说明

## 6. 关键要点总结
- 核心知识点回顾
- 常见问题

## 7. 延伸阅读
- 参考资料链接
```

#### 1.2 文档编写接口

文档生成遵循以下规范：

- 使用标准Markdown语法
- 代码块使用三个反引号并标注语言类型（```csharp）
- 使用Mermaid图表描述流程和架构
- 技术术语格式：`中文术语（English Term）`
- 每个H2章节不超过1000字，保持内容精炼

### 2. 代码示例组件

#### 2.1 配置管理模块（Config.cs）

```csharp
using System;

namespace AITrainingDemo
{
    /// <summary>
    /// API配置管理类
    /// </summary>
    public class ApiConfig
    {
        public string? OpenAiApiKey { get; set; }
        public string? AnthropicApiKey { get; set; }
        public string? BaseUrl { get; set; }
        public int Timeout { get; set; } = 30;
        public int MaxRetries { get; set; } = 3;

        /// <summary>
        /// 从环境变量加载配置
        /// </summary>
        public static ApiConfig LoadFromEnvironment()
        {
            return new ApiConfig
            {
                OpenAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY"),
                AnthropicApiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY"),
                BaseUrl = Environment.GetEnvironmentVariable("API_BASE_URL"),
                Timeout = int.TryParse(Environment.GetEnvironmentVariable("API_TIMEOUT"), out var timeout) 
                    ? timeout : 30,
                MaxRetries = int.TryParse(Environment.GetEnvironmentVariable("API_MAX_RETRIES"), out var retries) 
                    ? retries : 3
            };
        }
    }
}
```

#### 2.2 通用工具模块（Utils.cs）

```csharp
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AITrainingDemo
{
    /// <summary>
    /// 通用工具类
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// 带指数退避的重试机制
        /// </summary>
        public static async Task<T> RetryWithBackoffAsync<T>(
            Func<Task<T>> func,
            int maxRetries = 3,
            double initialDelaySeconds = 1.0,
            ILogger? logger = null)
        {
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    return await func();
                }
                catch (Exception ex)
                {
                    if (attempt == maxRetries - 1)
                        throw;
                    
                    var delay = TimeSpan.FromSeconds(initialDelaySeconds * Math.Pow(2, attempt));
                    logger?.LogWarning($"Attempt {attempt + 1} failed: {ex.Message}. Retrying in {delay.TotalSeconds}s...");
                    await Task.Delay(delay);
                }
            }
            
            throw new InvalidOperationException("Retry logic failed unexpectedly");
        }
    }
}
```

#### 2.3 大模型API调用示例（01_LlmApiDemo.cs）

核心功能：
- 演示如何调用OpenAI/Anthropic API
- 展示Temperature、Top-p等参数的影响
- 实现流式输出
- 错误处理和重试机制

接口设计：
```csharp
/// <summary>
/// 调用大模型API
/// </summary>
public static async Task<string> CallLlmAsync(
    string prompt,
    string model = "gpt-3.5-turbo",
    float temperature = 0.7f,
    int maxTokens = 1000)
{
    // 实现代码
}

/// <summary>
/// 流式调用大模型API
/// </summary>
public static async IAsyncEnumerable<string> StreamLlmResponseAsync(
    string prompt,
    string model = "gpt-3.5-turbo")
{
    // 实现代码
}
```

#### 2.4 RAG实现示例（02_RagDemo.cs）

核心功能：
- 文档加载和分块
- 文本向量化（使用Semantic Kernel或Microsoft.ML）
- 向量存储（使用Qdrant或内存向量存储）
- 相似度检索
- 结合检索结果生成回答

接口设计：
```csharp
/// <summary>
/// 简单的RAG实现
/// </summary>
public class SimpleRag
{
    /// <summary>
    /// 初始化RAG系统
    /// </summary>
    public SimpleRag(string embeddingModel = "text-embedding-ada-002")
    {
        // 实现代码
    }
    
    /// <summary>
    /// 加载文档并分块
    /// </summary>
    public async Task LoadDocumentsAsync(List<string> filePaths)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 创建文档向量并存储
    /// </summary>
    public async Task CreateEmbeddingsAsync()
    {
        // 实现代码
    }
    
    /// <summary>
    /// 检索相关文档片段
    /// </summary>
    public async Task<List<string>> RetrieveAsync(string query, int topK = 3)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 基于检索结果生成答案
    /// </summary>
    public async Task<string> GenerateAnswerAsync(string query)
    {
        // 实现代码
    }
}
```

#### 2.5 智能体实现示例（03_AgentDemo.cs）

核心功能：
- 实现简单的ReAct智能体
- 工具定义和注册
- 工具调用机制
- 推理和行动循环

接口设计：
```csharp
/// <summary>
/// 工具基类
/// </summary>
public abstract class Tool
{
    public string Name { get; set; }
    public string Description { get; set; }
    
    /// <summary>
    /// 执行工具
    /// </summary>
    public abstract Task<string> ExecuteAsync(Dictionary<string, object> parameters);
}

/// <summary>
/// 简单智能体实现
/// </summary>
public class SimpleAgent
{
    /// <summary>
    /// 初始化智能体
    /// </summary>
    public SimpleAgent(List<Tool> tools, ApiConfig llmConfig)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 注册工具
    /// </summary>
    public void RegisterTool(Tool tool)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 执行任务
    /// </summary>
    public async Task<string> RunAsync(string task, int maxIterations = 5)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 推理下一步行动
    /// </summary>
    private async Task<string> ReasonAsync(string task, List<string> history)
    {
        // 实现代码
    }
    
    /// <summary>
    /// 执行行动
    /// </summary>
    private async Task<string> ActAsync(string action)
    {
        // 实现代码
    }
}
```

### 3. 错误处理组件

所有代码示例都包含统一的错误处理机制：

```csharp
namespace AITrainingDemo
{
    /// <summary>
    /// 教程代码基础异常类
    /// </summary>
    public class TutorialException : Exception
    {
        public TutorialException(string message) : base(message) { }
        public TutorialException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    /// <summary>
    /// API调用错误
    /// </summary>
    public class ApiException : TutorialException
    {
        public ApiException(string message) : base(message) { }
        public ApiException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    /// <summary>
    /// 配置错误
    /// </summary>
    public class ConfigException : TutorialException
    {
        public ConfigException(string message) : base(message) { }
    }
}
```

## Data Models

### 1. 文档元数据模型

```csharp
namespace AITrainingDemo.Models
{
    /// <summary>
    /// 模块元数据
    /// </summary>
    public class ModuleMetadata
    {
        public string Title { get; set; }                    // 模块标题
        public int Order { get; set; }                       // 模块顺序（1-3）
        public int EstimatedTimeMinutes { get; set; }        // 预计学习时间（分钟）
        public List<string> Prerequisites { get; set; }      // 前置知识要求
        public List<string> LearningObjectives { get; set; } // 学习目标
        public List<string> KeyConcepts { get; set; }        // 核心概念列表
    }

    /// <summary>
    /// 代码示例元数据
    /// </summary>
    public class CodeExample
    {
        public string Filename { get; set; }                 // 文件名
        public string Module { get; set; }                   // 所属模块
        public string Description { get; set; }              // 示例描述
        public List<string> Dependencies { get; set; }       // 依赖包列表
        public bool RequiresApiKey { get; set; }             // 是否需要API密钥
        public string EstimatedRuntime { get; set; }         // 预计运行时间
    }
}
```

### 2. RAG数据模型

```csharp
namespace AITrainingDemo.Models
{
    /// <summary>
    /// 文档模型
    /// </summary>
    public class Document
    {
        public string Content { get; set; }                  // 文档内容
        public Dictionary<string, object> Metadata { get; set; } // 元数据（来源、标题等）
    }
    
    /// <summary>
    /// 文档分块模型
    /// </summary>
    public class DocumentChunk
    {
        public string Text { get; set; }                     // 分块文本
        public float[]? Embedding { get; set; }              // 向量表示
        public string SourceDoc { get; set; }                // 来源文档
        public int ChunkIndex { get; set; }                  // 分块索引
    }

    /// <summary>
    /// 检索结果模型
    /// </summary>
    public class RetrievalResult
    {
        public List<DocumentChunk> Chunks { get; set; }      // 检索到的文档块
        public List<float> Scores { get; set; }              // 相似度分数
        public string Query { get; set; }                    // 查询文本
    }
}
```

### 3. 智能体数据模型

```csharp
namespace AITrainingDemo.Models
{
    /// <summary>
    /// 工具定义模型
    /// </summary>
    public class ToolDefinition
    {
        public string Name { get; set; }                     // 工具名称
        public string Description { get; set; }              // 工具描述
        public Dictionary<string, object> Parameters { get; set; } // 参数定义（JSON Schema格式）
    }
    
    /// <summary>
    /// 智能体行动模型
    /// </summary>
    public class AgentAction
    {
        public string Thought { get; set; }                  // 推理过程
        public string Action { get; set; }                   // 行动类型（工具名称）
        public Dictionary<string, object> ActionInput { get; set; } // 行动输入参数
    }
    
    /// <summary>
    /// 智能体执行步骤
    /// </summary>
    public class AgentStep
    {
        public AgentAction Action { get; set; }              // 执行的行动
        public string Observation { get; set; }              // 观察结果
        public int Iteration { get; set; }                   // 迭代次数
    }
}
```

### 4. 配置数据模型

```csharp
namespace AITrainingDemo.Models
{
    /// <summary>
    /// 教程配置模型
    /// </summary>
    public class TutorialConfig
    {
        public string OutputDir { get; set; }                // 输出目录
        public string CodeExamplesDir { get; set; }          // 代码示例目录
        public bool IncludeAdvanced { get; set; }            // 是否包含高级内容
        public string Language { get; set; } = "zh-CN";      // 文档语言
    }
    
    /// <summary>
    /// 大模型配置
    /// </summary>
    public class LlmConfig
    {
        public string Provider { get; set; }                 // 提供商（openai/anthropic）
        public string Model { get; set; }                    // 模型名称
        public float Temperature { get; set; }               // 温度参数
        public int MaxTokens { get; set; }                   // 最大token数
        public int TimeoutSeconds { get; set; }              // 超时时间（秒）
    }
}
```



## Correctness Properties

*属性（Property）是一个特征或行为，应该在系统的所有有效执行中保持为真——本质上是关于系统应该做什么的形式化陈述。属性作为人类可读规范和机器可验证正确性保证之间的桥梁。*

### Property 1: Markdown文档格式一致性

*对于任何*生成的教程Markdown文档，该文档必须使用正确的标题层级（H1、H2、H3）组织内容，所有代码块必须标注语言类型（如```csharp），并且在文档末尾包含关键要点总结章节。

**Validates: Requirements 4.3, 4.4, 4.7**

### Property 2: 技术术语中英文对照

*对于任何*Markdown文档中出现的技术术语，必须提供中文解释和英文原文的对照格式（如：向量数据库（Vector Database））。

**Validates: Requirements 4.6**

### Property 3: 代码文件语言一致性

*对于所有*代码示例文件，必须使用C#语言实现（.cs文件扩展名），并且包含XML文档注释说明类和方法。

**Validates: Requirements 5.1, 7.7**

### Property 4: 敏感信息安全管理

*对于任何*需要API密钥或敏感配置的代码，必须使用环境变量（Environment.GetEnvironmentVariable）或配置文件（appsettings.json）管理，不得在代码中硬编码任何API密钥、密码或敏感URL。

**Validates: Requirements 5.3, 7.6**

### Property 5: 代码注释和文档完整性

*对于所有*代码示例文件，必须包含充分的代码注释解释关键步骤，所有公共类和方法必须包含XML文档注释（/// <summary>）说明功能、参数和返回值。

**Validates: Requirements 5.4**

### Property 6: 代码可执行性

*对于所有*代码示例，在安装了.csproj文件中指定的NuGet包依赖后，代码必须能够通过C#编译器检查，不存在语法错误或命名空间导入错误。

**Validates: Requirements 5.6**

### Property 7: 错误处理机制

*对于所有*代码示例，必须包含适当的错误处理逻辑（try-catch块或错误检查），避免在运行时因未处理的异常而崩溃。

**Validates: Requirements 5.7**

### Property 8: API调用可靠性

*对于任何*涉及外部API调用的代码，必须实现超时机制（timeout参数）和重试机制（retry logic），确保在网络不稳定时的鲁棒性。

**Validates: Requirements 7.4**

### Property 9: 类型注解完整性

*对于所有*方法定义，必须使用强类型声明，明确指定参数类型和返回值类型，提高代码可读性和可维护性。

**Validates: Requirements 7.5**

### Property 10: C#编码规范

*对于所有*C#代码文件，必须遵循C#编码规范和.NET最佳实践，包括但不限于：使用PascalCase命名公共成员、使用camelCase命名私有字段、适当使用访问修饰符、遵循异步编程模式。

**Validates: Requirements 7.1**

### Property 11: 模块学习时间标注

*对于每个*教程模块文档，必须在文档开头或概述部分明确标注预计学习时间（以分钟为单位）。

**Validates: Requirements 6.4**

### Property 12: 文档目录结构

*对于所有*教程Markdown文档，必须在文档开头包含清晰的目录结构（Table of Contents），列出所有主要章节的链接。

**Validates: Requirements 4.2**

### Property 13: 图表和流程说明

*对于所有*教程模块文档，必须包含至少一个图表或流程说明（使用Mermaid语法或详细的文字描述），帮助学员理解复杂概念。

**Validates: Requirements 4.5**

### Property 14: 运行说明完整性

*对于所有*代码示例，必须在代码注释、README或文档中提供清晰的运行说明，包括如何执行代码和预期输出示例。

**Validates: Requirements 5.5**

## Error Handling

### 1. 文档生成错误处理

**错误类型：**
- 文件写入失败
- Markdown格式错误
- 目录结构创建失败

**处理策略：**
```csharp
namespace AITrainingDemo
{
    public class DocumentGenerationException : Exception
    {
        public DocumentGenerationException(string message) : base(message) { }
        public DocumentGenerationException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    public static class DocumentGenerator
    {
        /// <summary>
        /// 生成模块文档，带错误处理
        /// </summary>
        public static async Task GenerateModuleDocumentAsync(
            string moduleName, 
            string content, 
            string outputPath,
            ILogger logger)
        {
            try
            {
                // 确保输出目录存在
                var directory = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // 验证Markdown格式
                if (!ValidateMarkdownFormat(content))
                {
                    throw new DocumentGenerationException(
                        $"Invalid Markdown format in {moduleName}");
                }
                
                // 写入文件
                await File.WriteAllTextAsync(outputPath, content, Encoding.UTF8);
                
                logger.LogInformation($"Successfully generated document: {outputPath}");
            }
            catch (IOException ex)
            {
                logger.LogError($"Failed to write document {outputPath}: {ex.Message}");
                throw new DocumentGenerationException(
                    $"Cannot write to {outputPath}: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                logger.LogError($"Unexpected error generating {moduleName}: {ex.Message}");
                throw;
            }
        }
        
        private static bool ValidateMarkdownFormat(string content)
        {
            // 验证逻辑
            return !string.IsNullOrWhiteSpace(content);
        }
    }
}
```

### 2. API调用错误处理

**错误类型：**
- 网络超时
- API密钥无效
- 速率限制（Rate Limit）
- 服务不可用

**处理策略：**
```csharp
namespace AITrainingDemo
{
    public class ApiCallException : Exception
    {
        public ApiCallException(string message) : base(message) { }
        public ApiCallException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    public static class ApiHelper
    {
        /// <summary>
        /// 带重试和超时的API调用
        /// </summary>
        public static async Task<T> CallApiWithRetryAsync<T>(
            Func<CancellationToken, Task<T>> apiFunc,
            int maxRetries = 3,
            int timeoutSeconds = 30,
            ILogger? logger = null)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
            
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    return await apiFunc(cts.Token);
                }
                catch (TaskCanceledException)
                {
                    if (attempt == maxRetries - 1)
                    {
                        throw new ApiCallException("API call timed out after all retries");
                    }
                    logger?.LogWarning($"Timeout on attempt {attempt + 1}, retrying...");
                    await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                }
                catch (HttpRequestException ex)
                {
                    if (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        throw new ApiCallException("Invalid API key");
                    }
                    else if (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        logger?.LogWarning("Rate limit hit, waiting...");
                        await Task.Delay(TimeSpan.FromMinutes(1));
                    }
                    else if ((int?)ex.StatusCode >= 500)
                    {
                        if (attempt == maxRetries - 1)
                        {
                            throw new ApiCallException($"API service error: {ex.Message}", ex);
                        }
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                    }
                    else
                    {
                        throw new ApiCallException($"HTTP error: {ex.Message}", ex);
                    }
                }
                catch (Exception ex)
                {
                    logger?.LogError($"Unexpected API error: {ex.Message}");
                    throw new ApiCallException($"API call failed: {ex.Message}", ex);
                }
            }
            
            throw new ApiCallException("Retry logic failed unexpectedly");
        }
    }
}
```

### 3. 配置错误处理

**错误类型：**
- 缺少必需的环境变量
- 配置文件格式错误
- 无效的配置值

**处理策略：**
```csharp
namespace AITrainingDemo
{
    public class ConfigurationException : Exception
    {
        public ConfigurationException(string message) : base(message) { }
    }

    public static class ConfigValidator
    {
        /// <summary>
        /// 验证配置有效性
        /// </summary>
        public static void ValidateConfig(ApiConfig config)
        {
            if (string.IsNullOrEmpty(config.OpenAiApiKey) && 
                string.IsNullOrEmpty(config.AnthropicApiKey))
            {
                throw new ConfigurationException(
                    "Missing API key. Please set OPENAI_API_KEY or ANTHROPIC_API_KEY " +
                    "environment variable");
            }
            
            if (config.Timeout <= 0)
            {
                throw new ConfigurationException($"Invalid timeout value: {config.Timeout}");
            }
            
            if (config.MaxRetries < 0)
            {
                throw new ConfigurationException($"Invalid max_retries value: {config.MaxRetries}");
            }
        }

        /// <summary>
        /// 安全加载配置
        /// </summary>
        public static ApiConfig LoadConfigSafe()
        {
            try
            {
                var config = ApiConfig.LoadFromEnvironment();
                ValidateConfig(config);
                return config;
            }
            catch (ConfigurationException ex)
            {
                Console.WriteLine($"\n错误：{ex.Message}");
                Console.WriteLine("\n请检查以下配置：");
                Console.WriteLine("1. 确保设置了API密钥环境变量");
                Console.WriteLine("2. 检查配置值是否有效");
                Environment.Exit(1);
                throw; // 不会执行到这里
            }
        }
    }
}
```

### 4. RAG系统错误处理

**错误类型：**
- 文档加载失败
- 向量化失败
- 向量数据库连接失败
- 检索结果为空

**处理策略：**
```csharp
namespace AITrainingDemo
{
    public class RagException : Exception
    {
        public RagException(string message) : base(message) { }
        public RagException(string message, Exception innerException) 
            : base(message, innerException) { }
    }

    public static class DocumentLoader
    {
        /// <summary>
        /// 安全加载文档
        /// </summary>
        public static async Task<List<Document>> LoadDocumentsSafeAsync(
            List<string> filePaths,
            ILogger logger)
        {
            var documents = new List<Document>();
            var failedFiles = new List<string>();
            
            foreach (var filePath in filePaths)
            {
                try
                {
                    var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
                    documents.Add(new Document 
                    { 
                        Content = content, 
                        Metadata = new Dictionary<string, object> { ["source"] = filePath }
                    });
                }
                catch (FileNotFoundException)
                {
                    logger.LogWarning($"File not found: {filePath}");
                    failedFiles.Add(filePath);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    logger.LogWarning($"Cannot read file: {filePath}");
                    failedFiles.Add(filePath);
                }
            }
            
            if (documents.Count == 0)
            {
                throw new RagException("No documents loaded successfully");
            }
            
            if (failedFiles.Count > 0)
            {
                logger.LogWarning($"Failed to load {failedFiles.Count} files: {string.Join(", ", failedFiles)}");
            }
            
            return documents;
        }

        /// <summary>
        /// 带降级策略的检索
        /// </summary>
        public static async Task<List<string>> RetrieveWithFallbackAsync(
            string query, 
            int topK = 3,
            ILogger logger)
        {
            try
            {
                var results = await RetrieveAsync(query, topK);
                if (results == null || results.Count == 0)
                {
                    logger.LogWarning("No results found, using fallback response");
                    return new List<string> { "抱歉，未找到相关信息。请尝试重新表述您的问题。" };
                }
                return results;
            }
            catch (Exception ex)
            {
                logger.LogError($"Retrieval failed: {ex.Message}");
                return new List<string> { "系统暂时无法检索信息，请稍后重试。" };
            }
        }
        
        private static Task<List<string>> RetrieveAsync(string query, int topK)
        {
            // 实现检索逻辑
            throw new NotImplementedException();
        }
    }
}
```

### 5. 用户友好的错误消息

所有错误消息都应该：
- 使用中文，便于学员理解
- 提供具体的错误原因
- 给出解决建议或排查步骤
- 包含相关的文档链接（如果适用）

**示例：**
```csharp
namespace AITrainingDemo
{
    public static class ErrorMessageFormatter
    {
        /// <summary>
        /// 格式化用户友好的错误消息
        /// </summary>
        public static string FormatErrorMessage(Exception error, string context)
        {
            var errorType = error.GetType().Name;
            
            var errorMessages = new Dictionary<string, string>
            {
                ["ApiCallException"] = 
                    "API调用失败\n" +
                    $"原因：{error.Message}\n" +
                    "解决方案：\n" +
                    "1. 检查网络连接\n" +
                    "2. 验证API密钥是否正确\n" +
                    "3. 查看API服务状态\n",
                    
                ["ConfigurationException"] = 
                    "配置错误\n" +
                    $"原因：{error.Message}\n" +
                    "解决方案：\n" +
                    "1. 检查appsettings.json文件是否存在\n" +
                    "2. 确认所有必需的环境变量已设置\n" +
                    "3. 参考README.md中的配置说明\n",
                    
                ["RagException"] = 
                    "RAG系统错误\n" +
                    $"原因：{error.Message}\n" +
                    "解决方案：\n" +
                    "1. 确认文档文件存在且可读\n" +
                    "2. 检查向量数据库连接\n" +
                    "3. 查看日志文件获取详细信息\n"
            };
            
            var message = errorMessages.ContainsKey(errorType) 
                ? errorMessages[errorType] 
                : $"错误：{error.Message}";
                
            return $"\n{new string('=', 50)}\n{context}\n{message}{new string('=', 50)}\n";
        }
    }
}
```

## Testing Strategy

### 测试方法概述

本项目采用双重测试策略，结合单元测试和基于属性的测试（Property-Based Testing），确保教程内容和代码示例的质量。

### 1. 单元测试（Unit Testing）

**测试框架：** xUnit / NUnit

**测试范围：**
- 具体的文档内容验证（特定章节、关键词存在性）
- 特定代码示例的功能验证
- 边缘情况和错误条件
- 集成点测试

**示例测试用例：**

```csharp
using Xunit;
using System.IO;
using System.Linq;

namespace AITrainingDemo.Tests
{
    public class DocumentTests
    {
        [Fact]
        public void LlmModule_ContainsRequiredSections()
        {
            // 验证大模型模块包含必需的章节
            var docPath = ".kiro/specs/ai-training-tutorial/tutorial/01-llm-basics.md";
            Assert.True(File.Exists(docPath), "LLM module document not found");
            
            var content = File.ReadAllText(docPath);
            
            // 验证关键章节存在
            Assert.Contains("定义", content);
            Assert.Contains("Transformer", content);
            Assert.True(content.Contains("GPT") || content.Contains("Claude"));
            Assert.Contains("预训练", content);
            Assert.True(content.Contains("Token") && content.Contains("Temperature"));
        }

        [Fact]
        public void RagDemo_HasRequiredMethods()
        {
            // 验证RAG示例包含必需的方法
            var codePath = ".kiro/specs/ai-training-tutorial/code-examples/02_RagDemo.cs";
            Assert.True(File.Exists(codePath));
            
            var content = File.ReadAllText(codePath);
            
            // 验证关键方法存在
            Assert.Contains("LoadDocuments", content);
            Assert.Contains("CreateEmbeddings", content);
            Assert.Contains("Retrieve", content);
        }

        [Fact]
        public void ProjectFile_Exists()
        {
            // 验证项目文件存在
            var projPath = ".kiro/specs/ai-training-tutorial/code-examples/AITrainingDemo.csproj";
            Assert.True(File.Exists(projPath), "Project file not found");
            
            var content = File.ReadAllText(projPath);
            // 验证关键依赖
            Assert.True(content.Contains("OpenAI") || content.Contains("Semantic"));
        }

        [Fact]
        public void Modules_AreInterconnected()
        {
            // 验证三个模块内容相互关联
            var llmDoc = File.ReadAllText(".kiro/specs/ai-training-tutorial/tutorial/01-llm-basics.md");
            var ragDoc = File.ReadAllText(".kiro/specs/ai-training-tutorial/tutorial/02-rag-technology.md");
            var agentDoc = File.ReadAllText(".kiro/specs/ai-training-tutorial/tutorial/03-agent-technology.md");
            
            // RAG模块应该引用大模型概念
            Assert.True(ragDoc.Contains("大模型") || ragDoc.Contains("LLM"));
            
            // 智能体模块应该引用前两个模块的概念
            Assert.True(agentDoc.Contains("大模型") || agentDoc.Contains("LLM"));
            Assert.True(agentDoc.Contains("RAG") || agentDoc.Contains("检索"));
        }
    }
}
```

### 2. 基于属性的测试（Property-Based Testing）

**测试框架：** FsCheck (for C#)

**配置要求：**
- 每个属性测试至少运行100次迭代
- 每个测试必须引用设计文档中的对应属性
- 使用注释格式：`// Feature: ai-training-tutorial, Property {number}: {property_text}`

**属性测试示例：**

```csharp
using Xunit;
using FsCheck;
using FsCheck.Xunit;
using System.IO;
using System.Text.RegularExpressions;

namespace AITrainingDemo.Tests
{
    public class PropertyTests
    {
        [Property(MaxTest = 100)]
        public Property Property1_MarkdownFormatConsistency()
        {
            // Feature: ai-training-tutorial, Property 1: Markdown文档格式一致性
            // 对于任何生成的教程Markdown文档，该文档必须使用正确的标题层级，
            // 所有代码块必须标注语言类型，并且在文档末尾包含关键要点总结章节。
            
            var filenames = new[] { "01-llm-basics.md", "02-rag-technology.md", "03-agent-technology.md" };
            
            return Prop.ForAll(
                Gen.Elements(filenames).ToArbitrary(),
                filename =>
                {
                    var docPath = $".kiro/specs/ai-training-tutorial/tutorial/{filename}";
                    if (!File.Exists(docPath)) return true; // 跳过不存在的文件
                    
                    var content = File.ReadAllText(docPath);
                    
                    // 验证标题层级正确使用
                    var headers = Regex.Matches(content, @"^(#{1,6})\s+(.+)$", RegexOptions.Multiline);
                    if (headers.Count == 0) return false;
                    
                    // 验证代码块有语言标注
                    var codeBlocks = Regex.Matches(content, @"```(\w+)");
                    var fencedBlocks = Regex.Matches(content, @"```");
                    if (codeBlocks.Count * 2 != fencedBlocks.Count) return false;
                    
                    // 验证有总结章节
                    return content.Contains("总结") || content.Contains("关键要点") || content.Contains("小结");
                });
        }

        [Property(MaxTest = 100)]
        public Property Property3_CodeFileLanguageConsistency()
        {
            // Feature: ai-training-tutorial, Property 3: 代码文件语言一致性
            // 对于所有代码示例文件，必须使用C#语言实现，
            // 并且包含XML文档注释说明类和方法。
            
            var filenames = new[] { "01_LlmApiDemo.cs", "02_RagDemo.cs", "03_AgentDemo.cs", "Config.cs", "Utils.cs" };
            
            return Prop.ForAll(
                Gen.Elements(filenames).ToArbitrary(),
                filename =>
                {
                    var codePath = $".kiro/specs/ai-training-tutorial/code-examples/{filename}";
                    if (!File.Exists(codePath)) return true;
                    
                    // 验证是C#文件
                    if (!codePath.EndsWith(".cs")) return false;
                    
                    var content = File.ReadAllText(codePath);
                    
                    // 验证有XML文档注释
                    return content.Contains("/// <summary>");
                });
        }

        [Property(MaxTest = 100)]
        public Property Property4_SensitiveInfoSecurity()
        {
            // Feature: ai-training-tutorial, Property 4: 敏感信息安全管理
            // 对于任何需要API密钥或敏感配置的代码，必须使用环境变量或配置文件管理，
            // 不得在代码中硬编码任何API密钥、密码或敏感URL。
            
            var filenames = new[] { "01_LlmApiDemo.cs", "02_RagDemo.cs", "03_AgentDemo.cs" };
            
            return Prop.ForAll(
                Gen.Elements(filenames).ToArbitrary(),
                filename =>
                {
                    var codePath = $".kiro/specs/ai-training-tutorial/code-examples/{filename}";
                    if (!File.Exists(codePath)) return true;
                    
                    var content = File.ReadAllText(codePath);
                    
                    // 检查是否使用环境变量
                    if (!content.Contains("Environment.GetEnvironmentVariable") && 
                        !content.Contains("LoadFromEnvironment")) 
                        return false;
                    
                    // 检查没有硬编码的API密钥模式
                    var apiKeyPattern = @"sk-[a-zA-Z0-9]{32,}";
                    var matches = Regex.Matches(content, apiKeyPattern, RegexOptions.IgnoreCase);
                    
                    return matches.Count == 0;
                });
        }

        [Property(MaxTest = 100)]
        public Property Property7_ErrorHandlingMechanism()
        {
            // Feature: ai-training-tutorial, Property 7: 错误处理机制
            // 对于所有代码示例，必须包含适当的错误处理逻辑，
            // 避免在运行时因未处理的异常而崩溃。
            
            var filenames = new[] { "01_LlmApiDemo.cs", "02_RagDemo.cs", "03_AgentDemo.cs", "Utils.cs" };
            
            return Prop.ForAll(
                Gen.Elements(filenames).ToArbitrary(),
                filename =>
                {
                    var codePath = $".kiro/specs/ai-training-tutorial/code-examples/{filename}";
                    if (!File.Exists(codePath)) return true;
                    
                    var content = File.ReadAllText(codePath);
                    
                    // 验证包含错误处理
                    var hasTryCatch = content.Contains("try") && content.Contains("catch");
                    var hasErrorCheck = content.Contains("if") && 
                        (content.ToLower().Contains("error") || content.ToLower().Contains("null"));
                    
                    return hasTryCatch || hasErrorCheck;
                });
        }
    }
}
```

### 3. 代码质量检查

**工具：**
- `dotnet format`: 代码格式化验证
- `StyleCop.Analyzers`: 代码风格检查
- Roslyn Analyzers: 代码质量和最佳实践检查

**集成到测试流程：**

```csharp
using Xunit;
using System.Diagnostics;

namespace AITrainingDemo.Tests
{
    public class CodeQualityTests
    {
        [Fact]
        public void CodeQuality_FormatCheck()
        {
            // 运行代码格式检查
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "format --verify-no-changes",
                WorkingDirectory = ".kiro/specs/ai-training-tutorial/code-examples",
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            
            process.WaitForExit();
            Assert.Equal(0, process.ExitCode);
        }

        [Fact]
        public void CodeQuality_BuildCheck()
        {
            // 验证代码可以编译
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "build --no-restore",
                WorkingDirectory = ".kiro/specs/ai-training-tutorial/code-examples",
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            
            process.WaitForExit();
            Assert.Equal(0, process.ExitCode);
        }
    }
}
```

### 4. 测试执行计划

**测试阶段：**

1. **开发阶段**：每次修改后运行相关的单元测试
2. **集成阶段**：运行所有单元测试和属性测试
3. **交付前**：完整的测试套件 + 代码质量检查

**测试命令：**

```bash
# 运行所有测试
dotnet test

# 运行属性测试（更多迭代）
dotnet test --filter "FullyQualifiedName~PropertyTests"

# 运行代码格式检查
dotnet format --verify-no-changes

# 生成测试覆盖率报告
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### 5. 测试数据和环境

**测试环境配置：**
- 使用测试专用的API密钥（配额较小）
- Mock外部API调用以加快测试速度
- 使用临时目录存储测试生成的文件

**测试数据：**
- 示例文档片段用于RAG测试
- 模拟的API响应数据
- 各种边缘情况的输入数据

### 6. 持续集成

建议在CI/CD流程中集成测试：

```yaml
# .github/workflows/test.yml 示例
name: Test Tutorial

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - name: Set up Python
        uses: actions/setup-python@v2
        with:
          python-version: '3.8'
      - name: Install dependencies
        run: |
          pip install -r code-examples/requirements.txt
          pip install pytest hypothesis pylint mypy
      - name: Run tests
        run: pytest tests/ -v
      - name: Code quality check
        run: pylint code-examples/*.py --fail-under=7.0
```

