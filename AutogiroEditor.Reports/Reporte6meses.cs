using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text;
using AutogiroEditor.Data;
using AutogiroEditor.Models;
using ClosedXML.Excel;

namespace AutogiroEditor.Reports;

public class Reporte6meses
{
	private const int ColKund = 1;

	private const int ColTelefon = 2;

	private const int ColTelefNr = 3;

	private const int ColMovil = 4;

	private const int ColNamn = 5;

	private const int ColGatuadress = 6;

	private const int ColPostNr = 7;

	private const int ColOrt = 8;

	private const int ColKDatum = 9;

	private const int ColFSumma = 10;

	private const int ColBSumma = 11;

	private const int ColN = 12;

	private const int ColSenateFakturan = 13;

	private const string FormatoMoneda = "#,##0 \"kr\";-#,##0 \"kr\";;";

	public (DateTime fechaInicioCalculada, DateTime fechaFinCalculada) CalcularFechas(DateTime fechaInicioUsuario, DateTime fechaFinUsuario)
	{
		DateTime item = fechaInicioUsuario.AddMonths(-6);
		DateTime item2 = fechaFinUsuario.AddMonths(-6);
		return (fechaInicioCalculada: item, fechaFinCalculada: item2);
	}

	public List<Vendedor> ObtenerVendedores(DateTime fechaInicio, DateTime fechaFin)
	{
		List<Vendedor> list = new List<Vendedor>();
		DateTime dateTime = fechaFin.AddDays(1.0);
		string cmdText = "\r\n                SELECT DISTINCTROW Säljare.SäljareNr, Säljare.FörNamn, Säljare.EfterNamn\r\n                FROM ((Säljare INNER JOIN Faktura ON Säljare.SäljareNr = Faktura.SäljareNr)\r\n                INNER JOIN Kund ON Faktura.KundNr = Kund.KundNr)\r\n                INNER JOIN KundTyp ON KundTyp.KtypID = Kund.KtypID\r\n                WHERE Kund.SenasteKontakt >= ? AND Kund.SenasteKontakt < ?\r\n                    AND Faktura.Fakturanr IS NOT NULL\r\n                    AND KundTyp.kundtyp = \"Vanlig kund\"\r\n                    AND Kund.estado = 0\r\n                    AND Kund.Autogiro = False\r\n                    AND Faktura.FakturaNr = (\r\n                        SELECT MAX(f2.FakturaNr)\r\n                        FROM Faktura AS f2\r\n                        WHERE f2.KundNr = Kund.Kundnr\r\n                    )\r\n                ORDER BY Faktura.SäljareNr";
		using OleDbConnection oleDbConnection = new Conexion().ObtenerConexion();
		oleDbConnection.Open();
		using OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbCommand.Parameters.Add("?", OleDbType.Date).Value = fechaInicio.Date;
		oleDbCommand.Parameters.Add("?", OleDbType.Date).Value = dateTime.Date;
		using OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
		while (oleDbDataReader.Read())
		{
			list.Add(new Vendedor
			{
				SaljareNr = Convert.ToInt32(oleDbDataReader["SäljareNr"]),
				FörNamn = (oleDbDataReader["FörNamn"]?.ToString() ?? ""),
				EfterNamn = (oleDbDataReader["EfterNamn"]?.ToString() ?? "")
			});
		}
		return list;
	}

