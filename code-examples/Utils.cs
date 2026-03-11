using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace AITrainingDemo
{
    /// <summary>
    /// 通用工具类
    /// 提供重试机制、错误处理等通用功能
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// 带指数退避的重试机制
        /// 当操作失败时，会自动重试，每次重试之间的等待时间呈指数增长
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="func">要执行的异步操作</param>
        /// <param name="maxRetries">最大重试次数，默认3次</param>
        /// <param name="initialDelaySeconds">初始延迟时间（秒），默认1秒</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <returns>操作的返回值</returns>
        /// <exception cref="Exception">所有重试都失败后，抛出最后一次的异常</exception>
        public static async Task<T> RetryWithBackoffAsync<T>(
            Func<Task<T>> func,
            int maxRetries = 3,
            double initialDelaySeconds = 1.0,
            ILogger? logger = null)
        {
            Exception? lastException = null;

            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    return await func();
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt == maxRetries - 1)
                    {
                        // 最后一次尝试失败，抛出异常
                        throw;
                    }

                    // 计算指数退避延迟时间
                    var delay = TimeSpan.FromSeconds(initialDelaySeconds * Math.Pow(2, attempt));
                    logger?.LogWarning(
                        $"尝试 {attempt + 1}/{maxRetries} 失败: {ex.Message}. " +
                        $"将在 {delay.TotalSeconds:F1} 秒后重试...");

                    await Task.Delay(delay);
                }
            }

            // 理论上不会执行到这里
            throw new InvalidOperationException(
                "重试逻辑意外失败",
                lastException);
        }

        /// <summary>
        /// 带指数退避的重试机制（无返回值版本）
        /// </summary>
        /// <param name="action">要执行的异步操作</param>
        /// <param name="maxRetries">最大重试次数，默认3次</param>
        /// <param name="initialDelaySeconds">初始延迟时间（秒），默认1秒</param>
        /// <param name="logger">日志记录器（可选）</param>
        public static async Task RetryWithBackoffAsync(
            Func<Task> action,
            int maxRetries = 3,
            double initialDelaySeconds = 1.0,
            ILogger? logger = null)
        {
            await RetryWithBackoffAsync(async () =>
            {
                await action();
                return true; // 返回一个占位值
            }, maxRetries, initialDelaySeconds, logger);
        }

        /// <summary>
        /// 格式化异常消息为用户友好的格式
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="context">上下文信息</param>
        /// <returns>格式化后的错误消息</returns>
        public static string FormatErrorMessage(Exception ex, string context)
        {
            var separator = new string('=', 50);
            return $"\n{separator}\n{context}\n错误：{ex.Message}\n{separator}\n";
        }

        /// <summary>
        /// 安全地执行操作，捕获异常并返回默认值
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="func">要执行的操作</param>
        /// <param name="defaultValue">发生异常时返回的默认值</param>
        /// <param name="logger">日志记录器（可选）</param>
        /// <returns>操作的返回值，或默认值</returns>
        public static async Task<T> TryExecuteAsync<T>(
            Func<Task<T>> func,
            T defaultValue,
            ILogger? logger = null)
        {
            try
            {
                return await func();
            }
            catch (Exception ex)
            {
                logger?.LogError($"操作执行失败: {ex.Message}");
                return defaultValue;
            }
        }
    }
}
