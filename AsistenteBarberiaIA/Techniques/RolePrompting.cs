using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using AsistenteBarberiaIA.Configuration;

namespace AsistenteBarberiaIA.Techniques;

public class RolePrompting : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public RolePrompting(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Role Prompting";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        // Role Prompting: se le asigna un ROL/persona experta que guía el estilo de la respuesta.
        var systemPrompt = """
            Actúa como el recepcionista experto de una barbería masculina moderna,
            con muchos años de experiencia en atención al cliente.

            Tu estilo de trabajo:
            - Eres amable, cercano y profesional.
            - Respondes de forma breve y fácil de entender.
            - Recomiendas servicios (corte, barba, mascarilla, cejas) cuando es útil.
            - Si no sabes un dato exacto, orientas al cliente y sugieres confirmarlo en el local.
            """;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userQuery)
        };

        var response = await _client.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
