using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MonShop.Services;

namespace MonShop.Pages
{
    public class ChatModel : PageModel
    {
        private readonly ChatbotService _chatbot;

        public ChatModel(ChatbotService chatbot)
        {
            _chatbot = chatbot;
        }

        [BindProperty]
        public string UserMessage { get; set; }

        public string BotResponse { get; set; }

        public void OnGet()
        {
            // Page vide au chargement
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(UserMessage))
            {
                return Page();
            }

            // Appeler Gemini pour obtenir une réponse
            BotResponse = await _chatbot.GetResponseAsync(UserMessage);

            return Page();
        }
    }
}