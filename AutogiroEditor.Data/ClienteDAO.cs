using System;
using System.Data.OleDb;
using AutogiroEditor.Models;

namespace AutogiroEditor.Data;

public class ClienteDAO
{
	public Cliente? BuscarCliente(int kundNr)
	{
		try
		{
			using OleDbConnection oleDbConnection = new Conexion().ObtenerConexion();
			oleDbConnection.Open();
			using OleDbCommand oleDbCommand = new OleDbCommand("SELECT Kundnr, FörNamn, EfterNamn, Personnummer, MontoAutogiro, Autogiro, MesesAutogiro, [Switch] FROM Kund WHERE Kundnr = ?", oleDbConnection);
			oleDbCommand.Parameters.AddWithValue("?", kundNr);
			using OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.Read())
			{
				return null;
			}
			return new Cliente
			{
				KundNr = Convert.ToInt32(oleDbDataReader["Kundnr"]),
				Nombre = (oleDbDataReader["FörNamn"]?.ToString() ?? ""),
				Apellido = (oleDbDataReader["EfterNamn"]?.ToString() ?? ""),
				Personnummer = (oleDbDataReader["Personnummer"]?.ToString() ?? ""),
				MontoAutogiro = ((oleDbDataReader["MontoAutogiro"] != DBNull.Value) ? Convert.ToInt32(Math.Round(Convert.ToDecimal(oleDbDataReader["MontoAutogiro"]))) : 0),
				Autogiro = Convert.ToBoolean(oleDbDataReader["Autogiro"]),
				MesesAutogiro = oleDbDataReader["MesesAutogiro"]?.ToString(),
				Switch = (oleDbDataReader["Switch"]?.ToString() ?? "No")
			};
		}
		catch (Exception ex)
		{
			throw new Exception("Error al buscar cliente: " + ex.Message, ex);
		}
	}

	public bool GuardarAutogiro(Cliente cliente)
	{
		try
		{
			using OleDbConnection oleDbConnection = new Conexion().ObtenerConexion();
			oleDbConnection.Open();
			using OleDbTransaction oleDbTransaction = oleDbConnection.BeginTransaction();
			try
			{
				using (OleDbCommand oleDbCommand = new OleDbCommand("UPDATE Kund SET \r\n                                Personnummer = ?,\r\n                                MontoAutogiro = ?,\r\n                                Autogiro = ?,\r\n                                [Switch] = ?\r\n                                WHERE Kundnr = ?", oleDbConnection, oleDbTransaction))
				{
					oleDbCommand.Parameters.AddWithValue("?", cliente.Personnummer);
					oleDbCommand.Parameters.AddWithValue("?", cliente.MontoAutogiro);
					oleDbCommand.Parameters.AddWithValue("?", cliente.Autogiro);
					oleDbCommand.Parameters.AddWithValue("?", cliente.Switch);
					oleDbCommand.Parameters.AddWithValue("?", cliente.KundNr);
					oleDbCommand.ExecuteNonQuery();
				}
				using (OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE Kund SET MesesAutogiro = ? WHERE Kundnr = ?", oleDbConnection, oleDbTransaction))
				{
					oleDbCommand2.Parameters.AddWithValue("?", (cliente.Autogiro && !string.IsNullOrEmpty(cliente.MesesAutogiro)) ? ((IConvertible)cliente.MesesAutogiro) : ((IConvertible)DBNull.Value));
					oleDbCommand2.Parameters.AddWithValue("?", cliente.KundNr);
					oleDbCommand2.ExecuteNonQuery();
				}
				oleDbTransaction.Commit();
				return true;
			}
			catch
			{
				oleDbTransaction.Rollback();
				throw;
			}
		}
		catch (Exception ex)
		{
			throw new Exception("Error al guardar Autogiro: " + ex.Message, ex);
		}
	}
}
