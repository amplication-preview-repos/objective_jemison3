using MiApp.Infrastructure;

namespace MiApp.APIs;

public class UsuariosService : UsuariosServiceBase
{
    public UsuariosService(MiAppDbContext context)
        : base(context) { }
}
