using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]
namespace AwsIAexamen;

public class Function
{
    public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        string pregunta = string.IsNullOrEmpty(request.Body)
            ? "¿Qué me puedes decir sobre la música Pop?"
            : request.Body.Trim('"');

        ChatClient client = new(
            credential: new ApiKeyCredential(""),
            model: "gpt-4.1",
            options: new OpenAIClientOptions()
            {
                Endpoint = new Uri("https://pacoopenai3430-resource.services.ai.azure.com/openai/v1"),
            });

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage("Eres un asistente experto en conciertos. Responde de forma breve y concisa."),
            new UserChatMessage(pregunta),
        ]);

        string respuestaIA = completion.Content[0].Text;

        return new APIGatewayProxyResponse
        {
            StatusCode = 200,
            Body = respuestaIA,
            Headers = new Dictionary<string, string> { { "Content-Type", "text/plain" }, { "Access-Control-Allow-Origin", "*" } }
        };
    }
}