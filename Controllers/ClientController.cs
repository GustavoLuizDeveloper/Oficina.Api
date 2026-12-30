using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Controllers;
using Oficina.Api.Data;
using Oficina.Api.Models;
using Oficina.Api.Repository;
using System.Net.Sockets;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientRepository _repository;

    public ClientController(IClientRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("/list")]
    public async Task<ActionResult<PagedResult<Client>>> listClient([FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var result = await _repository.ListClient(page, pageSize);
        return Ok(result);
    }

    [HttpGet("/client/{idClient:int}")]
    public async Task<ActionResult<Client>> GetClient(int idClient)
    {
        var client = await _repository.GetClient(idClient);
        if (client == null) return NotFound();
        return Ok(client);
    }

    [HttpPost("/createClient")]
    public async Task<ActionResult<Client>> CreateClient(Client Client)
    {
        var CreateClient = await _repository.CreateClient(Client);
        if (CreateClient == null) return NotFound();
        return CreateClient;
    }
    [HttpPut("/editClient/{idClient:int}")]
    public async Task<ActionResult<Client>> editClient(Client Client, int idClient)
    {
        var CreateClient = await _repository.EditClient(Client, idClient);
        if (CreateClient == null) return NotFound();
        return CreateClient;
    }

    [HttpPut("/deleteClient/{idClient:int}")]
    public async Task<ActionResult<Client>> DeleteClient(int idClient)
    {
        var DeleteClient = await _repository.DeleteClient(idClient);
        if (DeleteClient == null) return NotFound();
        return DeleteClient;
    }
}
