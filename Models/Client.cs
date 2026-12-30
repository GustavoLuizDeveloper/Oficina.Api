using System;
using System.ComponentModel.DataAnnotations;

namespace Oficina.Api.Models;

public class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(150)]
    public string? Email { get; set; }
    public List<Vehicle>? Vehicle {  get; set; }
    public bool isDelete { get; set; } = false;
}
