using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using AsistenteBarberiaIA.Configuration;

namespace AsistenteBarberiaIA.Techniques;

public class ZeroShot : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public ZeroShot(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Zero-shot";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        // Zero-shot: se le pide la tarea directamente, SIN ejemplos previos.
        var prompt = $"Eres un asistente de {_assistant.Domain}. " +
                     "Responde de forma clara, breve y amable la siguiente pregunta de un cliente. " +
                     "Si no tienes un dato exacto (como un precio), da una orientación general y sugiere confirmarlo en el local. " +
                     $"Pregunta del cliente: {userQuery}";

        var response = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
