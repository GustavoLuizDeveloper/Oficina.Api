using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using Oficina.Api.Models;
using Oficina.Api.Repository;
using System.Runtime.InteropServices;

namespace Oficina.Api.Repository;

public class ClienteRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Client>> ListClient()
    {
        return await _context.Clients.AsNoTracking().ToListAsync();
    }
    public async Task<ActionResult<Client>> GetClient(int idClient)
    {
        var client = await _context.Clients.Where(x => x.Id == idClient).FirstOrDefaultAsync();
        return client;
    }
    public async Task<ActionResult<Client>> CreateClient(Client Client)
    {
        _context.Clients.Add(Client);
        await _context.SaveChangesAsync();
        return Client;

    }
    public async Task<ActionResult<Client>> EditClient(Client Client, int idClient)
    {
        var client = _context.Clients.FirstOrDefault(x => x.Id == idClient);
        Client editClient = new();
        {
            editClient.Email = Client.Email;
            editClient.Nome = Client.Nome;
            editClient.Telefone = Client.Telefone;
        }
        _context.Clients.Add(editClient);
        await _context.SaveChangesAsync();
        return editClient;

    }
}