	public DataTable ObtenerClientes(DateTime fechaInicio, DateTime fechaFin, int saljareNr)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = fechaFin.AddDays(1.0);
		string cmdText = "\r\n                SELECT DISTINCTROW\r\n                    Kund.Kundnr,\r\n                    Kund.KundriktNr,\r\n                    Kund.KundTeleNr,\r\n                    IIF(Kund.Mobiltelefon IS NULL, \"\", Kund.Mobiltelefon)                          AS Mobiltelefon,\r\n                    TRIM(Kund.EfterNamn) & \" \" & TRIM(Kund.FörNamn)                               AS KundNamn,\r\n                    TRIM(Kund.Gatuadress)                                                           AS Gatuadress,\r\n                    Kund.PostNummer,\r\n                    Kund.Ort,\r\n                    IIF(Kund.OrganisationsNamn IS NULL, \"\",\r\n                        REPLACE(Kund.OrganisationsNamn, \"'\", \"''\"))                                AS OrganisationsNamn,\r\n                    IIF(Fakturarad.ProduktNr IS NULL, 0, Fakturarad.ProduktNr)                     AS ProduktNr,\r\n                    Faktura.KontaktDatum,\r\n                    IIF(Faktura.Betalnsumma IS NULL, 0, Faktura.Betalnsumma)                       AS Betalnsumma,\r\n                    IIF(Faktura.Fakturerat IS NULL, 0, Faktura.Fakturerat)                         AS Fakturerat,\r\n                    IIF(Faktura.Desdonacion IS NULL, \"\", Faktura.Desdonacion)                      AS Desdonacion,\r\n                    IIF(Betalningperkund.AntalBetalda IS NULL, 0, Betalningperkund.AntalBetalda)   AS AntalBetalda,\r\n                    IIF(Betalningperkund.AntalFakturor IS NULL, 0, Betalningperkund.AntalFakturor) AS AntalFakturor,\r\n                    Faktura.SäljareNr,\r\n                    IIF(Faktura.Nej IS NULL, 0, Faktura.Nej)                                       AS Nej,\r\n                    Faktura.Betalndatum,\r\n                    (SELECT TOP 1 f3.Betalnsumma\r\n                     FROM Faktura AS f3\r\n                     WHERE f3.KundNr = Kund.Kundnr\r\n                       AND f3.Betalnsumma > 0\r\n                     ORDER BY f3.Betalndatum DESC, f3.FakturaNr DESC)                                AS SenateFakturan\r\n                FROM Kundtyp\r\n                INNER JOIN (\r\n                    (Betalningperkund RIGHT JOIN Kund\r\n                        ON Betalningperkund.KundNr = Kund.Kundnr)\r\n                    LEFT JOIN (\r\n                        Faktura LEFT JOIN Fakturarad\r\n                            ON Faktura.Fakturanr = Fakturarad.FakturaNr\r\n                    ) ON Kund.Kundnr = Faktura.Kundnr\r\n                ) ON Kundtyp.KtypiD = Kund.KtypID\r\n                WHERE\r\n                    Kund.SenasteKontakt >= ? AND Kund.SenasteKontakt < ?\r\n                    AND Faktura.Fakturanr IS NOT NULL\r\n                    AND Faktura.FakturaNr = (\r\n                        SELECT MAX(f2.FakturaNr)\r\n                        FROM Faktura AS f2\r\n                        WHERE f2.KundNr = Kund.Kundnr\r\n                    )\r\n                    AND Kundtyp.kundtyp = \"Vanlig kund\"\r\n                    AND Kund.estado = 0\r\n                    AND Kund.Autogiro = False\r\n                    AND Kund.Kundnr IS NOT NULL\r\n                    AND Faktura.SäljareNr = ?\r\n                ORDER BY\r\n                    Faktura.SäljareNr,\r\n                    Kund.Kundnr,\r\n                    Faktura.FakturaDatum DESC";
		using OleDbConnection oleDbConnection = new Conexion().ObtenerConexion();
		oleDbConnection.Open();
		using OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbCommand.Parameters.Add("?", OleDbType.Date).Value = fechaInicio.Date;
		oleDbCommand.Parameters.Add("?", OleDbType.Date).Value = dateTime.Date;
		oleDbCommand.Parameters.Add("?", OleDbType.Integer).Value = saljareNr;
		using OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
		oleDbDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public string GenerarReporteCompleto(DateTime fechaInicioUsuario, DateTime fechaFinUsuario, IProgress<(int actual, int total)>? progreso = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		var (dateTime, dateTime2) = CalcularFechas(fechaInicioUsuario, fechaFinUsuario);
		stringBuilder.AppendLine("=== REPORTE DE 6 MESES ===");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 2, stringBuilder2);
		handler.AppendLiteral("Fechas ingresadas por usuario: ");
		handler.AppendFormatted(fechaInicioUsuario, "dd/MM/yyyy");
		handler.AppendLiteral(" - ");
		handler.AppendFormatted(fechaFinUsuario, "dd/MM/yyyy");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
		handler.AppendLiteral("Fechas calculadas (restar 6 meses): ");
		handler.AppendFormatted(dateTime, "dd/MM/yyyy");
		handler.AppendLiteral(" - ");
		handler.AppendFormatted(dateTime2, "dd/MM/yyyy");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine(new string('=', 80));
		List<Vendedor> list = ObtenerVendedores(dateTime, dateTime2);
		if (list.Count == 0)
		{
			stringBuilder.AppendLine("No se encontraron vendedores con clientes en el rango de fechas.");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
			handler.AppendLiteral("Rango buscado: ");
			handler.AppendFormatted(dateTime, "dd/MM/yyyy");
			handler.AppendLiteral(" - ");
			handler.AppendFormatted(dateTime2, "dd/MM/yyyy");
			stringBuilder5.AppendLine(ref handler);
			return stringBuilder.ToString();
		}
		int num = 0;
		int num2 = 0;
		foreach (Vendedor item in list)
		{
			num2++;
			progreso?.Report((num2, list.Count));
			DataTable dataTable = ObtenerClientes(dateTime, dateTime2, item.SaljareNr);
			stringBuilder.AppendLine();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 3, stringBuilder2);
			handler.AppendLiteral("VENDEDOR ");
			handler.AppendFormatted(item.SaljareNr);
			handler.AppendLiteral(" - ");
			handler.AppendFormatted(item.FörNamn);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(item.EfterNamn);
			stringBuilder6.AppendLine(ref handler);
			stringBuilder.AppendLine(new string('-', 80));
			if (dataTable.Rows.Count == 0)
			{
				stringBuilder.AppendLine("  Sin clientes para este vendedor en el rango.");
				continue;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				string value = row["Kundnr"].ToString();
				string value2 = row["KundNamn"].ToString();
				string value3 = row["KundTeleNr"].ToString();
				string value4 = row["Mobiltelefon"].ToString();
				string value5 = row["Gatuadress"].ToString();
				string value6 = row["PostNummer"].ToString();
				string value7 = row["Ort"].ToString();
				string value8 = row["OrganisationsNamn"].ToString();
				int value9 = Convert.ToInt32(row["ProduktNr"]);
				DateTime? dateTime3 = ((row["KontaktDatum"] == DBNull.Value) ? ((DateTime?)null) : new DateTime?(Convert.ToDateTime(row["KontaktDatum"])));
				decimal value10 = Convert.ToDecimal(row["Betalnsumma"]);
				decimal value11 = Convert.ToDecimal(row["Fakturerat"]);
				string value12 = row["Desdonacion"].ToString();
				int value13 = Convert.ToInt32(row["AntalBetalda"]);
				int value14 = Convert.ToInt32(row["AntalFakturor"]);
				int value15 = ((row["Nej"] != DBNull.Value) ? Convert.ToInt32(row["Nej"]) : 0);
				DateTime? dateTime4 = ((row["Betalndatum"] == DBNull.Value) ? ((DateTime?)null) : new DateTime?(Convert.ToDateTime(row["Betalndatum"])));
				object obj = row["SenateFakturan"];
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
				handler.AppendLiteral("  KundNr: ");
				handler.AppendFormatted(value);
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
				handler.AppendLiteral("  Nombre: ");
				handler.AppendFormatted(value2);
				stringBuilder8.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder9 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
				handler.AppendLiteral("  Dirección: ");
				handler.AppendFormatted(value5);
				stringBuilder9.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(11, 2, stringBuilder2);
				handler.AppendLiteral("  Ciudad: ");
				handler.AppendFormatted(value6);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(value7);
				stringBuilder10.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral("  Teléfono: ");
				handler.AppendFormatted(value3);
				stringBuilder11.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder12 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("  Móvil: ");
				handler.AppendFormatted(value4);
				stringBuilder12.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder13 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  Organización: ");
				handler.AppendFormatted(value8);
				stringBuilder13.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder14 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral("  Producto: ");
				handler.AppendFormatted(value9);
				stringBuilder14.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder15 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
				handler.AppendLiteral("  Fecha contacto: ");
				handler.AppendFormatted(dateTime3.HasValue ? dateTime3.Value.ToString("dd/MM/yyyy") : "Sin fecha");
				stringBuilder15.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder16 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
				handler.AppendLiteral("  Monto pagado: ");
				handler.AppendFormatted(value10, "C");
				stringBuilder16.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder17 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
				handler.AppendLiteral("  Monto facturado: ");
				handler.AppendFormatted(value11, "C");
				stringBuilder17.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder18 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral("  Donación: ");
				handler.AppendFormatted(value12);
				stringBuilder18.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder19 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
				handler.AppendLiteral("  Pagos realizados: ");
				handler.AppendFormatted(value13);
				stringBuilder19.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder20 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral("  Facturas: ");
				handler.AppendFormatted(value14);
				stringBuilder20.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder21 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
				handler.AppendLiteral("  Nej: ");
				handler.AppendFormatted(value15);
				stringBuilder21.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder22 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
				handler.AppendLiteral("  Fecha pago: ");
				handler.AppendFormatted(dateTime4.HasValue ? dateTime4.Value.ToString("dd/MM/yyyy") : "Sin fecha");
				stringBuilder22.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder23 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
				handler.AppendLiteral("  Senaste Fakturan: ");
				handler.AppendFormatted((obj == DBNull.Value) ? "N/A" : obj.ToString());
				stringBuilder23.AppendLine(ref handler);
				stringBuilder.AppendLine(new string('.', 40));
			}
			num += dataTable.Rows.Count;
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(new string('=', 80));
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
		handler.AppendLiteral("Total de vendedores: ");
		handler.AppendFormatted(list.Count);
		stringBuilder24.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
		handler.AppendLiteral("Total de clientes: ");
		handler.AppendFormatted(num);
		stringBuilder25.AppendLine(ref handler);
		return stringBuilder.ToString();
	}

	public DataTable ObtenerReporteCombinado(DateTime fechaInicioUsuario, DateTime fechaFinUsuario, IProgress<(int actual, int total)>? progreso = null)
	{
		(DateTime fechaInicioCalculada, DateTime fechaFinCalculada) tuple = CalcularFechas(fechaInicioUsuario, fechaFinUsuario);
		DateTime item = tuple.fechaInicioCalculada;
		DateTime item2 = tuple.fechaFinCalculada;
		List<Vendedor> list = ObtenerVendedores(item, item2);
		DataTable dataTable = new DataTable();
		bool flag = false;
		int num = 0;
		foreach (Vendedor item3 in list)
		{
			num++;
			progreso?.Report((num, list.Count));
			DataTable dataTable2 = ObtenerClientes(item, item2, item3.SaljareNr);
			if (!flag)
			{
				dataTable = dataTable2.Clone();
				dataTable.Columns.Add("VendedorNombre", typeof(string));
				flag = true;
			}
			foreach (DataRow row in dataTable2.Rows)
			{
				DataRow dataRow2 = dataTable.NewRow();
				foreach (DataColumn column in dataTable2.Columns)
				{
					dataRow2[column.ColumnName] = row[column.ColumnName];
				}
				dataRow2["VendedorNombre"] = item3.FörNamn + " " + item3.EfterNamn;
				dataTable.Rows.Add(dataRow2);
			}
		}
		return dataTable;
	}

	public void ExportarACSV(DateTime fechaInicioUsuario, DateTime fechaFinUsuario, string rutaArchivo)
	{
		DataTable dataTable = ObtenerReporteCombinado(fechaInicioUsuario, fechaFinUsuario);
		using StreamWriter streamWriter = new StreamWriter(rutaArchivo);
		for (int i = 0; i < dataTable.Columns.Count; i++)
		{
			streamWriter.Write(dataTable.Columns[i].ColumnName);
			if (i < dataTable.Columns.Count - 1)
			{
				streamWriter.Write(",");
			}
		}
		streamWriter.WriteLine();
		foreach (DataRow row in dataTable.Rows)
		{
			for (int j = 0; j < dataTable.Columns.Count; j++)
			{
				streamWriter.Write(row[j].ToString());
				if (j < dataTable.Columns.Count - 1)
				{
					streamWriter.Write(",");
				}
			}
			streamWriter.WriteLine();
		}
	}

	public void ExportarAExcel(DateTime fechaInicioUsuario, DateTime fechaFinUsuario, string rutaArchivo, IProgress<(int actual, int total)>? progreso = null)
	{
		(DateTime fechaInicioCalculada, DateTime fechaFinCalculada) tuple = CalcularFechas(fechaInicioUsuario, fechaFinUsuario);
		DateTime item = tuple.fechaInicioCalculada;
		DateTime item2 = tuple.fechaFinCalculada;
		List<Vendedor> list = ObtenerVendedores(item, item2);
		using XLWorkbook xLWorkbook = new XLWorkbook();
		IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("Reporte 6 Meses");
		int num = 1;
		iXLWorksheet.Range(num, 1, num, 13).Merge().Value = "Återbevakning efter 6 månader";
		iXLWorksheet.Cell(num, 1).Style.Font.SetFontName("Verdana").Font.SetFontSize(14.0).Font.SetBold();
		iXLWorksheet.Cell(num, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		num++;
		iXLWorksheet.Cell(num, 1).Value = $"Fecha: {DateTime.Now:yyyy-MM-dd}";
		iXLWorksheet.Cell(num, 1).Style.Font.SetFontSize(9.0);
		num++;
		iXLWorksheet.Range(num, 1, num, 13).Merge().Value = $"Uppföljning efter 6 månader mellan {item:yyyy-MM-dd} och {item2:yyyy-MM-dd}";
		iXLWorksheet.Cell(num, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		num += 2;
		iXLWorksheet.Cell(num, 1).Value = "Vanlig kund";
		iXLWorksheet.Cell(num, 1).Style.Font.SetFontName("Verdana").Font.SetBold();
		num += 2;
		int num2 = 0;
		decimal num3 = 0m;
		decimal num4 = 0m;
		int num5 = "Kund".Length;
		int num6 = 0;
		foreach (Vendedor item3 in list)
		{
			num6++;
			progreso?.Report((num6, list.Count));
			DataTable dataTable = ObtenerClientes(item, item2, item3.SaljareNr);
			iXLWorksheet.Cell(num, 1).Value = $"Säljare: {item3.SaljareNr}   {item3.FörNamn} {item3.EfterNamn}";
			iXLWorksheet.Cell(num, 1).Style.Font.SetFontName("Verdana").Font.SetBold();
			num++;
			iXLWorksheet.Range(num, 1, num, 13).Style.Border.SetTopBorder(XLBorderStyleValues.Thin);
			num++;
			iXLWorksheet.Cell(num, 1).Value = "Kund";
			iXLWorksheet.Cell(num, 2).Value = "Telefon";
			iXLWorksheet.Cell(num, 3).Value = "Telef Nr.";
			iXLWorksheet.Cell(num, 4).Value = "Móvil";
			iXLWorksheet.Cell(num, 5).Value = "Namn";
			iXLWorksheet.Cell(num, 6).Value = "Gatuadress";
			iXLWorksheet.Cell(num, 7).Value = "Post Nr";
			iXLWorksheet.Cell(num, 8).Value = "Ort";
			iXLWorksheet.Cell(num, 9).Value = "K. Datum";
			iXLWorksheet.Cell(num, 10).Value = "F. Summa";
			iXLWorksheet.Cell(num, 11).Value = "B. Summa";
			iXLWorksheet.Cell(num, 12).Value = "N";
			iXLWorksheet.Cell(num, 13).Value = "Senaste betalning";
			IXLRange iXLRange = iXLWorksheet.Range(num, 1, num, 13);
			iXLRange.Style.Font.SetFontName("Verdana").Font.SetBold();
			iXLRange.Style.Border.SetBottomBorder(XLBorderStyleValues.Thin);
			num++;
			decimal num7 = 0m;
			decimal num8 = 0m;
			foreach (DataRow row in dataTable.Rows)
			{
				decimal num9 = Convert.ToDecimal(row["Fakturerat"]);
				decimal num10 = Convert.ToDecimal(row["Betalnsumma"]);
				DateTime? dateTime = ((row["KontaktDatum"] == DBNull.Value) ? ((DateTime?)null) : new DateTime?(Convert.ToDateTime(row["KontaktDatum"])));
				object obj = row["SenateFakturan"];
				int num11 = Convert.ToInt32(row["Kundnr"]);
				num5 = Math.Max(num5, num11.ToString().Length);
				iXLWorksheet.Cell(num, 1).Value = num11;
				iXLWorksheet.Cell(num, 2).Value = row["KundriktNr"].ToString();
				iXLWorksheet.Cell(num, 3).Value = row["KundTeleNr"].ToString();
				iXLWorksheet.Cell(num, 4).Value = row["Mobiltelefon"].ToString();
				iXLWorksheet.Cell(num, 5).Value = row["KundNamn"].ToString();
				iXLWorksheet.Cell(num, 6).Value = row["Gatuadress"].ToString();
				iXLWorksheet.Cell(num, 7).Value = row["PostNummer"].ToString();
				iXLWorksheet.Cell(num, 8).Value = row["Ort"].ToString();
				if (dateTime.HasValue)
				{
					iXLWorksheet.Cell(num, 9).Value = dateTime.Value;
					iXLWorksheet.Cell(num, 9).Style.DateFormat.Format = "yyyy-MM-dd";
				}
				iXLWorksheet.Cell(num, 10).Value = num9;
				iXLWorksheet.Cell(num, 10).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
				iXLWorksheet.Cell(num, 11).Value = num10;
				iXLWorksheet.Cell(num, 11).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
				int num12 = ((row["Nej"] != DBNull.Value) ? Convert.ToInt32(row["Nej"]) : 0);
				iXLWorksheet.Cell(num, 12).Value = num12;
				if (num12 != 0 && obj != DBNull.Value)
				{
					iXLWorksheet.Cell(num, 13).Value = Convert.ToDecimal(obj);
					iXLWorksheet.Cell(num, 13).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
				}
				iXLWorksheet.Cell(num, 13).Style.Font.SetBold();
				iXLWorksheet.Range(num, 1, num, 13).Style.Border.SetBottomBorder(XLBorderStyleValues.Hair);
				num7 += num9;
				num8 += num10;
				num++;
			}
			num++;
			iXLWorksheet.Cell(num, 1).Value = "Totalt Kunder:";
			iXLWorksheet.Cell(num, 2).Value = dataTable.Rows.Count;
			iXLWorksheet.Cell(num, 4).Value = "Totalt Summa:";
			iXLWorksheet.Cell(num, 10).Value = num7;
			iXLWorksheet.Cell(num, 10).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
			iXLWorksheet.Cell(num, 11).Value = num8;
			iXLWorksheet.Cell(num, 11).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
			iXLWorksheet.Range(num, 1, num, 11).Style.Font.SetBold();
			num += 3;
			num2 += dataTable.Rows.Count;
			num3 += num7;
			num4 += num8;
		}
		iXLWorksheet.Range(num, 1, num, 13).Style.Border.SetTopBorder(XLBorderStyleValues.Thin);
		num++;
		iXLWorksheet.Cell(num, 1).Value = "Totalt Kunder (todos los vendedores):";
		iXLWorksheet.Cell(num, 4).Value = num2;
		num++;
		iXLWorksheet.Cell(num, 1).Value = "Totalt Summa (F. Summa):";
		iXLWorksheet.Cell(num, 4).Value = num3;
		iXLWorksheet.Cell(num, 4).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
		num++;
		iXLWorksheet.Cell(num, 1).Value = "Totalt Summa (B. Summa):";
		iXLWorksheet.Cell(num, 4).Value = num4;
		iXLWorksheet.Cell(num, 4).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
		iXLWorksheet.Range(num - 2, 1, num, 4).Style.Font.SetBold();
		iXLWorksheet.Columns(2, 13).AdjustToContents();
		iXLWorksheet.Column(1).Width = num5 + 2;
		xLWorkbook.SaveAs(rutaArchivo);
	}
}
