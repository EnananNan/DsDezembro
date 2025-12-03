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

namespace TarefaMultidisciplinar
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        MySqlConnection connection = new MySqlConnection();
        MySqlCommand command = new MySqlCommand();

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=loja_veiculos;Uid=root;Pwd=root;";
            string query = "INSERT INTO veiculos (marca, modelo, fabricante, cor, ano, categoria, valor_venda, placa) " +
                           "VALUES (@marca, @modelo, @fabricante, @cor, @ano, @categoria, @valor_venda, @placa)";


            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@marca", textBox1.Text);
                    cmd.Parameters.AddWithValue("@modelo", textBox2.Text);
                    cmd.Parameters.AddWithValue("@fabricante", textBox3.Text);
                    cmd.Parameters.AddWithValue("@cor", textBox6.Text);
                    cmd.Parameters.AddWithValue("@ano", textBox5.Text);
                    cmd.Parameters.AddWithValue("@categoria", textBox4.Text);
                    cmd.Parameters.AddWithValue("@valor_venda", textBox8.Text);
                    cmd.Parameters.AddWithValue("@placa", textBox7.Text);
                    

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cadastro realizado com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }
    }
}
