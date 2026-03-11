using System;
using System.Collections.Generic;

namespace AITrainingDemo
{
    /// <summary>
    /// 教程代码基础异常类
    /// 所有自定义异常的基类
    /// </summary>
    public class TutorialException : Exception
    {
        public TutorialException(string message) : base(message) { }
        public TutorialException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// API调用错误
    /// 当调用外部API（如OpenAI、Anthropic）失败时抛出
    /// </summary>
    public class ApiException : TutorialException
    {
        public ApiException(string message) : base(message) { }
        public ApiException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// 配置错误
    /// 当配置信息缺失或无效时抛出
    /// </summary>
    public class ConfigurationException : TutorialException
    {
        public ConfigurationException(string message) : base(message) { }
        public ConfigurationException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// RAG系统错误
    /// 当RAG相关操作（文档加载、向量化、检索等）失败时抛出
    /// </summary>
    public class RagException : TutorialException
    {
        public RagException(string message) : base(message) { }
        public RagException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// 智能体错误
    /// 当智能体执行任务失败时抛出
    /// </summary>
    public class AgentException : TutorialException
    {
        public AgentException(string message) : base(message) { }
        public AgentException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// 错误消息格式化器
    /// 用于生成用户友好的错误消息
    /// </summary>
    public static class ErrorMessageFormatter
    {
        /// <summary>
        /// 格式化用户友好的错误消息
        /// </summary>
        /// <param name="error">异常对象</param>
        /// <param name="context">上下文信息</param>
        /// <returns>格式化后的错误消息</returns>
        public static string FormatErrorMessage(Exception error, string context)
        {
            var errorType = error.GetType().Name;

            var errorMessages = new Dictionary<string, string>
            {
                ["ApiException"] =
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
                    "3. 查看日志文件获取详细信息\n",

                ["AgentException"] =
                    "智能体执行错误\n" +
                    $"原因：{error.Message}\n" +
                    "解决方案：\n" +
                    "1. 检查工具定义是否正确\n" +
                    "2. 验证任务描述是否清晰\n" +
                    "3. 查看执行日志了解详情\n"
            };

            var message = errorMessages.ContainsKey(errorType)
                ? errorMessages[errorType]
                : $"错误：{error.Message}";

            return $"\n{new string('=', 50)}\n{context}\n{message}{new string('=', 50)}\n";
        }
    }
}
