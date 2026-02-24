using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace ProcesadorJSON_API
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargarJSON_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Archivos JSON (*.json)|*.json";
            dialog.Title = "Selecciona la respuesta de la API";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ProcesarRespuestaJSON(dialog.FileName);
            }
        }

        private void ProcesarRespuestaJSON(string rutaArchivo)
        {
            try
            {
                string jsonCrudo = File.ReadAllText(rutaArchivo);

                txtJSONCrudo.Text = jsonCrudo;

                List<UsuarioWeb> listaUsuarios = JsonSerializer.Deserialize<List<UsuarioWeb>>(jsonCrudo);

                
                if (listaUsuarios != null)
                {
                    dgvUsuarios.DataSource = listaUsuarios;

                    lblEstado.Text = $"Éxito: Se procesaron {listaUsuarios.Count} usuarios desde el JSON.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hubo un error al intentar traducir el JSON:\n" + ex.Message, "Error de Formato");
            }
        }

        public class UsuarioWeb
        {
            public int ID { get; set; }
            public string Nombre { get; set; }
            public string Rol { get; set; }
            public string Email { get; set; }
            public bool CuentaActiva { get; set; }
        }





    }
}

