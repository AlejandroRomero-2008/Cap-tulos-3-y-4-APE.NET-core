using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RutasPractica.Pages
{
    public class ClientesModel : PageModel
    {
        public List<string> Clientes = new List<string>()
        {
            "Juan",
            "María",
            "Carlos",
            "Ana"
        };
        public void OnGet()
        {
        }
    }
}
