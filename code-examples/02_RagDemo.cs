using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AITrainingDemo
{
    /// <summary>
    /// 文档模型
    /// </summary>
    public class Document
    {
        public string Content { get; set; } = string.Empty;
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    /// <summary>
    /// 文档分块模型
    /// </summary>
    public class DocumentChunk
    {
        public string Text { get; set; } = string.Empty;
        public float[]? Embedding { get; set; }
        public string SourceDoc { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
    }

    /// <summary>
    /// 简单的RAG实现
    /// 演示文档加载、向量化、检索和生成的完整流程
    /// </summary>
    public class SimpleRag
    {
        private readonly ApiConfig _config;
        private readonly HttpClient _httpClient;
        private readonly ILogger? _logger;
        private readonly List<DocumentChunk> _chunks = new();
        private readonly string _embeddingModel;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">API配置</param>
        /// <param name="embeddingModel">嵌入模型名称</param>
        /// <param name="logger">日志记录器</param>
        public SimpleRag(
            ApiConfig config,
            string embeddingModel = "BAAI/bge-large-zh-v1.5",
            ILogger? logger = null)
        {
            _config = config;
            _embeddingModel = embeddingModel;
            _logger = logger;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(config.Timeout)
            };

            if (!string.IsNullOrEmpty(config.OpenAiApiKey))
            {
                _httpClient.DefaultRequestHeaders.Add(
                    "Authorization",
                    $"Bearer {config.OpenAiApiKey}");
            }
        }

        /// <summary>
        /// 加载文档并分块
        /// </summary>
        /// <param name="filePaths">文档文件路径列表</param>
        /// <param name="chunkSize">分块大小（字符数）</param>
        /// <param name="chunkOverlap">分块重叠大小</param>
        public async Task LoadDocumentsAsync(
            List<string> filePaths,
            int chunkSize = 500,
            int chunkOverlap = 50)
        {
            _logger?.LogInformation($"开始加载 {filePaths.Count} 个文档...");

            foreach (var filePath in filePaths)
            {
                try
                {
                    if (!File.Exists(filePath))
                    {
                        _logger?.LogWarning($"文件不存在: {filePath}");
                        continue;
                    }

                    var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
                    var document = new Document
                    {
                        Content = content,
                        Metadata = new Dictionary<string, object>
                        {
                            ["source"] = filePath,
                            ["filename"] = Path.GetFileName(filePath)
                        }
                    };

                    // 分块
                    var chunks = SplitText(document.Content, chunkSize, chunkOverlap);
                    for (int i = 0; i < chunks.Count; i++)
                    {
                        _chunks.Add(new DocumentChunk
                        {
                            Text = chunks[i],
                            SourceDoc = filePath,
                            ChunkIndex = i
                        });
                    }

                    _logger?.LogInformation($"已加载文档: {filePath}, 生成 {chunks.Count} 个分块");
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"加载文档失败 {filePath}: {ex.Message}");
                    throw new RagException($"无法加载文档: {filePath}", ex);
                }
            }

            _logger?.LogInformation($"文档加载完成，共 {_chunks.Count} 个分块");
        }

        /// <summary>
        /// 文本分块
        /// </summary>
        private List<string> SplitText(string text, int chunkSize, int overlap)
        {
            var chunks = new List<string>();
            var start = 0;

            while (start < text.Length)
            {
                var end = Math.Min(start + chunkSize, text.Length);
                var chunk = text.Substring(start, end - start);
                chunks.Add(chunk);

                start += chunkSize - overlap;
            }

            return chunks;
        }

        /// <summary>
        /// 创建文档向量并存储
        /// </summary>
        public async Task CreateEmbeddingsAsync()
        {
            _logger?.LogInformation("开始生成向量...");

            var totalChunks = _chunks.Count;
            for (int i = 0; i < totalChunks; i++)
            {
                var chunk = _chunks[i];
                if (chunk.Embedding != null)
                    continue; // 已有向量，跳过

                try
                {
                    chunk.Embedding = await GetEmbeddingAsync(chunk.Text);
                    _logger?.LogInformation($"进度: {i + 1}/{totalChunks}");
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"生成向量失败: {ex.Message}");
                    throw new RagException("向量生成失败", ex);
                }
            }

            _logger?.LogInformation("向量生成完成");
        }

        /// <summary>
        /// 获取文本的嵌入向量
        /// </summary>
        private async Task<float[]> GetEmbeddingAsync(string text)
        {
            var requestBody = new
            {
                input = text,
                model = _embeddingModel
            };

            var response = await Utils.RetryWithBackoffAsync(async () =>
            {
                var apiUrl = string.IsNullOrEmpty(_config.BaseUrl)
                    ? "https://api.openai.com/v1/embeddings"
                    : $"{_config.BaseUrl}/v1/embeddings";

                var httpResponse = await _httpClient.PostAsJsonAsync(apiUrl, requestBody);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    throw new ApiException($"嵌入API调用失败: {httpResponse.StatusCode}");
                }

                return await httpResponse.Content.ReadFromJsonAsync<JsonElement>();
            }, _config.MaxRetries, 1.0, _logger);

            var embeddingArray = response
                .GetProperty("data")[0]
                .GetProperty("embedding");

            var embedding = new float[embeddingArray.GetArrayLength()];
            for (int i = 0; i < embedding.Length; i++)
            {
                embedding[i] = embeddingArray[i].GetSingle();
            }

            return embedding;
        }

        /// <summary>
        /// 检索相关文档片段
        /// </summary>
        /// <param name="query">查询文本</param>
        /// <param name="topK">返回最相关的K个文档</param>
        /// <returns>相关文档列表</returns>
        public async Task<List<DocumentChunk>> RetrieveAsync(string query, int topK = 3)
        {
            _logger?.LogInformation($"检索相关文档: {query}");

            if (_chunks.Count == 0)
            {
                throw new RagException("没有可检索的文档，请先加载文档");
            }

            // 获取查询向量
            var queryEmbedding = await GetEmbeddingAsync(query);

            // 计算相似度并排序
            var similarities = _chunks
                .Where(c => c.Embedding != null)
                .Select(c => new
                {
                    Chunk = c,
                    Similarity = CosineSimilarity(queryEmbedding, c.Embedding!)
                })
                .OrderByDescending(x => x.Similarity)
                .Take(topK)
                .ToList();

            _logger?.LogInformation($"找到 {similarities.Count} 个相关文档");

            return similarities.Select(s => s.Chunk).ToList();
        }

        /// <summary>
        /// 计算余弦相似度
        /// </summary>
        private float CosineSimilarity(float[] a, float[] b)
        {
            if (a.Length != b.Length)
                throw new ArgumentException("向量维度不匹配");

            float dotProduct = 0;
            float normA = 0;
            float normB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dotProduct += a[i] * b[i];
                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }

            return dotProduct / (float)(Math.Sqrt(normA) * Math.Sqrt(normB));
        }

        /// <summary>
        /// 基于检索结果生成答案
        /// </summary>
        /// <param name="query">用户问题</param>
        /// <param name="topK">检索文档数量</param>
        /// <returns>生成的答案</returns>
        public async Task<string> GenerateAnswerAsync(string query, int topK = 3)
        {
            _logger?.LogInformation("生成答案...");

            // 检索相关文档
            var relevantChunks = await RetrieveAsync(query, topK);

            // 构建提示词
            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("基于以下文档内容回答问题。如果文档中没有相关信息，请说\"我不知道\"。\n");

            for (int i = 0; i < relevantChunks.Count; i++)
            {
                contextBuilder.AppendLine($"文档{i + 1}：");
                contextBuilder.AppendLine(relevantChunks[i].Text);
                contextBuilder.AppendLine();
            }

            contextBuilder.AppendLine($"问题：{query}");
            contextBuilder.AppendLine("\n回答：");

            var prompt = contextBuilder.ToString();

            // 调用大模型生成答案
            var requestBody = new
            {
                model = "Qwen/Qwen2.5-7B-Instruct",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.3f, // 使用较低温度以提高准确性
                max_tokens = 500
            };

            var response = await Utils.RetryWithBackoffAsync(async () =>
            {
                var apiUrl = string.IsNullOrEmpty(_config.BaseUrl)
                    ? "https://api.openai.com/v1/chat/completions"
                    : $"{_config.BaseUrl}/v1/chat/completions";

                var httpResponse = await _httpClient.PostAsJsonAsync(apiUrl, requestBody);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    throw new ApiException("生成答案失败");
                }

                return await httpResponse.Content.ReadFromJsonAsync<JsonElement>();
            }, _config.MaxRetries, 1.0, _logger);

            var answer = response
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "无法生成答案";

            _logger?.LogInformation("答案生成完成");
            return answer;
        }
    }

    /// <summary>
    /// RAG示例程序入口
    /// </summary>
    public class RagDemoProgram
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("=== RAG系统演示 ===\n");

            try
            {
                // 加载配置
                var config = ConfigValidator.LoadConfigSafe();
                var rag = new SimpleRag(config);

                // 创建示例文档
                await CreateSampleDocumentsAsync();

                // 1. 加载文档
                Console.WriteLine("1. 加载文档...");
                var docPaths = new List<string>
                {
                    "sample_doc1.txt",
                    "sample_doc2.txt"
                };
                await rag.LoadDocumentsAsync(docPaths);
                Console.WriteLine("   文档加载完成\n");

                // 2. 创建向量
                Console.WriteLine("2. 创建向量...");
                await rag.CreateEmbeddingsAsync();
                Console.WriteLine("   向量创建完成\n");

                // 3. 问答示例
                var questions = new[]
                {
                    "C#有哪些特点？",
                    "什么是RAG技术？"
                };

                foreach (var question in questions)
                {
                    Console.WriteLine($"问题: {question}");
                    Console.WriteLine("检索相关文档...");

                    var answer = await rag.GenerateAnswerAsync(question);
                    Console.WriteLine($"回答: {answer}\n");
                }

                Console.WriteLine("RAG演示完成！");

                // 清理示例文档
                CleanupSampleDocuments();
            }
            catch (ConfigurationException ex)
            {
                Console.WriteLine(ErrorMessageFormatter.FormatErrorMessage(ex, "配置加载失败"));
            }
            catch (RagException ex)
            {
                Console.WriteLine(ErrorMessageFormatter.FormatErrorMessage(ex, "RAG系统错误"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"未预期的错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 创建示例文档
        /// </summary>
        private static async Task CreateSampleDocumentsAsync()
        {
            var doc1 = @"C#是一种现代的、面向对象的编程语言。
它由微软开发，是.NET平台的主要语言。
C#具有类型安全、垃圾回收、异步编程等特点。
它广泛应用于桌面应用、Web应用和游戏开发。";

            var doc2 = @"RAG（检索增强生成）是一种结合信息检索和文本生成的技术。
它通过从外部知识库中检索相关信息，然后将这些信息提供给大模型。
RAG可以有效降低大模型的幻觉问题，提高回答的准确性。
RAG系统通常包括文档加载、向量化、检索和生成四个步骤。";

            await File.WriteAllTextAsync("sample_doc1.txt", doc1, Encoding.UTF8);
            await File.WriteAllTextAsync("sample_doc2.txt", doc2, Encoding.UTF8);
        }

        /// <summary>
        /// 清理示例文档
        /// </summary>
        private static void CleanupSampleDocuments()
        {
            try
            {
                if (File.Exists("sample_doc1.txt"))
                    File.Delete("sample_doc1.txt");
                if (File.Exists("sample_doc2.txt"))
                    File.Delete("sample_doc2.txt");
            }
            catch
            {
                // 忽略清理错误
            }
        }
    }
}
