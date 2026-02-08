using System.ClientModel;
using System.Security.Authentication;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using OpenAI;


// busca credenciais de configuração usando User Secrets
IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var credential = new ApiKeyCredential(config["GitHubModels:Token"] ?? throw new InvalidCredentialException("Missing configuration: GitHubModels:Token."));
var options = new OpenAIClientOptions()
{
    Endpoint = new Uri("https://models.github.ai/inference")
};
var model = "openai/gpt-4o-mini";
//Cria o chat client
//IChatClient client = new OpenAIClient(credential, options).GetChatClient(model).AsIChatClient();

#region Patio analisis prompt

// foreach(var imagePath in Directory.GetFiles("Images", "*.png"))
// {
//     var name = Path.GetFileNameWithoutExtension(imagePath);
//     var message = new ChatMessage(ChatRole.User, $$"""
//         Analyze the image and determine if there are any dogs present and the image name{{name}}.
//         """);

//     /* Se quiser por exemplo um json struturado como resposta
//     var message = new ChatMessage(ChatRole.User, $$"""
//         Extract information from this image from camera {{name}}.
        
//             Respond with a JSON object in this form: {
//             "Status": string // One of these values: "NoDog", "DogPresent", "Unclear",
//             "DogCount": number
//         }
//         """);
//     */

//     message.Contents.Add(new DataContent(File.ReadAllBytes(imagePath), "image/png"));
//     var response = await client.GetResponseAsync<PatioCamResult>([message]);
//     if(response.TryGetResult(out var result))
//     {
//         Console.WriteLine($"{name} status: {result.Status}, dog count: {result.DogCount}");
//     }
// }

#endregion

#region Image Recognition Prompt

// var promptDescribe = "Describe the image";
// var promptAnalyze = "Analyze the image and answer the following question: Are someone or any animals inside the pool?";

// string systemPrompt = "You are an assistant for image recognition. You will be given an image and a prompt, and you will provide a detailed description of the image based on the prompt.";
// var userPrompt = promptAnalyze;

// List<ChatMessage> messages =
// [
//     new ChatMessage(ChatRole.System, systemPrompt),
//     new ChatMessage(ChatRole.User, userPrompt)
// ];

// var imageFileName = "newImage.png";
// string image = Path.Combine(Directory.GetCurrentDirectory(), "Images", imageFileName);

// AIContent aic = new DataContent(File.ReadAllBytes(image), "image/png");
// var message = new ChatMessage(ChatRole.User, [aic]);
// messages.Add(message);

// var response = await client.GetResponseAsync(messages);
// Console.WriteLine($"Prompt: {userPrompt}");
// Console.WriteLine($"Image: {imageFileName}");
// Console.WriteLine($"Response: {response.Messages[0]}");

#endregion

#region Analisis prompt with ollama

IChatClient client =
    new OllamaApiClient(new Uri("http://localhost:11434"), "llava-llama3:8b");
var promptAnalyze = "Please, describe the image and answer the following question: Are someone or any animals inside the pool?";
string systemPrompt = "You are an assistant for image recognition. You will be given an image and a prompt, and you will provide a detailed description of the image based on the prompt.";
var userPrompt = promptAnalyze;
List<ChatMessage> messages =
[
    new ChatMessage(ChatRole.System, systemPrompt),
    new ChatMessage(ChatRole.User, userPrompt),
];
var imageFileName = "newImage.png";
string image = Path.Combine(Directory.GetCurrentDirectory(), "images", imageFileName);
AIContent aic = new DataContent(File.ReadAllBytes(image), "image/png");
var message = new ChatMessage(ChatRole.User, [aic]);

messages.Add(message);

var response = await client.GetResponseAsync(messages);
Console.WriteLine($"Prompt: {userPrompt}");
Console.WriteLine($"Image: {imageFileName}");
Console.WriteLine($"Response: {response.Messages[0]}");

#endregion
class PatioCamResult
{
    public PatioStatus Status { get; set; }
    public int DogCount { get; set; }
    public enum PatioStatus
    {
        NoDogs,
        DogsPresent,
        Unclear
    }
}