using System;
using System.Data;
using System.Data.OleDb;
using AutogiroEditor.Data;
using ClosedXML.Excel;

namespace AutogiroEditor.Reports;

public class ReporteAutogiro
{
	private const int ColKund = 1;

	private const int ColNombre = 2;

	private const int ColPersonnummer = 3;

	private const int ColTelefon = 4;

	private const int ColTelefNr = 5;

	private const int ColMovil = 6;

	private const int ColGatuadress = 7;

	private const int ColPostNr = 8;

	private const int ColOrt = 9;

	private const int ColMonto = 10;

	private const int ColMeses = 11;

	private const string FormatoMoneda = "#,##0 \"kr\";-#,##0 \"kr\";;";

	public DataTable ObtenerClientesConAutogiro()
	{
		DataTable dataTable = new DataTable();
		string cmdText = "\n                SELECT\n                    Kund.Kundnr,\n                    TRIM(Kund.EfterNamn) & \" \" & TRIM(Kund.FörNamn)   AS KundNamn,\n                    IIF(Kund.Personnummer IS NULL, \"\", Kund.Personnummer) AS Personnummer,\n                    Kund.KundriktNr,\n                    Kund.KundTeleNr,\n                    IIF(Kund.Mobiltelefon IS NULL, \"\", Kund.Mobiltelefon) AS Mobiltelefon,\n                    TRIM(Kund.Gatuadress)                                  AS Gatuadress,\n                    Kund.PostNummer,\n                    Kund.Ort,\n                    IIF(Kund.MontoAutogiro IS NULL, 0, Kund.MontoAutogiro) AS MontoAutogiro,\n                    IIF(Kund.MesesAutogiro IS NULL, \"\", Kund.MesesAutogiro) AS MesesAutogiro\n                FROM Kund\n                INNER JOIN Kundtyp ON Kundtyp.KtypID = Kund.KtypID\n                WHERE\n                    Kund.Autogiro = True\n                    AND Kund.estado = 0\n                    AND Kundtyp.kundtyp IN (\"Vanlig kund\", \"Autogirokund\")\n                ORDER BY Kund.Kundnr";
		using OleDbConnection oleDbConnection = new Conexion().ObtenerConexion();
		oleDbConnection.Open();
		using OleDbCommand selectCommand = new OleDbCommand(cmdText, oleDbConnection);
		using OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommand);
		oleDbDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public void ExportarAExcel(string rutaArchivo)
	{
		DataTable dataTable = ObtenerClientesConAutogiro();
		using XLWorkbook xLWorkbook = new XLWorkbook();
		IXLWorksheet iXLWorksheet = xLWorkbook.Worksheets.Add("Reporte Autogiros");
		int num = 1;
		iXLWorksheet.Range(num, 1, num, 11).Merge().Value = "Reporte de Autogiros";
		iXLWorksheet.Cell(num, 1).Style.Font.SetFontName("Verdana").Font.SetFontSize(14.0).Font.SetBold();
		iXLWorksheet.Cell(num, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		num++;
		iXLWorksheet.Cell(num, 1).Value = $"Fecha: {DateTime.Now:yyyy-MM-dd}";
		iXLWorksheet.Cell(num, 1).Style.Font.SetFontSize(9.0);
		num++;
		iXLWorksheet.Range(num, 1, num, 11).Merge().Value = "Todos los clientes con Autogiro activo (sin filtro de fecha ni vendedor)";
		iXLWorksheet.Cell(num, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		num += 2;
		iXLWorksheet.Cell(num, 1).Value = "Kund";
		iXLWorksheet.Cell(num, 2).Value = "Namn";
		iXLWorksheet.Cell(num, 3).Value = "Personnummer";
		iXLWorksheet.Cell(num, 4).Value = "Telefon";
		iXLWorksheet.Cell(num, 5).Value = "Telef Nr.";
		iXLWorksheet.Cell(num, 6).Value = "Móvil";
		iXLWorksheet.Cell(num, 7).Value = "Gatuadress";
		iXLWorksheet.Cell(num, 8).Value = "Post Nr";
		iXLWorksheet.Cell(num, 9).Value = "Ort";
		iXLWorksheet.Cell(num, 10).Value = "Monto Autogiro";
		iXLWorksheet.Cell(num, 11).Value = "Meses Autogiro";
		IXLRange iXLRange = iXLWorksheet.Range(num, 1, num, 11);
		iXLRange.Style.Font.SetFontName("Verdana").Font.SetBold();
		iXLRange.Style.Border.SetBottomBorder(XLBorderStyleValues.Thin);
		num++;
		decimal num2 = 0m;
		foreach (DataRow row in dataTable.Rows)
		{
			decimal num3 = Convert.ToDecimal(row["MontoAutogiro"]);
			iXLWorksheet.Cell(num, 1).Value = Convert.ToInt32(row["Kundnr"]);
			iXLWorksheet.Cell(num, 2).Value = row["KundNamn"].ToString();
			iXLWorksheet.Cell(num, 3).Value = row["Personnummer"].ToString();
			iXLWorksheet.Cell(num, 4).Value = row["KundriktNr"].ToString();
			iXLWorksheet.Cell(num, 5).Value = row["KundTeleNr"].ToString();
			iXLWorksheet.Cell(num, 6).Value = row["Mobiltelefon"].ToString();
			iXLWorksheet.Cell(num, 7).Value = row["Gatuadress"].ToString();
			iXLWorksheet.Cell(num, 8).Value = row["PostNummer"].ToString();
			iXLWorksheet.Cell(num, 9).Value = row["Ort"].ToString();
			iXLWorksheet.Cell(num, 10).Value = num3;
			iXLWorksheet.Cell(num, 10).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
			iXLWorksheet.Cell(num, 11).Value = row["MesesAutogiro"].ToString();
			iXLWorksheet.Range(num, 1, num, 11).Style.Border.SetBottomBorder(XLBorderStyleValues.Hair);
			num2 += num3;
			num++;
		}
		num++;
		iXLWorksheet.Cell(num, 1).Value = "Totalt Kunder:";
		iXLWorksheet.Cell(num, 2).Value = dataTable.Rows.Count;
		iXLWorksheet.Cell(num, 4).Value = "Totalt Monto:";
		iXLWorksheet.Cell(num, 10).Value = num2;
		iXLWorksheet.Cell(num, 10).Style.NumberFormat.Format = "#,##0 \"kr\";-#,##0 \"kr\";;";
		iXLWorksheet.Range(num, 1, num, 10).Style.Font.SetBold();
		iXLWorksheet.Columns(1, 11).AdjustToContents();
		xLWorkbook.SaveAs(rutaArchivo);
	}
}
