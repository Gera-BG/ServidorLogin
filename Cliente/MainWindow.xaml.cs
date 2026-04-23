using System;
using System.Net.Http;
using System.Text;
using System.Windows;
using Newtonsoft.Json.Linq; // para Newtonsoft.Json


namespace Cliente
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient client = new HttpClient();
        private const string ApiUrl = "https://localhost:5001/api/Auth/login"; // Ajusta el puerto

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            btnLogin.IsEnabled = false;
            lblMensaje.Text = "Conectando...";

            var loginData = new
            {
                username = txtUsuario.Text,
                password = txtPassword.Password
            };

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(ApiUrl, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var tokenObj = JObject.Parse(responseBody);
                    string token = tokenObj["token"]?.ToString();

                    // Guardar token (ejemplo: variable estática)
                    AppGlobals.Global.Token = token;

                    lblMensaje.Foreground = System.Windows.Media.Brushes.Green;
                    lblMensaje.Text = "Login exitoso";

                    // Abrir ventana principal (si la tienes)
                    // VentanaPrincipal ventana = new VentanaPrincipal();
                    // ventana.Show();
                    this.Close();
                }
                else
                {
                    lblMensaje.Text = $"Error: {response.StatusCode} - {responseBody}";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = $"Excepción: {ex.Message}";
            }
            finally
            {
                btnLogin.IsEnabled = true;
            }
        }
    }
    

}
