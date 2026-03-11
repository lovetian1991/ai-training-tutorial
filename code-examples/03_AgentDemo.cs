using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

//api 参考https://inference.readthedocs.io/zh-cn/latest/models/model_abilities/tools.html
namespace AITrainingDemo
{
    /// <summary>
    /// 工具基类
    /// 所有工具都需要继承此类
    /// </summary>
    public abstract class Tool
    {
        /// <summary>
        /// 工具名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 工具描述，帮助大模型理解工具的用途
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 执行工具
        /// </summary>
        /// <param name="parameters">工具参数</param>
        /// <returns>执行结果</returns>
        public abstract Task<string> ExecuteAsync(Dictionary<string, object> parameters);
    }

    /// <summary>
    /// 计算器工具
    /// 用于执行数学计算
    /// </summary>
    public class CalculatorTool : Tool
    {
        public CalculatorTool()
        {
            Name = "calculator";
            Description = "执行数学计算，支持加减乘除和括号。输入格式：{\"expression\": \"1 + 2 * 3\"}";
        }

        public override Task<string> ExecuteAsync(Dictionary<string, object> parameters)
        {
            try
            {
                if (!parameters.ContainsKey("expression"))
                {
                    return Task.FromResult("错误：缺少expression参数");
                }

                var expression = parameters["expression"].ToString() ?? "";
                var result = EvaluateExpression(expression);
                return Task.FromResult(result.ToString());
            }
            catch (Exception ex)
            {
                return Task.FromResult($"计算错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 简单的表达式求值（仅支持基本运算）
        /// </summary>
        private double EvaluateExpression(string expression)
        {
            // 移除空格
            expression = expression.Replace(" ", "");

            // 使用DataTable.Compute进行计算（简化实现）
            var table = new System.Data.DataTable();
            var result = table.Compute(expression, "");
            return Convert.ToDouble(result);
        }
    }

    /// <summary>
    /// 搜索工具（模拟）
    /// 实际应用中可以调用真实的搜索API
    /// </summary>
    public class SearchTool : Tool
    {
        public SearchTool()
        {
            Name = "search";
            Description = "搜索信息。输入格式：{\"query\": \"搜索关键词\"}";
        }

        public override Task<string> ExecuteAsync(Dictionary<string, object> parameters)
        {
            if (!parameters.ContainsKey("query"))
            {
                return Task.FromResult("错误：缺少query参数");
            }

            var query = parameters["query"].ToString() ?? "";

            // 模拟搜索结果
            var mockResults = new Dictionary<string, string>
            {
                ["C#"] = "C#是微软开发的面向对象编程语言，广泛用于.NET开发",
                ["RAG"] = "RAG是检索增强生成技术，结合信息检索和文本生成",
                ["AI"] = "人工智能是计算机科学的一个分支，致力于创建智能机器"
            };

            foreach (var key in mockResults.Keys)
            {
                if (query.Contains(key, StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(mockResults[key]);
                }
            }

            return Task.FromResult($"未找到关于'{query}'的信息");
        }
    }

    /// <summary>
    /// 简单智能体实现
    /// 使用ReAct模式执行任务
    /// </summary>
    public class SimpleAgent
    {
        private readonly ApiConfig _config;
        private readonly HttpClient _httpClient;
        private readonly ILogger? _logger;
        private readonly Dictionary<string, Tool> _tools = new();
        private readonly List<string> _history = new();

        /// <summary>
        /// 构造函数
        /// </summary>
        public SimpleAgent(ApiConfig config, ILogger? logger = null)
        {
            _config = config;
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
        /// 注册工具
        /// </summary>
        public void RegisterTool(Tool tool)
        {
            _tools[tool.Name] = tool;
            _logger?.LogInformation($"已注册工具: {tool.Name}");
        }

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="task">任务描述</param>
        /// <param name="maxIterations">最大迭代次数</param>
        /// <returns>任务结果</returns>
        public async Task<string> RunAsync(string task, int maxIterations = 5)
        {
            _logger?.LogInformation($"开始执行任务: {task}");
            _history.Clear();
            _history.Add($"Task: {task}");

            for (int i = 0; i < maxIterations; i++)
            {
                Console.WriteLine($"\n=== Iteration {i + 1} ===");

                // 推理下一步行动
                var thought = await ReasonAsync(task, _history);
                Console.WriteLine($"Thought: {thought}");
                _history.Add($"Thought: {thought}");

                // 解析行动
                var (action, actionInput) = ParseAction(thought);

                if (action == "finish")
                {
                    Console.WriteLine($"\nFinal Answer: {actionInput}");
                    return actionInput;
                }

                // 执行行动
                Console.WriteLine($"Action: {action}");
                Console.WriteLine($"Input: {actionInput}");

                var observation = await ActAsync(action, actionInput);
                Console.WriteLine($"Observation: {observation}");
                _history.Add($"Action: {action}");
                _history.Add($"Input: {actionInput}");
                _history.Add($"Observation: {observation}");
            }

            throw new AgentException($"达到最大迭代次数({maxIterations})，任务未完成");
        }

        /// <summary>
        /// 推理下一步行动
        /// </summary>
        private async Task<string> ReasonAsync(string task, List<string> history)
        {
            // 构建提示词
            var toolDescriptions = string.Join("\n", _tools.Values.Select(t =>
                $"- {t.Name}: {t.Description}"));

            var historyText = string.Join("\n", history);

            var prompt = $@"你是一个智能助手，可以使用以下工具来完成任务：

{toolDescriptions}
- finish: 完成任务并返回最终答案

使用ReAct模式思考和行动：
1. Thought: 分析当前情况，决定下一步
2. Action: 选择一个工具
3. Input: 工具的输入参数（JSON格式）

历史记录：
{historyText}

请给出你的下一步思考和行动。格式如下：
Thought: [你的思考]
Action: [工具名称]
Input: [JSON格式的参数]

如果任务已完成，使用：
Thought: [总结]
Action: finish
Input: [最终答案]";

            var requestBody = new
            {
                model = "Qwen/Qwen2.5-7B-Instruct",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.3f,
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
                    throw new ApiException("推理失败");
                }

                return await httpResponse.Content.ReadFromJsonAsync<JsonElement>();
            }, _config.MaxRetries, 1.0, _logger);

            var content = response
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            return content;
        }

        /// <summary>
        /// 解析行动
        /// </summary>
        private (string action, string input) ParseAction(string thought)
        {
            try
            {
                // 简单的解析逻辑
                var lines = thought.Split('\n');
                string action = "";
                string input = "";

                foreach (var line in lines)
                {
                    if (line.StartsWith("Action:", StringComparison.OrdinalIgnoreCase))
                    {
                        action = line.Substring(7).Trim();
                    }
                    else if (line.StartsWith("Input:", StringComparison.OrdinalIgnoreCase))
                    {
                        input = line.Substring(6).Trim();
                    }
                }

                return (action, input);
            }
            catch
            {
                return ("finish", "解析失败");
            }
        }

        /// <summary>
        /// 执行行动
        /// </summary>
        private async Task<string> ActAsync(string action, string actionInput)
        {
            if (!_tools.ContainsKey(action))
            {
                return $"错误：未知的工具 '{action}'";
            }

            try
            {
                // 解析JSON参数
                var parameters = new Dictionary<string, object>();
                if (!string.IsNullOrWhiteSpace(actionInput))
                {
                    var json = JsonDocument.Parse(actionInput);
                    foreach (var property in json.RootElement.EnumerateObject())
                    {
                        parameters[property.Name] = property.Value.ToString();
                    }
                }

                // 执行工具
                var result = await _tools[action].ExecuteAsync(parameters);
                return result;
            }
            catch (Exception ex)
            {
                return $"执行错误: {ex.Message}";
            }
        }
    }

    /// <summary>
    /// 智能体示例程序入口
    /// </summary>
    public class AgentDemoProgram
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("=== 智能体演示 ===\n");

            try
            {
                // 加载配置
                var config = ConfigValidator.LoadConfigSafe();
                var agent = new SimpleAgent(config);

                // 注册工具
                agent.RegisterTool(new CalculatorTool());
                agent.RegisterTool(new SearchTool());

                Console.WriteLine("已注册工具: calculator, search\n");

                // 示例任务
                var tasks = new[]
                {
                    "计算 (15 + 27) * 3 的结果",
                    "搜索关于C#的信息"
                };

                foreach (var task in tasks)
                {
                    Console.WriteLine($"\n{'='*50}");
                    Console.WriteLine($"任务: {task}");
                    Console.WriteLine($"{'='*50}");

                    try
                    {
                        var result = await agent.RunAsync(task, maxIterations: 5);
                        Console.WriteLine($"\n✓ 任务完成");
                    }
                    catch (AgentException ex)
                    {
                        Console.WriteLine($"\n✗ 任务失败: {ex.Message}");
                    }
                }

                Console.WriteLine("\n所有演示完成！");
            }
            catch (ConfigurationException ex)
            {
                Console.WriteLine(ErrorMessageFormatter.FormatErrorMessage(ex, "配置加载失败"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"未预期的错误: {ex.Message}");
            }
        }
    }
}
