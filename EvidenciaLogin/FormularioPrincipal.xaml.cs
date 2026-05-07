using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace EvidenciaLogin
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FormularioPrincipal : Window
    {
        public FormularioPrincipal()
        {
            this.InitializeComponent();
            this.Title = "Ficha Personal";
        }
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Determinamos el nivel de inglés basado en qué CheckBox está marcado
            string nivel = cbBajo.IsChecked == true ? "Bajo" :
                           cbMedio.IsChecked == true ? "Medio" :
                           cbAlto.IsChecked == true ? "Alto" : "No especificado";

            var nuevaFicha = new Ficha
            {
                Nombre = txtNombre.Text,
                Apellidos = txtApellidos.Text,
                Edad = nbEdad.Value,
                Ciudad = txtCiudad.Text,
                Pais = txtPais.Text,
                Estudios = txtEstudios.Text,
                NivelIngles = nivel,
                Carnet = txtCarnet.Text
            };

            ManejadorFichas.Guardar(nuevaFicha);

            // Opcional: Abrir la ventana de reportes después de guardar
            var ventanaReportes = new ReportesWindow();
            ventanaReportes.Activate();
        }
    }
}
