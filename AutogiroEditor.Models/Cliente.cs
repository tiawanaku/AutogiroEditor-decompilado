namespace AutogiroEditor.Models;

public class Cliente
{
	public int KundNr { get; set; }

	public string Nombre { get; set; } = "";

	public string Apellido { get; set; } = "";

	public string Personnummer { get; set; } = "";

	public int MontoAutogiro { get; set; }

	public bool Autogiro { get; set; }

	public string? MesesAutogiro { get; set; }

	public string Switch { get; set; } = "No";
}
