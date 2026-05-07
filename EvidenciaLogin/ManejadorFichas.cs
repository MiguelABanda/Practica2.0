using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Windows.Storage;

namespace EvidenciaLogin
{
    public static class ManejadorFichas
    {
        private static string ruta = Path.Combine(ApplicationData.Current.LocalFolder.Path, "fichas.json");

        public static List<Ficha> Cargar()
        {
            if (!File.Exists(ruta)) return new List<Ficha>();
            string json = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<List<Ficha>>(json) ?? new List<Ficha>();
        }

        public static void Guardar(Ficha nuevaFicha)
        {
            var lista = Cargar();
            lista.Add(nuevaFicha);
            string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ruta, json);
        }
    }
}