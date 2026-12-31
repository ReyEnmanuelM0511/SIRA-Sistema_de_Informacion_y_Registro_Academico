using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIRA.Data.Models;

public class Estudiantes
{
	[Key]
	public int EstudianteId { get; set; }

	[Required(ErrorMessage = "Este campo es obligatorio")]
	public string Nombre { get; set; } = null!;

	[Range(1, int.MaxValue, ErrorMessage = "Ingrese una matricula valida")]
	public int Matricula { get; set; }

	[Required(ErrorMessage = "Ingrese un dato valido")]
	public string Direccion { get; set; } = null!;

	[Required(ErrorMessage = "Este campo es obligatorio")]
	[EmailAddress(ErrorMessage ="Ingrese un correo electronico valido")]
	public string Email { get; set; } = null!;

	[Required(ErrorMessage = "Este campo es obligatorio")]
	public DateOnly FechaNacimiento { get; set; }
}
