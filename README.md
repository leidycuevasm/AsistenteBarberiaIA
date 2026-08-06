# Asistente Virtual de Barbería

Aplicación web en **C# (ASP.NET Core MVC, .NET 8)** que funciona como un
**asistente virtual de atención al cliente para una barbería masculina**.
El cliente escribe una pregunta (cortes, barba, precios, citas, horarios) y la IA
responde al instante usando un modelo de lenguaje ejecutado **localmente con Ollama**.

Proyecto final de **INF-4350 - Tecnologías de la Inteligencia Artificial** (UFHEC).

## Técnicas de prompt engineering incluidas
- **Zero-shot** - responde la pregunta directamente.
- **Few-shot** - responde imitando ejemplos de preguntas y respuestas.
- **Chain-of-Thought** - razona paso a paso antes de recomendar.
- **Role Prompting** - actúa como un recepcionista experto de barbería.

## Requisitos
- .NET 8 SDK
- Ollama instalado y en ejecución (https://ollama.com)
- Un modelo descargado, por ejemplo: ollama pull llama3.2:1b

## Cómo ejecutar
1. Asegúrate de que Ollama esté corriendo.
2. Desde la carpeta del proyecto ejecuta: dotnet run
3. Abre en el navegador la URL que muestra la consola.
4. Escribe una pregunta, elige una técnica y presiona Preguntar.

## Configuración
El modelo y el servidor de Ollama se configuran en appsettings.json (sección Ollama).
El tema del asistente se define en la sección Assistant.
