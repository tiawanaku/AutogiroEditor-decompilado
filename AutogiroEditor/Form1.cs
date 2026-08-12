using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using AutogiroEditor.Data;
using AutogiroEditor.Models;
using AutogiroEditor.Reports;

namespace AutogiroEditor;

public class Form1 : Form
{
	private Cliente? clienteActual;

	private bool cargandoCliente;

	private IContainer components;

	private Panel panelPrincipal;

	private Panel panelTitulo;

	private Guna2Panel panelDatos;

	private Panel panelEstado;

	private Label lblTitulo;

	private Label lblSubTitulo;

	private Label lblKundNr;

	private Label lblNombreCompleto;

	private Label lblAutogiro;

	private Label lblMeses;

	private Label lblEstado;

	private Guna2TextBox txtKundNr;

	private Guna2TextBox txtNombre;

	private Guna2TextBox txtApellido;

	private Guna2CheckBox chkAutogiro;

	private Label lblSwitch;

	private Guna2ToggleSwitch pnlSwitch;

	private CheckedListBox clbMeses;

	private Label lblAnioMeses;

	private Guna2ComboBox cboAnioMeses;

	private Guna2Button btnAgregarGestion;

	private ListBox lstGestiones;

	private Guna2Button btnQuitarGestion;

	private Label lblPersonnummer;

	private Guna2TextBox txtPersonnummer;

	private Label lblMontoAutogiro;

	private Guna2TextBox txtMontoAutogiro;

	private Guna2Button btnBuscar;

	private Guna2Button btnGuardar;

	private Guna2Button btnLimpiar;

	private Guna2Button btnSalir;

	private Guna2Button btnReportesAutogiro;

	private Guna2ComboBox cboIdioma;

	private ProgressBar progressBar;

	private Label lblEstadoTexto;

	private Label lblFechaInicio;

	private DateTimePicker dtpFechaInicio;

	private Label lblFechaFin;

	private DateTimePicker dtpFechaFin;

	private Guna2Button btnReporte6Meses;

	private Guna2Button btnReporte9Meses;

	private Guna2Button btnReporte12Meses;

	private Label label1;

	public Form1()
	{
		InitializeComponent();
		cboIdioma.SelectedIndex = 0;
		InicializarControles();
	}

	private void InicializarControles()
	{
		txtNombre.Clear();
		txtApellido.Clear();
		txtPersonnummer.Clear();
		txtMontoAutogiro.Text = "0";
		chkAutogiro.Checked = false;
		pnlSwitch.Checked = false;
		cboAnioMeses.Items.Clear();
		int year = DateTime.Now.Year;
		for (int i = year; i <= year + 5; i++)
		{
			cboAnioMeses.Items.Add(i);
		}
		cboAnioMeses.SelectedItem = year;
		MostrarControlesMeses(visible: false);
		progressBar.Visible = false;
		dtpFechaInicio.Value = DateTime.Now.AddMonths(-6);
		dtpFechaFin.Value = DateTime.Now;
		lblEstado.Text = Idioma.T("EstadoIngrese");
		lblEstadoTexto.Text = Idioma.T("EstadoListo");
		txtKundNr.Focus();
	}

	private void cboIdioma_SelectedIndexChanged(object sender, EventArgs e)
	{
		Idioma.Actual = cboIdioma.SelectedIndex switch
		{
			1 => "sv", 
			2 => "en", 
			_ => "es", 
		};
		AplicarIdioma();
	}

	private void AplicarIdioma()
	{
		Text = Idioma.T("Titulo");
		lblTitulo.Text = Idioma.T("Titulo");
		lblSubTitulo.Text = Idioma.T("SubTitulo");
		btnSalir.Text = Idioma.T("BtnSalir");
		btnReportesAutogiro.Text = Idioma.T("BtnReportes");
		label1.Text = Idioma.T("LblReportes");
		lblKundNr.Text = Idioma.T("LblKundNr");
		btnBuscar.Text = Idioma.T("BtnBuscar");
		lblNombreCompleto.Text = Idioma.T("LblNombre");
		lblPersonnummer.Text = Idioma.T("LblPersonnummer");
		lblMontoAutogiro.Text = Idioma.T("LblMonto");
		lblAutogiro.Text = Idioma.T("LblAutogiro");
		chkAutogiro.Text = Idioma.T("ChkActivo");
		lblSwitch.Text = Idioma.T("LblSwitch");
		lblMeses.Text = Idioma.T("LblMeses");
		lblAnioMeses.Text = Idioma.T("LblAnio");
		btnAgregarGestion.Text = Idioma.T("BtnAgregar");
		btnQuitarGestion.Text = Idioma.T("BtnQuitar");
		lblFechaInicio.Text = Idioma.T("LblFechaInicio");
		lblFechaFin.Text = Idioma.T("LblFechaFin");
		btnReporte6Meses.Text = Idioma.T("Btn6Meses");
		btnReporte9Meses.Text = Idioma.T("Btn9Meses");
		btnReporte12Meses.Text = Idioma.T("Btn12Meses");
		btnGuardar.Text = Idioma.T("BtnGuardar");
		btnLimpiar.Text = Idioma.T("BtnLimpiar");
		bool[] array = new bool[clbMeses.Items.Count];
		for (int i = 0; i < clbMeses.Items.Count; i++)
		{
			array[i] = clbMeses.GetItemChecked(i);
		}
		clbMeses.Items.Clear();
		CheckedListBox.ObjectCollection items = clbMeses.Items;
		object[] meses = Idioma.Meses;
		items.AddRange(meses);
		for (int j = 0; j < array.Length && j < clbMeses.Items.Count; j++)
		{
			clbMeses.SetItemChecked(j, array[j]);
		}
		for (int k = 0; k < lstGestiones.Items.Count; k++)
		{
			lstGestiones.Items[k] = Idioma.ConvertirGestion(lstGestiones.Items[k].ToString() ?? "");
		}
		lblEstado.Text = Idioma.T("EstadoIngrese");
		lblEstadoTexto.Text = Idioma.T("EstadoListo");
	}

	private void MostrarControlesMeses(bool visible)
	{
		lblAnioMeses.Visible = visible;
		cboAnioMeses.Visible = visible;
		btnAgregarGestion.Visible = visible;
		clbMeses.Visible = visible;
		lstGestiones.Visible = visible;
		btnQuitarGestion.Visible = visible;
	}

