using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;

// Setup
Console.Write("Enter Azure OpenAI API key: ");
string apiKey = Console.ReadLine()!;

AzureOpenAIClient azureClient = new(
	new Uri("https://hakenswedenoai.openai.azure.com/"),
	new AzureKeyCredential(apiKey));

IChatClient chatClient = azureClient
	.GetChatClient("gpt-image-1.5")
	.AsIChatClient();

// Ask for input image path
Console.Write("Enter path to input photo: ");
string inputImagePath = Console.ReadLine()!;

if (!File.Exists(inputImagePath))
{
	Console.WriteLine("File not found!");
	return;
}

// Read input image
byte[] imageBytes = await File.ReadAllBytesAsync(inputImagePath);
string mediaType = Path.GetExtension(inputImagePath).ToLowerInvariant() switch
{
	".jpg" or ".jpeg" => "image/jpeg",
	".png" => "image/png",
	".gif" => "image/gif",
	".webp" => "image/webp",
	_ => "image/png"
};

string prompt = """
	This is a photo of a person. Based on their current appearance,
	generate a realistic photo showing how this person will probably look at the age of 80.
	Maintain their recognizable facial features but add natural aging effects:
	wrinkles, age spots, gray/white hair, slightly sagging skin,
	and other typical signs of aging. The result should be a single realistic photograph.
	""";

Console.WriteLine();
Console.WriteLine("Generating aged version of the person...");

// Send image + text instructions, get transformed image
var response = await chatClient.GetResponseAsync(
[
	new ChatMessage(ChatRole.User,
	[
		new DataContent(imageBytes, mediaType),
		new TextContent(prompt)
	])
]);

var imageContent = response.Messages
	.SelectMany(m => m.Contents)
	.OfType<DataContent>()
	.FirstOrDefault();

if (imageContent is null)
{
	Console.WriteLine("No image was generated.");
	Console.WriteLine(response.Text);
	return;
}

string outputFileName = Path.GetFileNameWithoutExtension(inputImagePath) + "-aged80.png";
string outputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), outputFileName);
await File.WriteAllBytesAsync(outputPath, imageContent.Data.ToArray());

Console.WriteLine($"Image saved to: {Path.GetFullPath(outputPath)}");

System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(outputPath) { UseShellExecute = true });
