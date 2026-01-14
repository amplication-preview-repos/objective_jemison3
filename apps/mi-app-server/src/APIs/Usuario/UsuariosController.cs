using Microsoft.AspNetCore.Mvc;

namespace MiApp.APIs;

[ApiController()]
public class UsuariosController : UsuariosControllerBase
{
    public UsuariosController(IUsuariosService service)
        : base(service) { }
}
