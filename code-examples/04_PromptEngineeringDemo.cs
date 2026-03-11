using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AITrainingDemo
{
    /// <summary>
    /// 提示词工程演示类
    /// 展示各种提示词技巧和最佳实践
    /// </summary>
    public class PromptEngineeringDemo
    {
        private readonly HttpClient _httpClient;
        private readonly ApiConfig _config;
        private readonly ILogger? _logger;

        public PromptEngineeringDemo(ApiConfig config, ILogger? logger = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        /// <summary>
        /// 调用LLM API
        /// </summary>
        private async Task<string> CallLlmAsync(string prompt, double temperature = 0.7)
        {
            var requestBody = new
            {
                model = "Qwen/Qwen2.5-7B-Instruct",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature,
                max_tokens = 2000
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_config.OpenAiApiKey}");

            var apiUrl = string.IsNullOrEmpty(_config.BaseUrl)
                ? "https://api.openai.com/v1/chat/completions"
                : $"{_config.BaseUrl}/v1/chat/completions";

            var response = await _httpClient.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            var jsonDoc = JsonDocument.Parse(responseBody);
            return jsonDoc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";
        }

        /// <summary>
        /// 演示1：清晰明确的指令
        /// </summary>
        public async Task DemonstrateClearInstructionsAsync()
        {
            Console.WriteLine("\n=== 演示1：清晰明确的指令 ===\n");

            // 不好的示例
            Console.WriteLine("❌ 不好的提示词：");
            var badPrompt = "写点关于AI的东西";
            Console.WriteLine($"提示词: \"{badPrompt}\"\n");
            
            var badResponse = await CallLlmAsync(badPrompt);
            Console.WriteLine($"回答: {badResponse.Substring(0, Math.Min(200, badResponse.Length))}...\n");

            // 好的示例
            Console.WriteLine("✅ 好的提示词：");
            var goodPrompt = @"请写一篇300字的文章，介绍人工智能在医疗领域的三个主要应用场景。
要求：
- 面向非技术读者
- 包含具体案例
- 语言通俗易懂";
            Console.WriteLine($"提示词:\n{goodPrompt}\n");
            
            var goodResponse = await CallLlmAsync(goodPrompt);
            Console.WriteLine($"回答:\n{goodResponse}\n");
        }

        /// <summary>
        /// 演示2：提供上下文
        /// </summary>
        public async Task DemonstrateContextAsync()
        {
            Console.WriteLine("\n=== 演示2：提供上下文 ===\n");

            var promptWithContext = @"我在开发一个C#的Web API项目，使用.NET 6和Entity Framework Core。

问题：当用户尝试更新个人资料时，系统抛出NullReferenceException。

错误信息：
Object reference not set to an instance of an object.
at UserController.UpdateProfile(UserDto dto)

相关代码：
public async Task<IActionResult> UpdateProfile(UserDto dto)
{
    var user = await _context.Users.FindAsync(dto.Id);
    user.Name = dto.Name; // 这里抛出异常
    await _context.SaveChangesAsync();
    return Ok();
}

请帮我分析可能的原因并提供修复方案。";

            Console.WriteLine($"提示词:\n{promptWithContext}\n");
            
            var response = await CallLlmAsync(promptWithContext);
            Console.WriteLine($"回答:\n{response}\n");
        }

        /// <summary>
        /// 演示3：Few-Shot学习
        /// </summary>
        public async Task DemonstrateFewShotAsync()
        {
            Console.WriteLine("\n=== 演示3：Few-Shot学习 ===\n");

            // Zero-Shot
            Console.WriteLine("--- Zero-Shot（无示例） ---");
            var zeroShotPrompt = @"将以下句子翻译成正式的商务英语：
""咱们明天见个面聊聊这事儿吧""";
            Console.WriteLine($"提示词:\n{zeroShotPrompt}\n");
            
            var zeroShotResponse = await CallLlmAsync(zeroShotPrompt);
            Console.WriteLine($"回答: {zeroShotResponse}\n");

            // Few-Shot
            Console.WriteLine("--- Few-Shot（多示例） ---");
            var fewShotPrompt = @"将以下句子翻译成正式的商务英语。

示例1：
输入：""咱们下周碰个头""
输出：""Let's schedule a meeting next week.""

示例2：
输入：""这事儿得赶紧办""
输出：""This matter requires immediate attention.""

示例3：
输入：""老板说这个方案不行""
输出：""The management has declined this proposal.""

现在翻译：
""咱们明天见个面聊聊这事儿吧""";
            Console.WriteLine($"提示词:\n{fewShotPrompt}\n");
            
            var fewShotResponse = await CallLlmAsync(fewShotPrompt);
            Console.WriteLine($"回答: {fewShotResponse}\n");
        }

        /// <summary>
        /// 演示4：思维链（Chain of Thought）
        /// </summary>
        public async Task DemonstrateChainOfThoughtAsync()
        {
            Console.WriteLine("\n=== 演示4：思维链（Chain of Thought） ===\n");

            // 直接提问
            Console.WriteLine("--- 直接提问 ---");
            var directPrompt = "一个商店有23个苹果，卖出了17个，又进货了35个，现在有多少个？";
            Console.WriteLine($"提示词: {directPrompt}\n");
            
            var directResponse = await CallLlmAsync(directPrompt);
            Console.WriteLine($"回答: {directResponse}\n");

            // 思维链提示
            Console.WriteLine("--- 思维链提示 ---");
            var cotPrompt = @"一个商店有23个苹果，卖出了17个，又进货了35个，现在有多少个？

请一步步思考：
1. 首先计算卖出后剩余的数量
2. 然后加上新进货的数量
3. 最后给出答案";
            Console.WriteLine($"提示词:\n{cotPrompt}\n");
            
            var cotResponse = await CallLlmAsync(cotPrompt);
            Console.WriteLine($"回答:\n{cotResponse}\n");
        }

        /// <summary>
        /// 演示5：角色扮演
        /// </summary>
        public async Task DemonstrateRolePlayingAsync()
        {
            Console.WriteLine("\n=== 演示5：角色扮演 ===\n");

            var rolePrompt = @"你是一位有15年经验的高级软件架构师，擅长微服务架构和云原生技术。

请评估以下系统设计方案，并提出改进建议：

设计方案：
- 单体应用部署在一台服务器上
- 所有功能模块耦合在一起
- 使用传统的关系型数据库
- 没有缓存机制
- 没有负载均衡

请从架构师的角度给出专业建议。";

            Console.WriteLine($"提示词:\n{rolePrompt}\n");
            
            var response = await CallLlmAsync(rolePrompt);
            Console.WriteLine($"回答:\n{response}\n");
        }

        /// <summary>
        /// 演示6：输出格式控制
        /// </summary>
        public async Task DemonstrateOutputFormatAsync()
        {
            Console.WriteLine("\n=== 演示6：输出格式控制 ===\n");

            // JSON格式
            Console.WriteLine("--- JSON格式输出 ---");
            var jsonPrompt = @"请分析以下用户评论的情感，并以JSON格式返回结果。

评论：""这个产品质量不错，但价格有点贵。""

输出格式：
{
  ""overall_sentiment"": ""positive/negative/neutral"",
  ""sentiment_score"": 0-10,
  ""positive_aspects"": [],
  ""negative_aspects"": [],
  ""summary"": ""简短总结""
}";
            Console.WriteLine($"提示词:\n{jsonPrompt}\n");
            
            var jsonResponse = await CallLlmAsync(jsonPrompt, temperature: 0.3);
            Console.WriteLine($"回答:\n{jsonResponse}\n");

            // Markdown表格
            Console.WriteLine("--- Markdown表格输出 ---");
            var tablePrompt = @"请比较Python和JavaScript的特点，以Markdown表格形式输出。

要求包含以下维度：
- 类型系统
- 主要应用场景
- 性能特点
- 学习难度

格式：
| 特性 | Python | JavaScript |
|------|--------|------------|
| ... | ... | ... |";
            Console.WriteLine($"提示词:\n{tablePrompt}\n");
            
            var tableResponse = await CallLlmAsync(tablePrompt, temperature: 0.3);
            Console.WriteLine($"回答:\n{tableResponse}\n");
        }

        /// <summary>
        /// 演示7：代码生成场景
        /// </summary>
        public async Task DemonstrateCodeGenerationAsync()
        {
            Console.WriteLine("\n=== 演示7：代码生成场景 ===\n");

            var codePrompt = @"请生成一个C#函数，实现以下功能：

功能：验证用户密码强度
要求：
- 至少8个字符
- 包含大小写字母
- 包含数字
- 包含特殊字符

输出要求：
1. 完整的函数代码
2. XML文档注释
3. 返回验证结果和错误信息

代码风格：遵循C#命名规范";

            Console.WriteLine($"提示词:\n{codePrompt}\n");
            
            var response = await CallLlmAsync(codePrompt, temperature: 0.3);
            Console.WriteLine($"回答:\n{response}\n");
        }

        /// <summary>
        /// 演示8：温度参数对比
        /// </summary>
        public async Task DemonstrateTemperatureEffectAsync()
        {
            Console.WriteLine("\n=== 演示8：温度参数对比 ===\n");

            var prompt = "请用一句话描述人工智能。";

            // 低温度（更确定）
            Console.WriteLine("--- 低温度 (0.2) - 更确定、一致 ---");
            Console.WriteLine($"提示词: {prompt}\n");
            var lowTempResponse = await CallLlmAsync(prompt, temperature: 0.2);
            Console.WriteLine($"回答: {lowTempResponse}\n");

            // 中温度（平衡）
            Console.WriteLine("--- 中温度 (0.7) - 平衡 ---");
            var midTempResponse = await CallLlmAsync(prompt, temperature: 0.7);
            Console.WriteLine($"回答: {midTempResponse}\n");

            // 高温度（更创造性）
            Console.WriteLine("--- 高温度 (1.5) - 更创造性、随机 ---");
            var highTempResponse = await CallLlmAsync(prompt, temperature: 1.5);
            Console.WriteLine($"回答: {highTempResponse}\n");
        }
    }

    /// <summary>
    /// 提示词工程演示程序入口
    /// </summary>
    public class PromptEngineeringDemoProgram
    {
        public static async Task RunAsync()
        {
            try
            {
                var config = ConfigValidator.LoadConfigSafe();
                var demo = new PromptEngineeringDemo(config);

                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║   提示词工程演示                       ║");
                Console.WriteLine("╚════════════════════════════════════════╝");

                // 运行所有演示
                await demo.DemonstrateClearInstructionsAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateContextAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateFewShotAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateChainOfThoughtAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateRolePlayingAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateOutputFormatAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateCodeGenerationAsync();
                
                Console.WriteLine("\n" + new string('=', 60) + "\n");
                
                await demo.DemonstrateTemperatureEffectAsync();

                Console.WriteLine("\n所有演示完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ 错误: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"详细信息: {ex.InnerException.Message}");
                }
            }
        }
    }
}
