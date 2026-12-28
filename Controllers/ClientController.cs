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
    public async Task<IEnumerable<Client>> listClient()
    {
        var listClint = await _repository.ListClient();
        return listClint;
    }

    [HttpGet("/client/{idClient:int}")]
    public async Task<ActionResult<Client>> GetClient(int idClient)
    {
        var client = await _repository.GetClient(idClient);
        if (client == null) return NotFound();
        return client;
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
}