	private async void btnBuscar_Click(object sender, EventArgs e)
	{
		_ = 1;
		try
		{
			if (string.IsNullOrWhiteSpace(txtKundNr.Text))
			{
				MessageBox.Show(Idioma.T("MsgIngreseCliente"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				txtKundNr.Focus();
				return;
			}
			if (!int.TryParse(txtKundNr.Text, out var kundNr))
			{
				MessageBox.Show(Idioma.T("MsgClienteInvalido"), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				txtKundNr.Clear();
				txtKundNr.Focus();
				return;
			}
			progressBar.Visible = true;
			progressBar.Style = ProgressBarStyle.Marquee;
			lblEstado.Text = Idioma.T("EstadoBuscandoCliente");
			lblEstadoTexto.Text = Idioma.T("EstadoBuscando");
			btnBuscar.Enabled = false;
			await Task.Delay(500);
			ClienteDAO dao = new ClienteDAO();
			clienteActual = await Task.Run(() => dao.BuscarCliente(kundNr));
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			btnBuscar.Enabled = true;
			if (clienteActual == null)
			{
				MessageBox.Show(Idioma.F("MsgNoEncontrado", kundNr), Idioma.T("CapNoEncontrado"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				LimpiarCampos();
				return;
			}
			cargandoCliente = true;
			txtNombre.Text = clienteActual.Nombre;
			txtApellido.Text = clienteActual.Apellido;
			txtPersonnummer.Text = clienteActual.Personnummer;
			txtMontoAutogiro.Text = clienteActual.MontoAutogiro.ToString();
			chkAutogiro.Checked = clienteActual.Autogiro;
			pnlSwitch.Checked = clienteActual.Switch == "Si";
			lstGestiones.Items.Clear();
			if (clienteActual.Autogiro && !string.IsNullOrEmpty(clienteActual.MesesAutogiro))
			{
				string[] array = clienteActual.MesesAutogiro.Split(',');
				for (int num = 0; num < array.Length; num++)
				{
					string text = array[num].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						lstGestiones.Items.Add(Idioma.ConvertirGestion(text));
					}
				}
			}
			for (int num2 = 0; num2 < clbMeses.Items.Count; num2++)
			{
				clbMeses.SetItemChecked(num2, value: false);
			}
			MostrarControlesMeses(chkAutogiro.Checked);
			cargandoCliente = false;
			lblEstado.Text = Idioma.F("EstadoClienteEncontrado", kundNr, clienteActual.Nombre, clienteActual.Apellido);
			lblEstadoTexto.Text = Idioma.F("EstadoClienteCargado", kundNr);
		}
		catch (Exception ex)
		{
			progressBar.Visible = false;
			btnBuscar.Enabled = true;
			cargandoCliente = false;
			MessageBox.Show(Idioma.F("MsgErrorBuscar", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblEstado.Text = Idioma.T("EstadoErrorBusqueda");
			lblEstadoTexto.Text = Idioma.T("EstadoError");
		}
	}

	private void chkAutogiro_CheckedChanged(object sender, EventArgs e)
	{
		if (cargandoCliente)
		{
			return;
		}
		MostrarControlesMeses(chkAutogiro.Checked);
		if (chkAutogiro.Checked)
		{
			lblEstado.Text = Idioma.T("EstadoAutogiroOn");
			if (txtMontoAutogiro.Text == "0")
			{
				txtMontoAutogiro.Text = "";
			}
			for (int i = 0; i < clbMeses.Items.Count; i++)
			{
				clbMeses.SetItemChecked(i, value: false);
			}
			lstGestiones.Items.Clear();
		}
		else
		{
			lblEstado.Text = Idioma.T("EstadoAutogiroOff");
			txtMontoAutogiro.Text = "0";
			for (int j = 0; j < clbMeses.Items.Count; j++)
			{
				clbMeses.SetItemChecked(j, value: false);
			}
			lstGestiones.Items.Clear();
		}
	}


	private void btnAgregarGestion_Click(object sender, EventArgs e)
	{
		if (cboAnioMeses.SelectedItem == null)
		{
			MessageBox.Show(Idioma.T("MsgSeleccioneAnio"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		string text = cboAnioMeses.SelectedItem.ToString();
		List<string> list = new List<string>();
		for (int i = 0; i < clbMeses.Items.Count; i++)
		{
			if (clbMeses.GetItemChecked(i))
			{
				list.Add(clbMeses.Items[i].ToString());
			}
		}
		if (list.Count == 0)
		{
			MessageBox.Show(Idioma.T("MsgSeleccioneMes"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		foreach (string item in list)
		{
			string text2 = item + " " + text;
			if (!lstGestiones.Items.Contains(text2))
			{
				lstGestiones.Items.Add(text2);
			}
		}
		for (int j = 0; j < clbMeses.Items.Count; j++)
		{
			clbMeses.SetItemChecked(j, value: false);
		}
	}

	private void btnQuitarGestion_Click(object sender, EventArgs e)
	{
		if (lstGestiones.SelectedItems.Count == 0)
		{
			MessageBox.Show(Idioma.T("MsgSeleccioneGestion"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		foreach (object item in lstGestiones.SelectedItems.Cast<object>().ToList())
		{
			lstGestiones.Items.Remove(item);
		}
	}

	private void btnGuardar_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(txtKundNr.Text))
			{
				MessageBox.Show(Idioma.T("MsgPrimeroBusque"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (clienteActual == null)
			{
				MessageBox.Show(Idioma.T("MsgNoClienteCargado"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (chkAutogiro.Checked && string.IsNullOrWhiteSpace(txtMontoAutogiro.Text))
			{
				MessageBox.Show(Idioma.T("MsgIngreseMonto"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				txtMontoAutogiro.Focus();
				return;
			}
			int result = 0;
			if (!chkAutogiro.Checked)
			{
				result = 0;
				txtMontoAutogiro.Text = "0";
			}
			else
			{
				if (!int.TryParse(txtMontoAutogiro.Text, out result))
				{
					MessageBox.Show(Idioma.T("MsgMontoInvalido"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					txtMontoAutogiro.Focus();
					txtMontoAutogiro.SelectAll();
					return;
				}
				if (result <= 0)
				{
					MessageBox.Show(Idioma.T("MsgMontoMayorCero"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					txtMontoAutogiro.Focus();
					txtMontoAutogiro.SelectAll();
					return;
				}
			}
			clienteActual.Personnummer = txtPersonnummer.Text.Trim();
			clienteActual.MontoAutogiro = result;
			clienteActual.Autogiro = chkAutogiro.Checked;
			clienteActual.Switch = (pnlSwitch.Checked ? "Si" : "No");
			if (chkAutogiro.Checked)
			{
				if (lstGestiones.Items.Count == 0)
				{
					MessageBox.Show(Idioma.T("MsgAgregueGestion"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
				List<string> values = lstGestiones.Items.Cast<string>().Select(Idioma.ConvertirGestionASueco).ToList();
				clienteActual.MesesAutogiro = string.Join(", ", values);
			}
			else
			{
				clienteActual.MesesAutogiro = null;
			}
			if (new ClienteDAO().GuardarAutogiro(clienteActual))
			{
				MessageBox.Show(Idioma.T("MsgGuardadoOk"), Idioma.T("CapExito"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				lblEstado.Text = Idioma.F("EstadoGuardadoPara", clienteActual.KundNr);
				lblEstadoTexto.Text = Idioma.T("EstadoGuardado");
			}
			else
			{
				MessageBox.Show(Idioma.T("MsgNoActualizado"), Idioma.T("CapAdvertencia"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(Idioma.F("MsgErrorGuardar", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void btnLimpiar_Click(object sender, EventArgs e)
	{
		LimpiarCampos();
	}

	private void LimpiarCampos()
	{
		txtKundNr.Clear();
		txtNombre.Clear();
		txtApellido.Clear();
		txtPersonnummer.Clear();
		txtMontoAutogiro.Text = "0";
		chkAutogiro.Checked = false;
		pnlSwitch.Checked = false;
		MostrarControlesMeses(visible: false);
		for (int i = 0; i < clbMeses.Items.Count; i++)
		{
			clbMeses.SetItemChecked(i, value: false);
		}
		lstGestiones.Items.Clear();
		if (cboAnioMeses.Items.Count > 0)
		{
			cboAnioMeses.SelectedItem = DateTime.Now.Year;
		}
		dtpFechaInicio.Value = DateTime.Now.AddMonths(-6);
		dtpFechaFin.Value = DateTime.Now;
		clienteActual = null;
		lblEstado.Text = Idioma.T("EstadoIngrese");
		lblEstadoTexto.Text = Idioma.T("EstadoListo");
		txtKundNr.Focus();
	}

	private void txtKundNr_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\r')
		{
			btnBuscar_Click(sender, e);
		}
	}

	private void dtpFecha_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Enter)
		{
			e.Handled = true;
			e.SuppressKeyPress = true;
			SendKeys.Send("{RIGHT}");
		}
	}

	private void txtMontoAutogiro_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
		{
			e.Handled = true;
		}
	}

	private void btnSalir_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Idioma.T("MsgConfirmarSalida"), Idioma.T("CapConfirmarSalida"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			Application.Exit();
		}
	}

	private async void btnReportesAutogiro_Click(object sender, EventArgs e)
	{
		try
		{
			string rutaArchivo;
			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = Idioma.T("DlgGuardarReporteAutogiros");
				saveFileDialog.Filter = Idioma.T("FiltroExcel");
				saveFileDialog.FileName = "Autogiros.xlsx";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				rutaArchivo = saveFileDialog.FileName;
			}
			progressBar.Visible = true;
			progressBar.Style = ProgressBarStyle.Marquee;
			btnReportesAutogiro.Enabled = false;
			lblEstado.Text = Idioma.T("EstadoGenerandoAutogiros");
			lblEstadoTexto.Text = Idioma.T("EstadoGenerando");
			ReporteAutogiro reporteAutogiro = new ReporteAutogiro();
			await Task.Run(delegate
			{
				reporteAutogiro.ExportarAExcel(rutaArchivo);
			});
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			btnReportesAutogiro.Enabled = true;
			if (MessageBox.Show(Idioma.F("MsgReporteGenerado", rutaArchivo), Idioma.T("CapReporteAutogiros"), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(new ProcessStartInfo(rutaArchivo)
				{
					UseShellExecute = true
				});
			}
			lblEstado.Text = Idioma.T("EstadoReporteAutogirosOk");
			lblEstadoTexto.Text = Idioma.T("EstadoReporteOk");
		}
		catch (Exception ex)
		{
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			btnReportesAutogiro.Enabled = true;
			MessageBox.Show(Idioma.F("MsgErrorReporte", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblEstado.Text = Idioma.T("EstadoErrorReporte");
			lblEstadoTexto.Text = Idioma.T("EstadoError");
		}
	}

	private async void btnReporte6Meses_Click(object sender, EventArgs e)
	{
		try
		{
			DateTime fechaInicioUsuario = dtpFechaInicio.Value;
			DateTime fechaFinUsuario = dtpFechaFin.Value;
			if (fechaInicioUsuario > fechaFinUsuario)
			{
				MessageBox.Show(Idioma.T("MsgFechaInvalida"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			string rutaArchivo;
			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = Idioma.F("DlgGuardarReporteN", 6);
				saveFileDialog.Filter = Idioma.T("FiltroExcel");
				saveFileDialog.FileName = "6M.xlsx";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				rutaArchivo = saveFileDialog.FileName;
			}
			progressBar.Visible = true;
			progressBar.Style = ProgressBarStyle.Marquee;
			btnReporte6Meses.Enabled = false;
			lblEstado.Text = Idioma.T("EstadoBuscandoVendedores");
			lblEstadoTexto.Text = Idioma.T("EstadoGenerando");
			Progress<(int actual, int total)> progreso = new Progress<(int, int)>(delegate((int actual, int total) p)
			{
				progressBar.Style = ProgressBarStyle.Blocks;
				progressBar.Minimum = 0;
				progressBar.Maximum = p.total;
				progressBar.Value = p.actual;
				lblEstado.Text = Idioma.F("EstadoProcesandoVendedor", p.actual, p.total);
			});
			Reporte6meses reporte6 = new Reporte6meses();
			await Task.Run(delegate
			{
				reporte6.ExportarAExcel(fechaInicioUsuario, fechaFinUsuario, rutaArchivo, progreso);
			});
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte6Meses.Enabled = true;
			if (MessageBox.Show(Idioma.F("MsgReporteGenerado", rutaArchivo), Idioma.F("CapReporteN", 6), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(new ProcessStartInfo(rutaArchivo)
				{
					UseShellExecute = true
				});
			}
			lblEstado.Text = Idioma.F("EstadoReporteNOk", 6);
			lblEstadoTexto.Text = Idioma.T("EstadoReporteOk");
		}
		catch (Exception ex)
		{
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte6Meses.Enabled = true;
			MessageBox.Show(Idioma.F("MsgErrorReporte", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblEstado.Text = Idioma.T("EstadoErrorReporte");
			lblEstadoTexto.Text = Idioma.T("EstadoError");
		}
	}

	private async void btnReporte9Meses_Click(object sender, EventArgs e)
	{
		try
		{
			DateTime fechaInicioUsuario = dtpFechaInicio.Value;
			DateTime fechaFinUsuario = dtpFechaFin.Value;
			if (fechaInicioUsuario > fechaFinUsuario)
			{
				MessageBox.Show(Idioma.T("MsgFechaInvalida"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			string rutaArchivo;
			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = Idioma.F("DlgGuardarReporteN", 9);
				saveFileDialog.Filter = Idioma.T("FiltroExcel");
				saveFileDialog.FileName = "9M.xlsx";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				rutaArchivo = saveFileDialog.FileName;
			}
			progressBar.Visible = true;
			progressBar.Style = ProgressBarStyle.Marquee;
			btnReporte9Meses.Enabled = false;
			lblEstado.Text = Idioma.T("EstadoBuscandoVendedores");
			lblEstadoTexto.Text = Idioma.T("EstadoGenerando");
			Progress<(int actual, int total)> progreso = new Progress<(int, int)>(delegate((int actual, int total) p)
			{
				progressBar.Style = ProgressBarStyle.Blocks;
				progressBar.Minimum = 0;
				progressBar.Maximum = p.total;
				progressBar.Value = p.actual;
				lblEstado.Text = Idioma.F("EstadoProcesandoVendedor", p.actual, p.total);
			});
			Reporte9meses reporte9 = new Reporte9meses();
			await Task.Run(delegate
			{
				reporte9.ExportarAExcel(fechaInicioUsuario, fechaFinUsuario, rutaArchivo, progreso);
			});
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte9Meses.Enabled = true;
			if (MessageBox.Show(Idioma.F("MsgReporteGenerado", rutaArchivo), Idioma.F("CapReporteN", 9), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(new ProcessStartInfo(rutaArchivo)
				{
					UseShellExecute = true
				});
			}
			lblEstado.Text = Idioma.F("EstadoReporteNOk", 9);
			lblEstadoTexto.Text = Idioma.T("EstadoReporteOk");
		}
		catch (Exception ex)
		{
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte9Meses.Enabled = true;
			MessageBox.Show(Idioma.F("MsgErrorReporte", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblEstado.Text = Idioma.T("EstadoErrorReporte");
			lblEstadoTexto.Text = Idioma.T("EstadoError");
		}
	}

	private async void btnReporte12Meses_Click(object sender, EventArgs e)
	{
		try
		{
			DateTime fechaInicioUsuario = dtpFechaInicio.Value;
			DateTime fechaFinUsuario = dtpFechaFin.Value;
			if (fechaInicioUsuario > fechaFinUsuario)
			{
				MessageBox.Show(Idioma.T("MsgFechaInvalida"), Idioma.T("CapValidacion"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			string rutaArchivo;
			using (SaveFileDialog saveFileDialog = new SaveFileDialog())
			{
				saveFileDialog.Title = Idioma.F("DlgGuardarReporteN", 12);
				saveFileDialog.Filter = Idioma.T("FiltroExcel");
				saveFileDialog.FileName = "12M.xlsx";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				rutaArchivo = saveFileDialog.FileName;
			}
			progressBar.Visible = true;
			progressBar.Style = ProgressBarStyle.Marquee;
			btnReporte12Meses.Enabled = false;
			lblEstado.Text = Idioma.T("EstadoBuscandoVendedores");
			lblEstadoTexto.Text = Idioma.T("EstadoGenerando");
			Progress<(int actual, int total)> progreso = new Progress<(int, int)>(delegate((int actual, int total) p)
			{
				progressBar.Style = ProgressBarStyle.Blocks;
				progressBar.Minimum = 0;
				progressBar.Maximum = p.total;
				progressBar.Value = p.actual;
				lblEstado.Text = Idioma.F("EstadoProcesandoVendedor", p.actual, p.total);
			});
			Reporte12meses reporte12 = new Reporte12meses();
			await Task.Run(delegate
			{
				reporte12.ExportarAExcel(fechaInicioUsuario, fechaFinUsuario, rutaArchivo, progreso);
			});
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte12Meses.Enabled = true;
			if (MessageBox.Show(Idioma.F("MsgReporteGenerado", rutaArchivo), Idioma.F("CapReporteN", 12), MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(new ProcessStartInfo(rutaArchivo)
				{
					UseShellExecute = true
				});
			}
			lblEstado.Text = Idioma.F("EstadoReporteNOk", 12);
			lblEstadoTexto.Text = Idioma.T("EstadoReporteOk");
		}
		catch (Exception ex)
		{
			progressBar.Visible = false;
			progressBar.Style = ProgressBarStyle.Blocks;
			progressBar.Value = 0;
			btnReporte12Meses.Enabled = true;
			MessageBox.Show(Idioma.F("MsgErrorReporte", ex.Message), Idioma.T("CapError"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			lblEstado.Text = Idioma.T("EstadoErrorReporte");
			lblEstadoTexto.Text = Idioma.T("EstadoError");
		}
	}

	private void label1_Click(object sender, EventArgs e)
	{
	}

	private void lblMeses_Click(object sender, EventArgs e)
	{
	}

	private void panelTitulo_Paint(object sender, PaintEventArgs e)
	{
	}

	private void clbMeses_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.panelPrincipal = new System.Windows.Forms.Panel();
		this.panelTitulo = new System.Windows.Forms.Panel();
		this.lblTitulo = new System.Windows.Forms.Label();
		this.lblSubTitulo = new System.Windows.Forms.Label();
		this.btnSalir = new Guna.UI2.WinForms.Guna2Button();
		this.btnReportesAutogiro = new Guna.UI2.WinForms.Guna2Button();
		this.cboIdioma = new Guna.UI2.WinForms.Guna2ComboBox();
		this.panelDatos = new Guna.UI2.WinForms.Guna2Panel();
		this.label1 = new System.Windows.Forms.Label();
		this.lblKundNr = new System.Windows.Forms.Label();
		this.txtKundNr = new Guna.UI2.WinForms.Guna2TextBox();
		this.btnBuscar = new Guna.UI2.WinForms.Guna2Button();
		this.lblNombreCompleto = new System.Windows.Forms.Label();
		this.txtNombre = new Guna.UI2.WinForms.Guna2TextBox();
		this.txtApellido = new Guna.UI2.WinForms.Guna2TextBox();
		this.lblPersonnummer = new System.Windows.Forms.Label();
		this.txtPersonnummer = new Guna.UI2.WinForms.Guna2TextBox();
		this.lblMontoAutogiro = new System.Windows.Forms.Label();
		this.txtMontoAutogiro = new Guna.UI2.WinForms.Guna2TextBox();
		this.lblAutogiro = new System.Windows.Forms.Label();
		this.chkAutogiro = new Guna.UI2.WinForms.Guna2CheckBox();
		this.lblSwitch = new System.Windows.Forms.Label();
		this.pnlSwitch = new Guna.UI2.WinForms.Guna2ToggleSwitch();
		this.lblMeses = new System.Windows.Forms.Label();
		this.clbMeses = new System.Windows.Forms.CheckedListBox();
		this.lblAnioMeses = new System.Windows.Forms.Label();
		this.cboAnioMeses = new Guna.UI2.WinForms.Guna2ComboBox();
		this.btnAgregarGestion = new Guna.UI2.WinForms.Guna2Button();
		this.lstGestiones = new System.Windows.Forms.ListBox();
		this.btnQuitarGestion = new Guna.UI2.WinForms.Guna2Button();
		this.lblFechaInicio = new System.Windows.Forms.Label();
		this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
		this.lblFechaFin = new System.Windows.Forms.Label();
		this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
		this.btnReporte6Meses = new Guna.UI2.WinForms.Guna2Button();
		this.btnReporte9Meses = new Guna.UI2.WinForms.Guna2Button();
		this.btnReporte12Meses = new Guna.UI2.WinForms.Guna2Button();
		this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
		this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();
		this.progressBar = new System.Windows.Forms.ProgressBar();
		this.lblEstado = new System.Windows.Forms.Label();
		this.panelEstado = new System.Windows.Forms.Panel();
		this.lblEstadoTexto = new System.Windows.Forms.Label();
		this.panelPrincipal.SuspendLayout();
		this.panelTitulo.SuspendLayout();
		this.panelDatos.SuspendLayout();
		this.panelEstado.SuspendLayout();
		base.SuspendLayout();
		this.panelPrincipal.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
		this.panelPrincipal.Controls.Add(this.panelTitulo);
		this.panelPrincipal.Controls.Add(this.panelDatos);
		this.panelPrincipal.Controls.Add(this.panelEstado);
		this.panelPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelPrincipal.Location = new System.Drawing.Point(0, 0);
		this.panelPrincipal.Name = "panelPrincipal";
		this.panelPrincipal.Padding = new System.Windows.Forms.Padding(10);
		this.panelPrincipal.Size = new System.Drawing.Size(700, 765);
		this.panelPrincipal.TabIndex = 0;
		this.panelTitulo.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.panelTitulo.Controls.Add(this.lblTitulo);
		this.panelTitulo.Controls.Add(this.lblSubTitulo);
		this.panelTitulo.Controls.Add(this.btnSalir);
		this.panelTitulo.Controls.Add(this.btnReportesAutogiro);
		this.panelTitulo.Controls.Add(this.cboIdioma);
		this.panelTitulo.Location = new System.Drawing.Point(10, 10);
		this.panelTitulo.Name = "panelTitulo";
		this.panelTitulo.Size = new System.Drawing.Size(680, 70);
		this.panelTitulo.TabIndex = 0;
		this.panelTitulo.Paint += new System.Windows.Forms.PaintEventHandler(panelTitulo_Paint);
		this.lblTitulo.AutoSize = true;
		this.lblTitulo.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
		this.lblTitulo.ForeColor = System.Drawing.Color.White;
		this.lblTitulo.Location = new System.Drawing.Point(15, 12);
		this.lblTitulo.Name = "lblTitulo";
		this.lblTitulo.Size = new System.Drawing.Size(190, 30);
		this.lblTitulo.TabIndex = 0;
		this.lblTitulo.Text = "Gestión Autogiro";
		this.lblSubTitulo.AutoSize = true;
		this.lblSubTitulo.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.lblSubTitulo.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblSubTitulo.ForeColor = System.Drawing.Color.FromArgb(189, 195, 199);
		this.lblSubTitulo.Location = new System.Drawing.Point(18, 42);
		this.lblSubTitulo.Name = "lblSubTitulo";
		this.lblSubTitulo.Size = new System.Drawing.Size(134, 15);
		this.lblSubTitulo.TabIndex = 1;
		this.lblSubTitulo.Text = "Buscar y editar Autogiro";
		this.btnSalir.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.btnSalir.FillColor = System.Drawing.Color.FromArgb(192, 57, 43);
		this.btnSalir.BorderRadius = 14;
		this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnSalir.ForeColor = System.Drawing.Color.White;
		this.btnSalir.Location = new System.Drawing.Point(580, 18);
		this.btnSalir.Name = "btnSalir";
		this.btnSalir.Size = new System.Drawing.Size(80, 28);
		this.btnSalir.TabIndex = 10;
		this.btnSalir.Text = "✖ Salir";
		this.btnSalir.Click += new System.EventHandler(btnSalir_Click);
		this.btnReportesAutogiro.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.btnReportesAutogiro.FillColor = System.Drawing.Color.FromArgb(46, 204, 113);
		this.btnReportesAutogiro.BorderRadius = 14;
		this.btnReportesAutogiro.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnReportesAutogiro.ForeColor = System.Drawing.Color.White;
		this.btnReportesAutogiro.Location = new System.Drawing.Point(470, 18);
		this.btnReportesAutogiro.Name = "btnReportesAutogiro";
		this.btnReportesAutogiro.Size = new System.Drawing.Size(100, 28);
		this.btnReportesAutogiro.TabIndex = 11;
		this.btnReportesAutogiro.Text = "\ud83d\udcca Reportes";
		this.btnReportesAutogiro.Click += new System.EventHandler(btnReportesAutogiro_Click);
		this.cboIdioma.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboIdioma.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
		this.cboIdioma.BorderRadius = 10;
		this.cboIdioma.FillColor = System.Drawing.Color.FromArgb(73, 94, 115);
		this.cboIdioma.ForeColor = System.Drawing.Color.White;
		this.cboIdioma.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cboIdioma.FormattingEnabled = true;
		this.cboIdioma.Items.AddRange(new object[] { "Español", "Svenska", "English" });
		this.cboIdioma.Location = new System.Drawing.Point(350, 20);
		this.cboIdioma.Name = "cboIdioma";
		this.cboIdioma.Size = new System.Drawing.Size(110, 23);
		this.cboIdioma.TabIndex = 12;
		this.cboIdioma.SelectedIndexChanged += new System.EventHandler(cboIdioma_SelectedIndexChanged);
		this.panelDatos.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
		this.panelDatos.FillColor = System.Drawing.Color.White;
		this.panelDatos.BorderRadius = 14;
		this.panelDatos.Controls.Add(this.label1);
		this.panelDatos.Controls.Add(this.lblKundNr);
		this.panelDatos.Controls.Add(this.txtKundNr);
		this.panelDatos.Controls.Add(this.btnBuscar);
		this.panelDatos.Controls.Add(this.lblNombreCompleto);
		this.panelDatos.Controls.Add(this.txtNombre);
		this.panelDatos.Controls.Add(this.txtApellido);
		this.panelDatos.Controls.Add(this.lblPersonnummer);
		this.panelDatos.Controls.Add(this.txtPersonnummer);
		this.panelDatos.Controls.Add(this.lblMontoAutogiro);
		this.panelDatos.Controls.Add(this.txtMontoAutogiro);
		this.panelDatos.Controls.Add(this.lblAutogiro);
		this.panelDatos.Controls.Add(this.chkAutogiro);
		this.panelDatos.Controls.Add(this.lblSwitch);
		this.panelDatos.Controls.Add(this.pnlSwitch);
		this.panelDatos.Controls.Add(this.lblMeses);
		this.panelDatos.Controls.Add(this.clbMeses);
		this.panelDatos.Controls.Add(this.lblAnioMeses);
		this.panelDatos.Controls.Add(this.cboAnioMeses);
		this.panelDatos.Controls.Add(this.btnAgregarGestion);
		this.panelDatos.Controls.Add(this.lstGestiones);
		this.panelDatos.Controls.Add(this.btnQuitarGestion);
		this.panelDatos.Controls.Add(this.lblFechaInicio);
		this.panelDatos.Controls.Add(this.dtpFechaInicio);
		this.panelDatos.Controls.Add(this.lblFechaFin);
		this.panelDatos.Controls.Add(this.dtpFechaFin);
		this.panelDatos.Controls.Add(this.btnReporte6Meses);
		this.panelDatos.Controls.Add(this.btnReporte9Meses);
		this.panelDatos.Controls.Add(this.btnReporte12Meses);
		this.panelDatos.Controls.Add(this.btnGuardar);
		this.panelDatos.Controls.Add(this.btnLimpiar);
		this.panelDatos.Controls.Add(this.progressBar);
		this.panelDatos.Controls.Add(this.lblEstado);
		this.panelDatos.Location = new System.Drawing.Point(10, 90);
		this.panelDatos.Name = "panelDatos";
		this.panelDatos.Padding = new System.Windows.Forms.Padding(15);
		this.panelDatos.Size = new System.Drawing.Size(680, 615);
		this.panelDatos.TabIndex = 1;
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.White;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold);
		this.label1.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.label1.Location = new System.Drawing.Point(260, 386);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(110, 28);
		this.label1.TabIndex = 25;
		this.label1.Text = "REPORTES";
		this.label1.Click += new System.EventHandler(label1_Click);
		this.lblKundNr.AutoSize = true;
		this.lblKundNr.BackColor = System.Drawing.Color.White;
		this.lblKundNr.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblKundNr.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblKundNr.Location = new System.Drawing.Point(15, 15);
		this.lblKundNr.Name = "lblKundNr";
		this.lblKundNr.Size = new System.Drawing.Size(71, 19);
		this.lblKundNr.TabIndex = 0;
		this.lblKundNr.Text = "Kund Nr.:";
		this.txtKundNr.BackColor = System.Drawing.Color.White;
		this.txtKundNr.BorderRadius = 12;
		this.txtKundNr.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtKundNr.Location = new System.Drawing.Point(110, 12);
		this.txtKundNr.Name = "txtKundNr";
		this.txtKundNr.Size = new System.Drawing.Size(120, 25);
		this.txtKundNr.TabIndex = 1;
		this.txtKundNr.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtKundNr_KeyPress);
		this.btnBuscar.BackColor = System.Drawing.Color.White;
		this.btnBuscar.FillColor = System.Drawing.Color.FromArgb(41, 128, 185);
		this.btnBuscar.BorderRadius = 15;
		this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.btnBuscar.ForeColor = System.Drawing.Color.White;
		this.btnBuscar.Location = new System.Drawing.Point(240, 10);
		this.btnBuscar.Name = "btnBuscar";
		this.btnBuscar.Size = new System.Drawing.Size(100, 30);
		this.btnBuscar.TabIndex = 2;
		this.btnBuscar.Text = "\ud83d\udd0d Buscar";
		this.btnBuscar.Click += new System.EventHandler(btnBuscar_Click);
		this.lblNombreCompleto.AutoSize = true;
		this.lblNombreCompleto.BackColor = System.Drawing.Color.White;
		this.lblNombreCompleto.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblNombreCompleto.Location = new System.Drawing.Point(15, 55);
		this.lblNombreCompleto.Name = "lblNombreCompleto";
		this.lblNombreCompleto.Size = new System.Drawing.Size(69, 19);
		this.lblNombreCompleto.TabIndex = 3;
		this.lblNombreCompleto.Text = "Nombre:";
		this.txtNombre.BackColor = System.Drawing.Color.White;
		this.txtNombre.BorderRadius = 12;
		this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtNombre.Location = new System.Drawing.Point(110, 52);
		this.txtNombre.Name = "txtNombre";
		this.txtNombre.ReadOnly = true;
		this.txtNombre.Size = new System.Drawing.Size(160, 25);
		this.txtNombre.TabIndex = 4;
		this.txtApellido.BackColor = System.Drawing.Color.White;
		this.txtApellido.BorderRadius = 12;
		this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtApellido.Location = new System.Drawing.Point(280, 52);
		this.txtApellido.Name = "txtApellido";
		this.txtApellido.ReadOnly = true;
		this.txtApellido.Size = new System.Drawing.Size(160, 25);
		this.txtApellido.TabIndex = 5;
		this.lblPersonnummer.AutoSize = true;
		this.lblPersonnummer.BackColor = System.Drawing.Color.White;
		this.lblPersonnummer.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblPersonnummer.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblPersonnummer.Location = new System.Drawing.Point(15, 95);
		this.lblPersonnummer.Name = "lblPersonnummer";
		this.lblPersonnummer.Size = new System.Drawing.Size(116, 19);
		this.lblPersonnummer.TabIndex = 6;
		this.lblPersonnummer.Text = "Personnummer:";
		this.txtPersonnummer.BackColor = System.Drawing.Color.White;
		this.txtPersonnummer.BorderRadius = 12;
		this.txtPersonnummer.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtPersonnummer.Location = new System.Drawing.Point(143, 92);
		this.txtPersonnummer.Name = "txtPersonnummer";
		this.txtPersonnummer.Size = new System.Drawing.Size(180, 25);
		this.txtPersonnummer.TabIndex = 7;
		this.lblMontoAutogiro.AutoSize = true;
		this.lblMontoAutogiro.BackColor = System.Drawing.Color.White;
		this.lblMontoAutogiro.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblMontoAutogiro.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblMontoAutogiro.Location = new System.Drawing.Point(333, 144);
		this.lblMontoAutogiro.Name = "lblMontoAutogiro";
		this.lblMontoAutogiro.Size = new System.Drawing.Size(121, 19);
		this.lblMontoAutogiro.TabIndex = 8;
		this.lblMontoAutogiro.Text = "Monto Autogiro:";
		this.txtMontoAutogiro.BackColor = System.Drawing.Color.White;
		this.txtMontoAutogiro.BorderRadius = 12;
		this.txtMontoAutogiro.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtMontoAutogiro.Location = new System.Drawing.Point(460, 143);
		this.txtMontoAutogiro.Name = "txtMontoAutogiro";
		this.txtMontoAutogiro.Size = new System.Drawing.Size(120, 25);
		this.txtMontoAutogiro.TabIndex = 9;
		this.txtMontoAutogiro.Text = "0";
		this.txtMontoAutogiro.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtMontoAutogiro.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtMontoAutogiro_KeyPress);
		this.lblAutogiro.AutoSize = true;
		this.lblAutogiro.BackColor = System.Drawing.Color.White;
		this.lblAutogiro.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblAutogiro.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblAutogiro.Location = new System.Drawing.Point(18, 144);
		this.lblAutogiro.Name = "lblAutogiro";
		this.lblAutogiro.Size = new System.Drawing.Size(73, 19);
		this.lblAutogiro.TabIndex = 10;
		this.lblAutogiro.Text = "Autogiro:";
		this.chkAutogiro.AutoSize = true;
		this.chkAutogiro.BackColor = System.Drawing.Color.White;
		this.chkAutogiro.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.chkAutogiro.Location = new System.Drawing.Point(115, 144);
		this.chkAutogiro.Name = "chkAutogiro";
		this.chkAutogiro.Size = new System.Drawing.Size(66, 23);
		this.chkAutogiro.TabIndex = 11;
		this.chkAutogiro.Text = "Activo";
		this.chkAutogiro.CheckedChanged += new System.EventHandler(chkAutogiro_CheckedChanged);
		this.lblSwitch.AutoSize = true;
		this.lblSwitch.BackColor = System.Drawing.Color.White;
		this.lblSwitch.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblSwitch.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblSwitch.Location = new System.Drawing.Point(200, 144);
		this.lblSwitch.Name = "lblSwitch";
		this.lblSwitch.Size = new System.Drawing.Size(60, 19);
		this.lblSwitch.TabIndex = 32;
		this.lblSwitch.Text = "Switch:";
		this.pnlSwitch.BackColor = System.Drawing.Color.White;
		this.pnlSwitch.CheckedState.FillColor = System.Drawing.Color.FromArgb(46, 204, 113);
		this.pnlSwitch.UncheckedState.FillColor = System.Drawing.Color.FromArgb(189, 195, 199);
		this.pnlSwitch.Location = new System.Drawing.Point(263, 144);
		this.pnlSwitch.Name = "pnlSwitch";
		this.pnlSwitch.Size = new System.Drawing.Size(46, 22);
		this.pnlSwitch.TabIndex = 33;
		this.lblMeses.AutoSize = true;
		this.lblMeses.BackColor = System.Drawing.Color.White;
		this.lblMeses.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblMeses.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblMeses.Location = new System.Drawing.Point(15, 188);
		this.lblMeses.Name = "lblMeses";
		this.lblMeses.Size = new System.Drawing.Size(118, 19);
		this.lblMeses.TabIndex = 12;
		this.lblMeses.Text = "Meses Autogiro:";
		this.lblMeses.Click += new System.EventHandler(lblMeses_Click);
		this.clbMeses.CheckOnClick = true;
		this.clbMeses.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.clbMeses.FormattingEnabled = true;
		this.clbMeses.Items.AddRange(new object[] { "Januari", "Februari", "Mars", "April", "Maj", "Juni", "Juli", "Augusti", "September", "Oktober", "November", "December" });
		this.clbMeses.Location = new System.Drawing.Point(15, 250);
		this.clbMeses.Name = "clbMeses";
		this.clbMeses.Size = new System.Drawing.Size(135, 115);
		this.clbMeses.TabIndex = 13;
		this.clbMeses.Visible = false;
		this.lblAnioMeses.AutoSize = true;
		this.lblAnioMeses.BackColor = System.Drawing.Color.White;
		this.lblAnioMeses.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.lblAnioMeses.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblAnioMeses.Location = new System.Drawing.Point(15, 219);
		this.lblAnioMeses.Name = "lblAnioMeses";
		this.lblAnioMeses.Size = new System.Drawing.Size(33, 15);
		this.lblAnioMeses.TabIndex = 30;
		this.lblAnioMeses.Text = "Año:";
		this.lblAnioMeses.Visible = false;
		this.cboAnioMeses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboAnioMeses.BackColor = System.Drawing.Color.White;
		this.cboAnioMeses.BorderRadius = 8;
		this.cboAnioMeses.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cboAnioMeses.FormattingEnabled = true;
		this.cboAnioMeses.Location = new System.Drawing.Point(55, 215);
		this.cboAnioMeses.Name = "cboAnioMeses";
		this.cboAnioMeses.Size = new System.Drawing.Size(95, 27);
		this.cboAnioMeses.TabIndex = 31;
		this.cboAnioMeses.Visible = false;
		this.btnAgregarGestion.BackColor = System.Drawing.Color.White;
		this.btnAgregarGestion.FillColor = System.Drawing.Color.FromArgb(52, 152, 219);
		this.btnAgregarGestion.BorderRadius = 12;
		this.btnAgregarGestion.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.btnAgregarGestion.ForeColor = System.Drawing.Color.White;
		this.btnAgregarGestion.Location = new System.Drawing.Point(160, 215);
		this.btnAgregarGestion.Name = "btnAgregarGestion";
		this.btnAgregarGestion.Size = new System.Drawing.Size(110, 27);
		this.btnAgregarGestion.TabIndex = 32;
		this.btnAgregarGestion.Text = "➕ Agregar";
		this.btnAgregarGestion.Visible = false;
		this.btnAgregarGestion.Click += new System.EventHandler(btnAgregarGestion_Click);
		this.lstGestiones.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lstGestiones.FormattingEnabled = true;
		this.lstGestiones.ItemHeight = 15;
		this.lstGestiones.Location = new System.Drawing.Point(160, 250);
		this.lstGestiones.Name = "lstGestiones";
		this.lstGestiones.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		this.lstGestiones.Size = new System.Drawing.Size(170, 90);
		this.lstGestiones.TabIndex = 33;
		this.lstGestiones.Visible = false;
		this.btnQuitarGestion.BackColor = System.Drawing.Color.White;
		this.btnQuitarGestion.FillColor = System.Drawing.Color.FromArgb(192, 57, 43);
		this.btnQuitarGestion.BorderRadius = 11;
		this.btnQuitarGestion.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.btnQuitarGestion.ForeColor = System.Drawing.Color.White;
		this.btnQuitarGestion.Location = new System.Drawing.Point(160, 345);
		this.btnQuitarGestion.Name = "btnQuitarGestion";
		this.btnQuitarGestion.Size = new System.Drawing.Size(170, 25);
		this.btnQuitarGestion.TabIndex = 34;
		this.btnQuitarGestion.Text = "\ud83d\uddd1 Quitar seleccionado(s)";
		this.btnQuitarGestion.Visible = false;
		this.btnQuitarGestion.Click += new System.EventHandler(btnQuitarGestion_Click);
		this.lblFechaInicio.AutoSize = true;
		this.lblFechaInicio.BackColor = System.Drawing.Color.White;
		this.lblFechaInicio.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblFechaInicio.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblFechaInicio.Location = new System.Drawing.Point(15, 420);
		this.lblFechaInicio.Name = "lblFechaInicio";
		this.lblFechaInicio.Size = new System.Drawing.Size(91, 19);
		this.lblFechaInicio.TabIndex = 14;
		this.lblFechaInicio.Text = "Fecha inicio:";
		this.dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
		this.dtpFechaInicio.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this.dtpFechaInicio.Location = new System.Drawing.Point(130, 417);
		this.dtpFechaInicio.Name = "dtpFechaInicio";
		this.dtpFechaInicio.Size = new System.Drawing.Size(130, 25);
		this.dtpFechaInicio.TabIndex = 15;
		this.dtpFechaInicio.Value = new System.DateTime(2026, 7, 21, 9, 59, 6, 947);
		this.dtpFechaInicio.KeyDown += new System.Windows.Forms.KeyEventHandler(dtpFecha_KeyDown);
		this.lblFechaFin.AutoSize = true;
		this.lblFechaFin.BackColor = System.Drawing.Color.White;
		this.lblFechaFin.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblFechaFin.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblFechaFin.Location = new System.Drawing.Point(15, 455);
		this.lblFechaFin.Name = "lblFechaFin";
		this.lblFechaFin.Size = new System.Drawing.Size(72, 19);
		this.lblFechaFin.TabIndex = 16;
		this.lblFechaFin.Text = "Fecha fin:";
		this.dtpFechaFin.CustomFormat = "dd/MM/yyyy";
		this.dtpFechaFin.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		this.dtpFechaFin.Location = new System.Drawing.Point(130, 452);
		this.dtpFechaFin.Name = "dtpFechaFin";
		this.dtpFechaFin.Size = new System.Drawing.Size(130, 25);
		this.dtpFechaFin.TabIndex = 17;
		this.dtpFechaFin.Value = new System.DateTime(2026, 7, 21, 9, 59, 6, 951);
		this.dtpFechaFin.KeyDown += new System.Windows.Forms.KeyEventHandler(dtpFecha_KeyDown);
		this.btnReporte6Meses.BackColor = System.Drawing.Color.White;
		this.btnReporte6Meses.FillColor = System.Drawing.Color.FromArgb(52, 152, 219);
		this.btnReporte6Meses.BorderRadius = 8;
		this.btnReporte6Meses.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnReporte6Meses.ForeColor = System.Drawing.Color.White;
		this.btnReporte6Meses.Location = new System.Drawing.Point(15, 495);
		this.btnReporte6Meses.Name = "btnReporte6Meses";
		this.btnReporte6Meses.Size = new System.Drawing.Size(105, 30);
		this.btnReporte6Meses.TabIndex = 18;
		this.btnReporte6Meses.Text = "\ud83d\udcca 6 meses";
		this.btnReporte6Meses.Click += new System.EventHandler(btnReporte6Meses_Click);
		this.btnReporte9Meses.BackColor = System.Drawing.Color.White;
		this.btnReporte9Meses.FillColor = System.Drawing.Color.FromArgb(52, 152, 219);
		this.btnReporte9Meses.BorderRadius = 8;
		this.btnReporte9Meses.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnReporte9Meses.ForeColor = System.Drawing.Color.White;
		this.btnReporte9Meses.Location = new System.Drawing.Point(125, 495);
		this.btnReporte9Meses.Name = "btnReporte9Meses";
		this.btnReporte9Meses.Size = new System.Drawing.Size(105, 30);
		this.btnReporte9Meses.TabIndex = 19;
		this.btnReporte9Meses.Text = "\ud83d\udcca 9 meses";
		this.btnReporte9Meses.Click += new System.EventHandler(btnReporte9Meses_Click);
		this.btnReporte12Meses.BackColor = System.Drawing.Color.White;
		this.btnReporte12Meses.FillColor = System.Drawing.Color.FromArgb(52, 152, 219);
		this.btnReporte12Meses.BorderRadius = 8;
		this.btnReporte12Meses.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnReporte12Meses.ForeColor = System.Drawing.Color.White;
		this.btnReporte12Meses.Location = new System.Drawing.Point(235, 495);
		this.btnReporte12Meses.Name = "btnReporte12Meses";
		this.btnReporte12Meses.Size = new System.Drawing.Size(105, 30);
		this.btnReporte12Meses.TabIndex = 20;
		this.btnReporte12Meses.Text = "\ud83d\udcca 12 meses";
		this.btnReporte12Meses.Click += new System.EventHandler(btnReporte12Meses_Click);
		this.btnGuardar.BackColor = System.Drawing.Color.White;
		this.btnGuardar.FillColor = System.Drawing.Color.FromArgb(39, 174, 96);
		this.btnGuardar.BorderRadius = 10;
		this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.btnGuardar.ForeColor = System.Drawing.Color.White;
		this.btnGuardar.Location = new System.Drawing.Point(374, 288);
		this.btnGuardar.Name = "btnGuardar";
		this.btnGuardar.Size = new System.Drawing.Size(120, 30);
		this.btnGuardar.TabIndex = 21;
		this.btnGuardar.Text = "\ud83d\udcbe Guardar";
		this.btnGuardar.Click += new System.EventHandler(btnGuardar_Click);
		this.btnLimpiar.BackColor = System.Drawing.Color.White;
		this.btnLimpiar.FillColor = System.Drawing.Color.FromArgb(241, 196, 15);
		this.btnLimpiar.BorderRadius = 10;
		this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.btnLimpiar.ForeColor = System.Drawing.Color.White;
		this.btnLimpiar.Location = new System.Drawing.Point(509, 288);
		this.btnLimpiar.Name = "btnLimpiar";
		this.btnLimpiar.Size = new System.Drawing.Size(120, 30);
		this.btnLimpiar.TabIndex = 22;
		this.btnLimpiar.Text = "\ud83e\uddf9 Limpiar";
		this.btnLimpiar.Click += new System.EventHandler(btnLimpiar_Click);
		this.progressBar.Location = new System.Drawing.Point(15, 545);
		this.progressBar.Name = "progressBar";
		this.progressBar.Size = new System.Drawing.Size(645, 15);
		this.progressBar.TabIndex = 23;
		this.progressBar.Visible = false;
		this.lblEstado.AutoSize = true;
		this.lblEstado.BackColor = System.Drawing.Color.White;
		this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);
		this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
		this.lblEstado.Location = new System.Drawing.Point(15, 575);
		this.lblEstado.Name = "lblEstado";
		this.lblEstado.Size = new System.Drawing.Size(158, 15);
		this.lblEstado.TabIndex = 24;
		this.lblEstado.Text = "Ingrese un número de cliente";
		this.panelEstado.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
		this.panelEstado.Controls.Add(this.lblEstadoTexto);
		this.panelEstado.Location = new System.Drawing.Point(10, 715);
		this.panelEstado.Name = "panelEstado";
		this.panelEstado.Size = new System.Drawing.Size(680, 30);
		this.panelEstado.TabIndex = 11;
		this.lblEstadoTexto.AutoSize = true;
		this.lblEstadoTexto.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblEstadoTexto.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
		this.lblEstadoTexto.Location = new System.Drawing.Point(10, 7);
		this.lblEstadoTexto.Name = "lblEstadoTexto";
		this.lblEstadoTexto.Size = new System.Drawing.Size(192, 15);
		this.lblEstadoTexto.TabIndex = 0;
		this.lblEstadoTexto.Text = "Listo. Ingrese un número de cliente";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(700, 765);
		base.Controls.Add(this.panelPrincipal);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Gestión Autogiro";
		this.panelPrincipal.ResumeLayout(false);
		this.panelTitulo.ResumeLayout(false);
		this.panelTitulo.PerformLayout();
		this.panelDatos.ResumeLayout(false);
		this.panelDatos.PerformLayout();
		this.panelEstado.ResumeLayout(false);
		this.panelEstado.PerformLayout();
		base.ResumeLayout(false);
	}
}
