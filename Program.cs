using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

var builder = Kernel.CreateBuilder();

// 使用 GitHub Models 提供的 Azure 终结点
string endpoint = "https://models.inference.ai.azure.com";
string modelId = "gpt-4o"; // 确保名称与 GitHub Marketplace 一致
string githubPat = "temp";

// 配置服务
builder.AddOpenAIChatCompletion(
    modelId: modelId,
    apiKey: githubPat,
    // 关键点：必须重定向到 GitHub 的代理地址
    endpoint: new Uri(endpoint)
);

var kernel = builder.Build();

// 2. 获取聊天完成服务实例
var chatService = kernel.GetRequiredService<IChatCompletionService>();

// 3. 创建聊天历史记录对象（用于保存上下文）
ChatHistory history = new ChatHistory("你是一个友好的助手。");

Console.WriteLine("机器人已就绪（输入 'exit' 退出）");

while (true)
{
    Console.Write("User > ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.ToLower() == "exit") break;

    // 将用户输入加入历史
    history.AddUserMessage(input);

    // 4. 发送整个历史记录获取响应
    var response = await chatService.GetChatMessageContentAsync(history);

    // 将 AI 的回复也加入历史
    history.AddAssistantMessage(response.Content!);

    Console.WriteLine($"AI > {response.Content}");
    Console.WriteLine("--------------------------------------------------");
}
