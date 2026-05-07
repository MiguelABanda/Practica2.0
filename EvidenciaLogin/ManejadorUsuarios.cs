using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using Windows.Storage;

namespace EvidenciaLogin
{
    public static class ManejadorUsuarios
    {
        // Guardamos en la carpeta local de la App para evitar errores de permisos
        private static string ruta = Path.Combine(ApplicationData.Current.LocalFolder.Path, "datos.json");

        public static List<Usuario> Cargar()
        {
            if (!File.Exists(ruta)) return new List<Usuario>();
            string json = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<List<Usuario>>(json) ?? new List<Usuario>();
        }

        public static void Guardar(Usuario user)
        {
            var lista = Cargar();
            lista.Add(user);
            string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ruta, json);
        }
    }
}