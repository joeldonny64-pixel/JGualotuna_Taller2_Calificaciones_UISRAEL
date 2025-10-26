using System;
using System.Collections.Generic;
using System.Globalization;

namespace JGualotuna_Taller2_Calificaciones_UISRAEL;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        dpFecha.Date = DateTime.Today; // Fecha actual por defecto
    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        List<string> errores = new();

        // Verificar estudiante
        if (pickerEstudiante.SelectedItem == null)
            errores.Add("• Debe seleccionar un estudiante.");

        // Validar notas
        double seg1 = ValidarNota(txtSeg1.Text, "Seguimiento 1", errores);
        double exa1 = ValidarNota(txtExa1.Text, "Examen 1", errores);
        double seg2 = ValidarNota(txtSeg2.Text, "Seguimiento 2", errores);
        double exa2 = ValidarNota(txtExa2.Text, "Examen 2", errores);

        if (errores.Count > 0)
        {
            await DisplayAlert("Errores", string.Join("\n", errores), "Aceptar");
            return;
        }

        // Calcular parciales
        double parcial1 = (seg1 * 0.3) + (exa1 * 0.2);
        double parcial2 = (seg2 * 0.3) + (exa2 * 0.2);
        double notaFinal = parcial1 + parcial2;

        lblParcial1.Text = parcial1.ToString("0.00");
        lblParcial2.Text = parcial2.ToString("0.00");
        lblFinal.Text = notaFinal.ToString("0.00");

        // Determinar estado
        string estado;
        if (notaFinal >= 7)
            estado = "Aprobado";
        else if (notaFinal >= 5)
            estado = "Complementario";
        else
            estado = "Reprobado";

        lblEstado.Text = estado;

        // Mostrar en alerta
        string mensaje = $"Nombre: {pickerEstudiante.SelectedItem}\n" +
                         $"Fecha: {dpFecha.Date:dd/MM/yyyy}\n" +
                         $"Nota Parcial 1: {parcial1:0.00}\n" +
                         $"Nota Parcial 2: {parcial2:0.00}\n" +
                         $"Nota Final: {notaFinal:0.00}\n" +
                         $"Estado: {estado}";

        await DisplayAlert("Resultado del Estudiante", mensaje, "Aceptar");
    }

    private double ValidarNota(string? texto, string nombreCampo, List<string> errores)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            errores.Add($"• {nombreCampo}: campo vacío.");
            return 0;
        }

        if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
        {
            errores.Add($"• {nombreCampo}: ingrese un número válido.");
            return 0;
        }

        if (valor < 0 || valor > 10)
        {
            errores.Add($"• {nombreCampo}: debe estar entre 0 y 10.");
            return 0;
        }

        return valor;
    }
}
