using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TarefaMultidisciplinar
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            label2.Hide();
            label3.Hide();
            label4.Hide();
            label5.Hide();
            label6.Hide();
            label7.Hide();
            label8.Hide();
            label9.Hide();
            label10.Hide();
            label11.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Forms_de_Filtro form1 = new Forms_de_Filtro();
            this.Hide();
            form1.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;User Id=root;database=loja_veiculos;password=root;";
            string query = "SELECT marca, modelo, fabricante, cor, ano, categoria, valor_compra, valor_venda, placa, chassi FROM veiculos WHERE placa = @placa";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@placa", textBox1.Text); // placa que você quer buscar

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        label10.Text = reader["marca"].ToString();
                        label7.Text = reader["modelo"].ToString();
                        label8.Text = reader["fabricante"].ToString();
                        label11.Text = reader["valor_venda"].ToString();
                        label9.Text = reader["ano"].ToString();
                        label2.Show();
                        label3.Show();
                        label4.Show();
                        label5.Show();
                        label6.Show();
                        label7.Show();
                        label8.Show();
                        label9.Show();
                        label10.Show();
                        label11.Show();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum veículo encontrado com esta placa.");
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
