using System;
using System.Collections.Generic;

namespace AutogiroEditor;

public static class Idioma
{
	private static readonly string[][] mesesPorIdioma = new string[3][]
	{
		new string[12]
		{
			"Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre",
			"Noviembre", "Diciembre"
		},
		new string[12]
		{
			"Januari", "Februari", "Mars", "April", "Maj", "Juni", "Juli", "Augusti", "September", "Oktober",
			"November", "December"
		},
		new string[12]
		{
			"January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
			"November", "December"
		}
	};

	private static readonly Dictionary<string, string[]> textos = new Dictionary<string, string[]>
	{
		["Titulo"] = new string[3] { "Gestión Autogiro", "Autogirohantering", "Autogiro Management" },
		["SubTitulo"] = new string[3] { "Buscar y editar Autogiro", "Sök och redigera Autogiro", "Search and edit Autogiro" },
		["BtnSalir"] = new string[3] { "✖ Salir", "✖ Avsluta", "✖ Exit" },
		["BtnReportes"] = new string[3] { "\ud83d\udcca Reportes", "\ud83d\udcca Rapporter", "\ud83d\udcca Reports" },
		["LblReportes"] = new string[3] { "REPORTES", "RAPPORTER", "REPORTS" },
		["LblKundNr"] = new string[3] { "Kund Nr.:", "Kundnr:", "Customer No.:" },
		["BtnBuscar"] = new string[3] { "\ud83d\udd0d Buscar", "\ud83d\udd0d Sök", "\ud83d\udd0d Search" },
		["LblNombre"] = new string[3] { "Nombre:", "Namn:", "Name:" },
		["LblPersonnummer"] = new string[3] { "Personnummer:", "Personnummer:", "Personnummer:" },
		["LblMonto"] = new string[3] { "Monto Autogiro:", "Autogirobelopp:", "Autogiro amount:" },
		["LblAutogiro"] = new string[3] { "Autogiro:", "Autogiro:", "Autogiro:" },
		["ChkActivo"] = new string[3] { "Activo", "Aktiv", "Active" },
		["LblSwitch"] = new string[3] { "Switch:", "Switch:", "Switch:" },
		["LblMeses"] = new string[3] { "Meses Autogiro:", "Autogiromånader:", "Autogiro months:" },
		["LblAnio"] = new string[3] { "Año:", "År:", "Year:" },
		["BtnAgregar"] = new string[3] { "➕ Agregar", "➕ Lägg till", "➕ Add" },
		["BtnQuitar"] = new string[3] { "\ud83d\uddd1 Quitar seleccionado(s)", "\ud83d\uddd1 Ta bort markerade", "\ud83d\uddd1 Remove selected" },
		["LblFechaInicio"] = new string[3] { "Fecha inicio:", "Startdatum:", "Start date:" },
		["LblFechaFin"] = new string[3] { "Fecha fin:", "Slutdatum:", "End date:" },
		["Btn6Meses"] = new string[3] { "\ud83d\udcca 6 meses", "\ud83d\udcca 6 månader", "\ud83d\udcca 6 months" },
		["Btn9Meses"] = new string[3] { "\ud83d\udcca 9 meses", "\ud83d\udcca 9 månader", "\ud83d\udcca 9 months" },
		["Btn12Meses"] = new string[3] { "\ud83d\udcca 12 meses", "\ud83d\udcca 12 månader", "\ud83d\udcca 12 months" },
		["BtnGuardar"] = new string[3] { "\ud83d\udcbe Guardar", "\ud83d\udcbe Spara", "\ud83d\udcbe Save" },
		["BtnLimpiar"] = new string[3] { "\ud83e\uddf9 Limpiar", "\ud83e\uddf9 Rensa", "\ud83e\uddf9 Clear" },
		["EstadoIngrese"] = new string[3] { "Ingrese un número de cliente", "Ange ett kundnummer", "Enter a customer number" },
		["EstadoListo"] = new string[3] { "Listo. Ingrese un número de cliente", "Klar. Ange ett kundnummer", "Ready. Enter a customer number" },
		["EstadoBuscandoCliente"] = new string[3] { "Buscando cliente...", "Söker kund...", "Searching for customer..." },
		["EstadoBuscando"] = new string[3] { "Buscando...", "Söker...", "Searching..." },
		["EstadoClienteEncontrado"] = new string[3] { "Cliente {0} encontrado - {1} {2}", "Kund {0} hittad - {1} {2}", "Customer {0} found - {1} {2}" },
		["EstadoClienteCargado"] = new string[3] { "Cliente {0} cargado correctamente", "Kund {0} laddad", "Customer {0} loaded successfully" },
		["EstadoErrorBusqueda"] = new string[3] { "Error en la búsqueda", "Fel vid sökningen", "Search error" },
		["EstadoError"] = new string[3] { "Error", "Fel", "Error" },
		["EstadoAutogiroOn"] = new string[3] { "Autogiro activado - Seleccione año y meses", "Autogiro aktiverat - Välj år och månader", "Autogiro enabled - Select year and months" },
		["EstadoAutogiroOff"] = new string[3] { "Autogiro desactivado", "Autogiro avaktiverat", "Autogiro disabled" },
		["EstadoGuardadoPara"] = new string[3] { "Datos guardados para cliente {0}", "Uppgifter sparade för kund {0}", "Data saved for customer {0}" },
		["EstadoGuardado"] = new string[3] { "Guardado correctamente", "Sparat", "Saved successfully" },
		["EstadoGenerandoAutogiros"] = new string[3] { "Generando reporte de Autogiros...", "Skapar Autogiro-rapport...", "Generating Autogiro report..." },
		["EstadoGenerando"] = new string[3] { "Generando reporte...", "Skapar rapport...", "Generating report..." },
		["EstadoBuscandoVendedores"] = new string[3] { "Buscando vendedores...", "Söker säljare...", "Searching for salespeople..." },
		["EstadoProcesandoVendedor"] = new string[3] { "Procesando vendedor {0} de {1}...", "Bearbetar säljare {0} av {1}...", "Processing salesperson {0} of {1}..." },
		["EstadoReporteAutogirosOk"] = new string[3] { "Reporte de Autogiros generado", "Autogiro-rapport skapad", "Autogiro report generated" },
		["EstadoReporteOk"] = new string[3] { "Reporte generado", "Rapport skapad", "Report generated" },
		["EstadoReporteNOk"] = new string[3] { "Reporte de {0} meses generado", "Rapport {0} månader skapad", "{0}-month report generated" },
		["EstadoErrorReporte"] = new string[3] { "Error al generar reporte", "Fel vid skapande av rapport", "Report generation error" },
		["CapValidacion"] = new string[3] { "Validación", "Validering", "Validation" },
		["CapError"] = new string[3] { "Error", "Fel", "Error" },
		["CapExito"] = new string[3] { "Éxito", "Klart", "Success" },
		["CapAdvertencia"] = new string[3] { "Advertencia", "Varning", "Warning" },
		["CapNoEncontrado"] = new string[3] { "Cliente no encontrado", "Kund hittades inte", "Customer not found" },
		["CapConfirmarSalida"] = new string[3] { "Confirmar salida", "Bekräfta avslut", "Confirm exit" },
		["CapReporteAutogiros"] = new string[3] { "Reporte de Autogiros", "Autogiro-rapport", "Autogiro Report" },
		["CapReporteN"] = new string[3] { "Reporte {0} Meses", "Rapport {0} Månader", "{0}-Month Report" },
		["MsgIngreseCliente"] = new string[3] { "Ingrese un número de cliente.", "Ange ett kundnummer.", "Enter a customer number." },
		["MsgClienteInvalido"] = new string[3] { "Ingrese un número de cliente válido.", "Ange ett giltigt kundnummer.", "Enter a valid customer number." },
		["MsgNoEncontrado"] = new string[3] { "No se encontró el cliente con número: {0}", "Ingen kund hittades med nummer: {0}", "No customer found with number: {0}" },
		["MsgErrorBuscar"] = new string[3] { "Error al buscar: {0}", "Fel vid sökning: {0}", "Search error: {0}" },
		["MsgSeleccioneAnio"] = new string[3] { "Seleccione un año.", "Välj ett år.", "Select a year." },
		["MsgSeleccioneMes"] = new string[3] { "Seleccione al menos un mes para agregar.", "Välj minst en månad att lägga till.", "Select at least one month to add." },
		["MsgSeleccioneGestion"] = new string[3] { "Seleccione al menos una gestión de la lista para quitar.", "Välj minst en post i listan att ta bort.", "Select at least one entry from the list to remove." },
		["MsgPrimeroBusque"] = new string[3] { "Primero busque un cliente.", "Sök först en kund.", "Search for a customer first." },
		["MsgNoClienteCargado"] = new string[3] { "No hay un cliente cargado. Busque un cliente primero.", "Ingen kund är laddad. Sök en kund först.", "No customer loaded. Search for a customer first." },
		["MsgIngreseMonto"] = new string[3] { "Ingrese un monto para el Autogiro.", "Ange ett belopp för Autogirot.", "Enter an amount for the Autogiro." },
		["MsgMontoInvalido"] = new string[3] { "Ingrese un monto válido (solo números enteros, ejemplo: 1500).", "Ange ett giltigt belopp (endast heltal, t.ex. 1500).", "Enter a valid amount (whole numbers only, e.g. 1500)." },
		["MsgMontoMayorCero"] = new string[3] { "El monto debe ser mayor a 0.", "Beloppet måste vara större än 0.", "The amount must be greater than 0." },
		["MsgAgregueGestion"] = new string[3] { "Debe agregar al menos un mes/año para el Autogiro.", "Du måste lägga till minst en månad/år för Autogirot.", "You must add at least one month/year for the Autogiro." },
		["MsgGuardadoOk"] = new string[3] { "Datos guardados correctamente.", "Uppgifterna sparades.", "Data saved successfully." },
		["MsgNoActualizado"] = new string[3] { "No se actualizó ningún registro.", "Ingen post uppdaterades.", "No record was updated." },
		["MsgErrorGuardar"] = new string[3] { "Error al guardar: {0}", "Fel vid sparande: {0}", "Save error: {0}" },
		["MsgConfirmarSalida"] = new string[3] { "¿Está seguro que desea salir?", "Är du säker på att du vill avsluta?", "Are you sure you want to exit?" },
		["MsgFechaInvalida"] = new string[3] { "La fecha de inicio no puede ser mayor que la fecha fin.", "Startdatumet kan inte vara senare än slutdatumet.", "The start date cannot be later than the end date." },
		["MsgReporteGenerado"] = new string[3] { "Reporte generado correctamente:\n{0}\n\n¿Desea abrirlo ahora?", "Rapporten skapades:\n{0}\n\nVill du öppna den nu?", "Report generated successfully:\n{0}\n\nDo you want to open it now?" },
		["MsgErrorReporte"] = new string[3] { "Error al generar reporte: {0}", "Fel vid skapande av rapport: {0}", "Report generation error: {0}" },
		["DlgGuardarReporteAutogiros"] = new string[3] { "Guardar reporte de Autogiros", "Spara Autogiro-rapport", "Save Autogiro report" },
		["DlgGuardarReporteN"] = new string[3] { "Guardar reporte {0} meses", "Spara rapport {0} månader", "Save {0}-month report" },
		["FiltroExcel"] = new string[3] { "Archivos de Excel (*.xlsx)|*.xlsx", "Excel-filer (*.xlsx)|*.xlsx", "Excel files (*.xlsx)|*.xlsx" }
	};

