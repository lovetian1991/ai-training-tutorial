using System;
using System.Threading.Tasks;

namespace AITrainingDemo
{
    /// <summary>
    /// 程序主入口
    /// </summary>
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║   AI技术培训教程 - 代码示例           ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            if (args.Length == 0)
            {
                ShowHelp();
                return;
            }

            var command = args[0].ToLower();

            try
            {
                switch (command)
                {
                    case "llm":
                        await LlmDemoProgram.RunAsync();
                        break;

                    case "prompt":
                        await PromptEngineeringDemoProgram.RunAsync();
                        break;

                    case "rag":
                        await RagDemoProgram.RunAsync();
                        break;

                    case "agent":
                        await AgentDemoProgram.RunAsync();
                        break;

                    case "help":
                    case "-h":
                    case "--help":
                        ShowHelp();
                        break;

                    default:
                        Console.WriteLine($"未知命令: {command}");
                        Console.WriteLine("使用 'dotnet run -- help' 查看帮助\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n程序执行出错: {ex.Message}");
                Console.WriteLine($"详细信息: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// 显示帮助信息
        /// </summary>
        static void ShowHelp()
        {
            Console.WriteLine("使用方法:");
            Console.WriteLine("  dotnet run -- <command>\n");

            Console.WriteLine("可用命令:");
            Console.WriteLine("  llm     - 运行大模型API调用示例");
            Console.WriteLine("            演示基本调用、流式输出和参数调整\n");

            Console.WriteLine("  prompt  - 运行提示词工程示例");
            Console.WriteLine("            演示各种提示词技巧和最佳实践\n");

            Console.WriteLine("  rag     - 运行RAG系统示例");
            Console.WriteLine("            演示文档加载、向量化、检索和生成\n");

            Console.WriteLine("  agent   - 运行智能体示例");
            Console.WriteLine("            演示ReAct模式和工具调用\n");

            Console.WriteLine("  help    - 显示此帮助信息\n");

            Console.WriteLine("示例:");
            Console.WriteLine("  dotnet run -- llm");
            Console.WriteLine("  dotnet run -- prompt");
            Console.WriteLine("  dotnet run -- rag");
            Console.WriteLine("  dotnet run -- agent\n");

            Console.WriteLine("配置:");
            Console.WriteLine("  本教程已配置硅基流动平台API，可直接运行。");
            Console.WriteLine("  如需使用其他API，请设置环境变量：");
            Console.WriteLine("  $env:OPENAI_API_KEY=\"your_api_key_here\"  (PowerShell)");
            Console.WriteLine("  $env:API_BASE_URL=\"https://your-api-url.com\"");
            Console.WriteLine("  set OPENAI_API_KEY=your_api_key_here      (CMD)");
            Console.WriteLine("  export OPENAI_API_KEY=\"your_api_key_here\"  (Bash)\n");

            Console.WriteLine("更多信息:");
            Console.WriteLine("  查看 README.md 文件获取详细说明");
            Console.WriteLine("  查看 ../tutorial/ 目录获取教程文档\n");
        }
    }
}
