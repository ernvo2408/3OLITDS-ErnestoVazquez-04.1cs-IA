using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _3OLITDS_ErnestoVazquez_04._1cs_IA
{
    public partial class Form1 : Form
    {
        private readonly string rutaArchivo;
        public Form1()
        {
            InitializeComponent();
            // Guarda el archivo en Documentos del usuario
            string documentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            rutaArchivo = Path.Combine(documentos, "3OLIDTS20250906.txt");
        }
        private void LimpiarCampos()
        {
            tbApellido.Clear();
            tbNombre.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string apellido = tbApellido.Text.Trim();
            string nombre = tbNombre.Text.Trim();
            string telefono = tbTelefono.Text.Trim();
            string estatura = tbEstatura.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string genero = rbFemenino.Checked ? "Femenino" :
                            rbMasculino.Checked ? "Masculino" : "No especificado";

            // Validación de campos obligatorios
            if (string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(estatura) ||
                string.IsNullOrWhiteSpace(edad))
            {
                MessageBox.Show("Por favor completa todos los campos.", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Construcción del texto a guardar
            var sb = new StringBuilder();
            sb.AppendLine($"Nombre: {nombre}");
            sb.AppendLine($"Apellido: {apellido}");
            sb.AppendLine($"Teléfono: {telefono}");
            sb.AppendLine($"Estatura: {estatura}");
            sb.AppendLine($"Edad: {edad}");
            sb.AppendLine($"Género: {genero}");
            sb.AppendLine(new string('-', 40));

            // Guardar en archivo
            using (StreamWriter writer = new StreamWriter(rutaArchivo, true, Encoding.UTF8))
            {
                writer.WriteLine(sb.ToString());
            }

            MessageBox.Show(sb.ToString(), "Valores ingresados",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar formulario después de guardar
            LimpiarCampos();
        }
    }
}
