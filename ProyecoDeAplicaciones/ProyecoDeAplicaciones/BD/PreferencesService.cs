using System.Text.Json;

namespace ProyecoDeAplicaciones.BD
{
    public static class PreferencesService
    {
        private const string KeyUsuarios = "Usuarios"; 
        private const string KeyClicksPrefix = "Clicks_"; 

        public static void GuardarUsuario(string usuario)
        {
            var listaJson = Preferences.Get(KeyUsuarios, "[]");
            var usuarios = JsonSerializer.Deserialize<List<string>>(listaJson) ?? new List<string>();

            if (!usuarios.Contains(usuario))
            {
                usuarios.Add(usuario);
                Preferences.Set(KeyUsuarios, JsonSerializer.Serialize(usuarios));
            }
        }

        public static List<string> ObtenerUsuarios()
        {
            var listaJson = Preferences.Get(KeyUsuarios, "[]");
            return JsonSerializer.Deserialize<List<string>>(listaJson) ?? new List<string>();
        }

        public static void GuardarClicks(string usuario, int clicks)
        {
            Preferences.Set(KeyClicksPrefix + usuario, clicks);
        }

        public static int ObtenerClicks(string usuario)
        {
            return Preferences.Get(KeyClicksPrefix + usuario, 0);
        }

        public static void EliminarUsuario(string usuario)
        {
            var lista = ObtenerUsuarios();

            if (lista.Remove(usuario))
            {
                Preferences.Set(KeyUsuarios, JsonSerializer.Serialize(lista));
                Preferences.Remove(KeyClicksPrefix + usuario);
            }
        }

        public static void RenombrarUsuario(string viejo, string nuevo)
        {
            var lista = ObtenerUsuarios();

            if (lista.Contains(viejo))
            {
                lista.Remove(viejo);
                if (!lista.Contains(nuevo))
                    lista.Add(nuevo);

                Preferences.Set(KeyUsuarios, JsonSerializer.Serialize(lista));

                int clicks = ObtenerClicks(viejo);

                Preferences.Remove(KeyClicksPrefix + viejo);

                GuardarClicks(nuevo, clicks);
            }
        }
        public static void GuardarColorFondo(string colorHex)
        {
            Preferences.Set("AppBackgroundColor", colorHex);
        }

        public static string ObtenerColorFondo()
        {
            return Preferences.Get("AppBackgroundColor", "#FFFFFF");
        }

    }
}
