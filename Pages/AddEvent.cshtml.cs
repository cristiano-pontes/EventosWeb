using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventosWeb.Pages
{
    public class AddEventModel : PageModel
    {
        
        public static Action<Event>? EventCreated;

        [BindProperty]
        public Event NovoEvento { get; set; } = new();

        public void OnGet()
        {
            
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Dispara o delegate para registrar no console
            EventCreated?.Invoke(NovoEvento);

            // Limpa o formulário após cadastro
            NovoEvento = new Event();

            // Adiciona mensagem de sucesso
            TempData["SuccessMessage"] = "Evento cadastrado com sucesso!";

            return Page();
        }
    }
}
