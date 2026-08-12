using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace AutogiroEditor.Data;

public class Conexion
{
	private OleDbConnection? conexion;

	private static string? rutaDB;

	public Conexion()
	{
		if (string.IsNullOrEmpty(rutaDB))
		{
			rutaDB = BuscarBaseDeDatos();
		}
	}

	private string BuscarBaseDeDatos()
	{
		string startupPath = Application.StartupPath;
		string[] array = new string[5]
		{
			Path.Combine(startupPath, "Database", "Försäljningbas_be.mdb"),
			Path.Combine(startupPath, "Försäljningbas_be.mdb"),
			Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "Försäljningbas_be.mdb"),
			"C:\\Users\\Salin\\Desktop\\db_back\\Försäljningbas_be.mdb",
			"C:\\auto\\Försäljningbas.mdb"
		};
		foreach (string text in array)
		{
			if (File.Exists(text))
			{
				return text;
			}
		}
		using (OpenFileDialog openFileDialog = new OpenFileDialog())
		{
			openFileDialog.Title = "Seleccionar base de datos";
			openFileDialog.Filter = "Archivos de Access (*.mdb)|*.mdb|Todos los archivos (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				return openFileDialog.FileName;
			}
		}
		throw new FileNotFoundException("No se encontró la base de datos Försäljningbas_be.mdb");
	}

	public OleDbConnection ObtenerConexion()
	{
		if (conexion == null)
		{
			if (string.IsNullOrEmpty(rutaDB))
			{
				rutaDB = BuscarBaseDeDatos();
			}
			if (!File.Exists(rutaDB))
			{
				throw new FileNotFoundException("No se encontró la base de datos en: " + rutaDB);
			}
			string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rutaDB + ";Persist Security Info=False;";
			conexion = new OleDbConnection(connectionString);
		}
		return conexion;
	}
}
