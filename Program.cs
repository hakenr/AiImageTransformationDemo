using Azure;
using Azure.AI.OpenAI;
using OpenAI.Images;

// Setup
Console.Write("Enter Azure OpenAI API key: ");
string apiKey = Console.ReadLine()!;

AzureOpenAIClient azureClient = new(
new Uri("https://hakenswedenoai.openai.azure.com/"),
new AzureKeyCredential(apiKey));

ImageClient imageClient = azureClient.GetImageClient("gpt-image-1.5");

// Ask for input image path
Console.Write("Enter path to input photo: ");
string inputImagePath = Console.ReadLine()!;

if (!File.Exists(inputImagePath))
{
	Console.WriteLine("File not found!");
	return;
}

string prompt = """
This is a photo of a person. Based on their current appearance,
generate a realistic photo showing how this person will probably look at the age of 80.
Maintain their recognizable facial features but add natural aging effects:
wrinkles, age spots, gray/white hair, slightly sagging skin,
and other typical signs of aging. The result should be a single realistic photograph.
""";

Console.WriteLine();
Console.WriteLine("Generating aged version of the person...");

// Send image + text instructions via the Images edit API
GeneratedImage result = await imageClient.GenerateImageEditAsync(
inputImagePath,
prompt);

BinaryData imageData = result.ImageBytes;

string outputFileName = Path.GetFileNameWithoutExtension(inputImagePath) + "-aged80.png";
string outputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), outputFileName);
await File.WriteAllBytesAsync(outputPath, imageData.ToArray());

Console.WriteLine($"Image saved to: {Path.GetFullPath(outputPath)}");

System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(outputPath) { UseShellExecute = true });