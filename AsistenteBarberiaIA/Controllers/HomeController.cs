using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AsistenteBarberiaIA.Configuration;
using AsistenteBarberiaIA.Models;
using AsistenteBarberiaIA.Techniques;

namespace AsistenteBarberiaIA.Controllers;

public class HomeController : Controller
{
    private readonly IEnumerable<IPromptingTechnique> _techniques;
    private readonly OllamaSettings _ollamaSettings;

    public HomeController(IEnumerable<IPromptingTechnique> techniques, IOptions<OllamaSettings> ollamaSettings)
    {
        _techniques = techniques;
        _ollamaSettings = ollamaSettings.Value;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(BuildModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string selectedTechnique, string query)
    {
        var model = BuildModel();
        model.SelectedTechnique = selectedTechnique;
        model.Query = query;

        if (string.IsNullOrWhiteSpace(query))
        {
            model.Error = "Debe escribir un texto.";
            return View(model);
        }

        var technique = _techniques.FirstOrDefault(t => t.Name == selectedTechnique);
        if (technique is null)
        {
            model.Error = "Técnica no encontrada.";
            return View(model);
        }

        try
        {
            model.Response = await technique.ExecuteAsync(query);
        }
        catch (Exception ex)
        {
            model.Error = ex.Message;
        }

        return View(model);
    }

    private PromptViewModel BuildModel() => new()
    {
        Model = _ollamaSettings.Model,
        BaseUrl = _ollamaSettings.BaseUrl,
        AvailableTechniques = _techniques.Select(t => t.Name).ToList(),
        SelectedTechnique = _techniques.First().Name
    };
}