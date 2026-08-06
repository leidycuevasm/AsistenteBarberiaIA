using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using AsistenteBarberiaIA.Configuration;

namespace AsistenteBarberiaIA.Techniques;

public class ChainOfThought : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public ChainOfThought(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Chain-of-Thought";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        // Chain-of-Thought: se le pide RAZONAR paso a paso antes de dar la respuesta final.
        var prompt = $$"""
            Eres un asistente de {{_assistant.Domain}}.

            Un cliente hace una consulta. Razona paso a paso y estructura tu respuesta así:

            Necesidad del cliente: [qué está buscando realmente]
            Opciones disponibles: [servicios o alternativas que aplican]
            Recomendación: [tu respuesta final, clara y amable]

            Consulta del cliente: {{userQuery}}
            """;

        var response = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
