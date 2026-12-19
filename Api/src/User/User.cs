
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

[Table("tfm_users")]
[PrimaryKey(nameof(Id))]
public class User : Audit {
  public required Guid Id { get; set; }
  public required string Email { get; set; }
  public required string Password { get; set; }
  public required string[] Roles { get; set; } = [];
  public string? Name { get; set; } = "Anónimo";
}
