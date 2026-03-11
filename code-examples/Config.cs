using System;

namespace AITrainingDemo
{
    /// <summary>
    /// API配置管理类
    /// 用于管理大模型API的配置信息，包括API密钥、超时设置等
    /// </summary>
    public class ApiConfig
    {
        /// <summary>
        /// OpenAI API密钥
        /// </summary>
        public string? OpenAiApiKey { get; set; }

        /// <summary>
        /// Anthropic API密钥
        /// </summary>
        public string? AnthropicApiKey { get; set; }

        /// <summary>
        /// API基础URL（可选，用于自定义端点）
        /// </summary>
        public string? BaseUrl { get; set; }

        /// <summary>
        /// API请求超时时间（秒）
        /// </summary>
        public int Timeout { get; set; } = 30;

        /// <summary>
        /// API请求失败时的最大重试次数
        /// </summary>
        public int MaxRetries { get; set; } = 3;

        /// <summary>
        /// 从环境变量加载配置
        /// </summary>
        /// <returns>配置对象</returns>
        public static ApiConfig LoadFromEnvironment()
        {
            // 优先从环境变量读取，如果没有则使用默认值（硅基流动平台）
            var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL");

            return new ApiConfig
            {
                OpenAiApiKey = !string.IsNullOrEmpty(apiKey) 
                    ? apiKey 
                    : "sk-sxyzkhvkgqrtrygatpzfjhybsxrzykzetimhcrrdcitwufrj",
                AnthropicApiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY"),
                BaseUrl = !string.IsNullOrEmpty(baseUrl) 
                    ? baseUrl 
                    : "https://api.siliconflow.cn",
                Timeout = int.TryParse(Environment.GetEnvironmentVariable("API_TIMEOUT"), out var timeout)
                    ? timeout : 30,
                MaxRetries = int.TryParse(Environment.GetEnvironmentVariable("API_MAX_RETRIES"), out var retries)
                    ? retries : 3
            };
        }
    }

    /// <summary>
    /// 配置验证器
    /// 用于验证配置的有效性
    /// </summary>
    public static class ConfigValidator
    {
        /// <summary>
        /// 验证配置有效性
        /// </summary>
        /// <param name="config">要验证的配置对象</param>
        /// <exception cref="ConfigurationException">配置无效时抛出</exception>
        public static void ValidateConfig(ApiConfig config)
        {
            if (string.IsNullOrEmpty(config.OpenAiApiKey) &&
                string.IsNullOrEmpty(config.AnthropicApiKey))
            {
                throw new ConfigurationException(
                    "缺少API密钥。请设置 OPENAI_API_KEY 或 ANTHROPIC_API_KEY 环境变量");
            }

            if (config.Timeout <= 0)
            {
                throw new ConfigurationException($"无效的超时时间值: {config.Timeout}");
            }

            if (config.MaxRetries < 0)
            {
                throw new ConfigurationException($"无效的最大重试次数值: {config.MaxRetries}");
            }
        }

        /// <summary>
        /// 安全加载配置
        /// 如果配置无效，将打印错误信息并退出程序
        /// </summary>
        /// <returns>有效的配置对象</returns>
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
                Console.WriteLine("\n示例（PowerShell）：");
                Console.WriteLine("$env:OPENAI_API_KEY=\"your_api_key_here\"");
                Environment.Exit(1);
                throw; // 不会执行到这里
            }
        }
    }
}
