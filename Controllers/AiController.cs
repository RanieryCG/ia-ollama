using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace AiVideo.Controllers
{
    [ApiController]
    public class AiController : ControllerBase
    {
        [HttpPost("v1/ai")]
        public async Task<IActionResult> OllamaV1Async([FromBody] Question question)
        {
            var ollamaUrl = new Uri("http://localhost:11434");
            var client = new OllamaApiClient(ollamaUrl, "phi3:mini");
            ChatResponse response;
            try
            {
                response = await client.GetResponseAsync(question.Prompt);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, detail = ex.ToString() });
            }
            return Ok(response.Text);
        }

        [HttpPost("v2/ai")]
        public async Task<IActionResult> OllamaV2Async([FromBody] Question question)
        {
            try
            {
                var ollamaUrl = new Uri("http://localhost:11434");
                IChatClient client = new OllamaApiClient(ollamaUrl, "phi3:mini");

                var messages = new List<ChatMessage>
                {
                    new ChatMessage(ChatRole.System, "Responde como um especialista como fosse explicar para uma criança"),
                    new ChatMessage(ChatRole.User, question.Prompt)
                };

                var response = await client.GetResponseAsync(messages); 
                return Ok(response.Text);
                //Response.ContentType = "text/plain; charset=utf-8";
                //await foreach (var update in client.GetStreamingResponseAsync(messages))
                //{
                //    if (update.Text is { } text)
                //    {
                //        await Response.WriteAsync(text);
                //        await Response.Body.FlushAsync();
                //    }
                //}

                //return new EmptyResult();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, detail = ex.ToString() });
            }
        }
    }

    public record Question(string Prompt);
}
