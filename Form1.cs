using System;
using System.Drawing;
using System.Windows.Forms;
using TechApp.Models;
using TechApp.Controllers;

namespace TechApp
{
    public partial class Form1 : Form
    {
        private TextBox txtNombre;
        private TextBox txtMarca;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private Button btnGuardar;
        private DataGridView dgvDatos;
        private EquipoController _controller;

        public Form1()
        {
            _controller = new EquipoController();
            ConfigurarComponentes();
            //CargarGrid();
        }

        private void ConfigurarComponentes()
        {
            this.Text = "Laboratorio CRUD C# 7.3";
            this.Size = new Size(600, 500);

            // Nombre 
            txtNombre = new TextBox { Location = new Point(120, 20), Size = new Size(200, 25) };
            this.Controls.Add(new Label { Text = "Nombre:", Location = new Point(20, 20) });
            this.Controls.Add(txtNombre);

            // Precio 
            txtPrecio = new TextBox { Location = new Point(120, 60), Size = new Size(100, 25) };
            this.Controls.Add(new Label { Text = "Precio:", Location = new Point(20, 60) });
            this.Controls.Add(txtPrecio);

            // Botón Guardar 
            btnGuardar = new Button { Text = "Guardar", Location = new Point(120, 100) };
            btnGuardar.Click += new EventHandler(BtnGuardar_Click);
            this.Controls.Add(btnGuardar);

            // Grid 
            dgvDatos = new DataGridView { Location = new Point(20, 150), Size = new Size(540, 280) };
            this.Controls.Add(dgvDatos);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Equipo nuevo = new Equipo
            {
                Nombre = txtNombre.Text,
                Marca = "Genérico", // Ejemplo 
                Precio = decimal.Parse(txtPrecio.Text),
                Stock = 10
            };

            _controller.Insertar(nuevo);
            MessageBox.Show("Guardado con éxito");
            CargarGrid();
        }

        private void CargarGrid()
        {
            dgvDatos.DataSource = _controller.ObtenerTodos();
        }
    }
}