	public static string Actual { get; set; } = "es";

	private static int Indice
	{
		get
		{
			string actual = Actual;
			if (!(actual == "sv"))
			{
				if (actual == "en")
				{
					return 2;
				}
				return 0;
			}
			return 1;
		}
	}

	public static string[] Meses => mesesPorIdioma[Indice];

	public static string ConvertirGestion(string gestion)
	{
		return ConvertirGestionAIdioma(gestion, Indice);
	}

	public static string ConvertirGestionASueco(string gestion)
	{
		return ConvertirGestionAIdioma(gestion, 1);
	}

	private static string ConvertirGestionAIdioma(string gestion, int idiomaDestino)
	{
		string[] array = gestion.Split(' ', 2);
		if (array.Length != 2)
		{
			return gestion;
		}
		int num = IndiceDeMes(array[0].Trim());
		if (num < 0)
		{
			return gestion;
		}
		return mesesPorIdioma[idiomaDestino][num] + " " + array[1].Trim();
	}

	private static int IndiceDeMes(string mes)
	{
		string[][] array = mesesPorIdioma;
		for (int i = 0; i < array.Length; i++)
		{
			int num = Array.FindIndex(array[i], (string m) => m.Equals(mes, StringComparison.OrdinalIgnoreCase));
			if (num >= 0)
			{
				return num;
			}
		}
		return -1;
	}

	public static string T(string clave)
	{
		if (!textos.TryGetValue(clave, out string[] value))
		{
			return clave;
		}
		return value[Indice];
	}

	public static string F(string clave, params object[] args)
	{
		return string.Format(T(clave), args);
	}
}
