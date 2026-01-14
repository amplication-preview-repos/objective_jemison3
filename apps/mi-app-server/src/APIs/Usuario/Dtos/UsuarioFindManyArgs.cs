using MiApp.APIs.Common;
using MiApp.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace MiApp.APIs.Dtos;

[BindProperties(SupportsGet = true)]
public class UsuarioFindManyArgs : FindManyInput<Usuario, UsuarioWhereInput> { }
