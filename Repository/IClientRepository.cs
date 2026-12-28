using Microsoft.AspNetCore.Mvc;
using Oficina.Api.Models;
using System.Collections;

namespace Oficina.Api.Repository;

public interface IClientRepository
{
    Task<PagedResult<Client>> ListClient(int page, int pageSize);
    Task<ActionResult<Client>> GetClient(int idClient);
    Task<ActionResult<Client>> CreateClient(Client Client);
    Task<ActionResult<Client>> EditClient(Client Client, int idClient);
    Task<ActionResult<Client>> DeleteClient(int idClient);
}
