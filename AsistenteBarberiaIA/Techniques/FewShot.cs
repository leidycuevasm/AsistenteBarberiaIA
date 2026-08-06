using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using AsistenteBarberiaIA.Configuration;

namespace AsistenteBarberiaIA.Techniques;

public class FewShot : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public FewShot(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Few-shot";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        // Few-shot: se le dan EJEMPLOS resueltos para que imite el estilo de respuesta.
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, $"Eres un asistente virtual de {_assistant.Domain}. " +
                                 "Responde las preguntas de los clientes de forma breve, clara y amable."),
            new(ChatRole.User, "¿Cuánto dura un corte de cabello?"),
            new(ChatRole.Assistant, "Un corte de cabello dura unos 30 minutos. Si lo combinas con arreglo de barba, calcula unos 45 minutos."),
            new(ChatRole.User, "¿Necesito cita o puedo llegar directo?"),
            new(ChatRole.Assistant, "Puedes llegar sin cita, pero te recomendamos reservar para evitar esperas, sobre todo los fines de semana."),
            new(ChatRole.User, "¿Atienden niños?"),
            new(ChatRole.Assistant, "¡Claro! Atendemos a niños de todas las edades y tenemos cortes especiales para ellos."),
            new(ChatRole.User, userQuery)
        };

        var response = await _client.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
