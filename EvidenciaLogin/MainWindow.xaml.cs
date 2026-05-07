using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;
using System;

namespace EvidenciaLogin
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
            this.Title = "Login de Evidencia";
        }

        private void btnCrear_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Password)) return;

            var nuevo = new Usuario { Username = txtUser.Text, Password = txtPass.Password };
            ManejadorUsuarios.Guardar(nuevo);

            txtUser.Text = ""; txtPass.Password = "";
           
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var lista = ManejadorUsuarios.Cargar();
            var loginValido = lista.Any(u => u.Username == txtUser.Text && u.Password == txtPass.Password);

            if (loginValido)
            {
                
                var frmPrincipal = new FormularioPrincipal();
                frmPrincipal.Activate();
                this.Close(); 
            }
        }
    }
}