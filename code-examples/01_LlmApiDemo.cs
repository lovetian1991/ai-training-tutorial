using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AITrainingDemo
{
    /// <summary>
    /// 大模型API调用示例
    /// 演示如何调用OpenAI API，包括基本调用、流式输出和参数调整
    /// </summary>
    public class LlmApiDemo
    {
        private readonly ApiConfig _config;
        private readonly HttpClient _httpClient;
        private readonly ILogger? _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">API配置</param>
        /// <param name="logger">日志记录器（可选）</param>
        public LlmApiDemo(ApiConfig config, ILogger? logger = null)
        {
            _config = config;
            _logger = logger;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(config.Timeout)
            };

            // 设置API密钥
            if (!string.IsNullOrEmpty(config.OpenAiApiKey))
            {
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.OpenAiApiKey}");
            }
        }

        /// <summary>
        /// 调用大模型API（基本示例）
        /// </summary>
        /// <param name="prompt">输入提示词</param>
        /// <param name="model">模型名称，默认Qwen/Qwen2.5-7B-Instruct</param>
        /// <param name="temperature">温度参数，控制随机性，默认0.7</param>
        /// <param name="maxTokens">最大生成token数，默认1000</param>
        /// <returns>模型生成的文本</returns>
        public async Task<string> CallLlmAsync(
            string prompt,
            string model = "Qwen/Qwen2.5-7B-Instruct",
            float temperature = 0.7f,
            int maxTokens = 1000)
        {
            try
            {
                _logger?.LogInformation($"调用大模型API: model={model}, temperature={temperature}");

                // 构建请求体
                var requestBody = new
                {
                    model = model,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = temperature,
                    max_tokens = maxTokens,
                    stream = false
                };

                // 使用重试机制调用API
                var response = await Utils.RetryWithBackoffAsync(async () =>
                {
                    var apiUrl = string.IsNullOrEmpty(_config.BaseUrl)
                        ? "https://api.openai.com/v1/chat/completions"
                        : $"{_config.BaseUrl}/v1/chat/completions";

                    var httpResponse = await _httpClient.PostAsJsonAsync(apiUrl, requestBody);

                    if (!httpResponse.IsSuccessStatusCode)
                    {
                        var errorContent = await httpResponse.Content.ReadAsStringAsync();
                        _logger?.LogError($"API错误响应: StatusCode={httpResponse.StatusCode}, Content={errorContent}");
                        Console.WriteLine($"API错误详情: {httpResponse.StatusCode}");
                        Console.WriteLine($"错误内容: {errorContent}");
                        throw new ApiException(
                            $"API调用失败: {httpResponse.StatusCode}, {errorContent}");
                    }

                    return await httpResponse.Content.ReadFromJsonAsync<JsonElement>();
                }, _config.MaxRetries, 1.0, _logger);

                // 解析响应
                var content = response
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                _logger?.LogInformation("API调用成功");
                return content ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"API调用失败: {ex.Message}");
                throw new ApiException("大模型API调用失败", ex);
            }
        }

        /// <summary>
        /// 流式调用大模型API
        /// 逐步返回生成的内容，适合实时显示
        /// </summary>
        /// <param name="prompt">输入提示词</param>
        /// <param name="model">模型名称，默认Qwen/Qwen2.5-7B-Instruct</param>
        /// <returns>异步枚举，逐步返回生成的文本片段</returns>
        public async IAsyncEnumerable<string> StreamLlmResponseAsync(
            string prompt,
            string model = "Qwen/Qwen2.5-7B-Instruct")
        {
            _logger?.LogInformation($"流式调用大模型API: model={model}");

            // 构建请求体
            var requestBody = new
            {
                model = model,
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                stream = true
            };

            var apiUrl = string.IsNullOrEmpty(_config.BaseUrl)
                ? "https://api.openai.com/v1/chat/completions"
                : $"{_config.BaseUrl}/v1/chat/completions";

            var request = new HttpRequestMessage(HttpMethod.Post, apiUrl)
            {
                Content = JsonContent.Create(requestBody)
            };

            using var response = await _httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new ApiException($"流式API调用失败: {response.StatusCode}, {errorContent}");
            }

            // 读取流式响应
            using var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new System.IO.StreamReader(stream);

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: "))
                    continue;

                var data = line.Substring(6); // 移除 "data: " 前缀
                if (data == "[DONE]")
                    break;

                // 解析JSON并提取内容
                var text = ParseStreamChunk(data);
                if (!string.IsNullOrEmpty(text))
                {
                    yield return text;
                }
            }

            _logger?.LogInformation("流式API调用完成");
        }

        /// <summary>
        /// 解析流式响应的数据块
        /// </summary>
        private string ParseStreamChunk(string data)
        {
            try
            {
                var json = JsonDocument.Parse(data);
                var delta = json.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("delta");

                if (delta.TryGetProperty("content", out var content))
                {
                    return content.GetString() ?? string.Empty;
                }
            }
            catch (JsonException)
            {
                // 忽略JSON解析错误
            }

            return string.Empty;
        }

        /// <summary>
        /// 演示不同Temperature参数的效果
        /// </summary>
        /// <param name="prompt">输入提示词</param>
        public async Task DemonstrateTemperatureAsync(string prompt)
        {
            Console.WriteLine("=== Temperature参数演示 ===\n");

            var temperatures = new[] { 0.0f, 0.7f, 1.5f };

            foreach (var temp in temperatures)
            {
                Console.WriteLine($"Temperature = {temp}:");
                try
                {
                    var response = await CallLlmAsync(prompt, temperature: temp, maxTokens: 100);
                    Console.WriteLine(response);
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"错误: {ex.Message}\n");
                }
            }
        }

        /// <summary>
        /// 演示流式输出
        /// </summary>
        /// <param name="prompt">输入提示词</param>
        public async Task DemonstrateStreamingAsync(string prompt)
        {
            Console.WriteLine("=== 流式输出演示 ===\n");
            Console.Write("AI: ");

            try
            {
                await foreach (var chunk in StreamLlmResponseAsync(prompt))
                {
                    Console.Write(chunk);
                    await Task.Delay(10); // 模拟打字效果
                }
                Console.WriteLine("\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n错误: {ex.Message}\n");
            }
        }
    }

    /// <summary>
    /// 示例程序入口
    /// </summary>
    public class LlmDemoProgram
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("=== 大模型API调用示例 ===\n");

            try
            {
                // 加载配置
                var config = ConfigValidator.LoadConfigSafe();
                var demo = new LlmApiDemo(config);

                // 示例1：基本调用
                Console.WriteLine("示例1：基本API调用\n");
                var prompt1 = "用一句话解释什么是人工智能";
                var response1 = await demo.CallLlmAsync(prompt1);
                Console.WriteLine($"问题: {prompt1}");
                Console.WriteLine($"回答: {response1}\n");

                // 示例2：Temperature参数演示
                var prompt2 = "写一个关于春天的诗句";
                await demo.DemonstrateTemperatureAsync(prompt2);

                // 示例3：流式输出
                var prompt3 = "介绍一下C#编程语言的特点";
                await demo.DemonstrateStreamingAsync(prompt3);

                Console.WriteLine("所有示例执行完成！");
            }
            catch (ConfigurationException ex)
            {
                Console.WriteLine(ErrorMessageFormatter.FormatErrorMessage(ex, "配置加载失败"));
            }
            catch (ApiException ex)
            {
                Console.WriteLine(ErrorMessageFormatter.FormatErrorMessage(ex, "API调用失败"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"未预期的错误: {ex.Message}");
            }
        }
    }
}
