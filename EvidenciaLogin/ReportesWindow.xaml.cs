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
using System.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace EvidenciaLogin
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ReportesWindow : Window
    {
        public ReportesWindow()
        {
            this.InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            var fichas = ManejadorFichas.Cargar();
            lvFichas.ItemsSource = fichas; 

            if (fichas.Count > 0)
            {
                txtTotal.Text = fichas.Count.ToString();
                txtPromedioEdad.Text = fichas.Average(f => f.Edad).ToString("F1");
            }
            else
            {
                txtTotal.Text = "0";
                txtPromedioEdad.Text = "0";
            }
        }
    }
}
