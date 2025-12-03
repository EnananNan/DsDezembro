using MySql.Data.MySqlClient;
using Mysqlx.Crud;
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
    public partial class Forms_de_Filtro : Form
    {
        public Forms_de_Filtro()
        {
            InitializeComponent();
        }

        MySqlConnection connection = new MySqlConnection();
        MySqlCommand command = new MySqlCommand();

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Forms_de_Filtro_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=loja_veiculos;Uid=root;Pwd=root;";
            string query = "UPDATE veiculos SET " +
               "marca = @marca, " +
               "modelo = @modelo, " +
               "fabricante = @fabricante, " +
               "cor = @cor, " +
               "ano = @ano, " +
               "categoria = @categoria, " +
               "valor_venda = @valor_venda, " +
               "WHERE placa = @placa";


            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@marca", textBox1.Text);
                    cmd.Parameters.AddWithValue("@modelo", textBox10.Text);
                    cmd.Parameters.AddWithValue("@fabricante", textBox5.Text);
                    cmd.Parameters.AddWithValue("@cor", textBox4.Text);
                    cmd.Parameters.AddWithValue("@ano", textBox3.Text);
                    cmd.Parameters.AddWithValue("@categoria", textBox2.Text);
                    cmd.Parameters.AddWithValue("@valor_venda", textBox8.Text);
                    cmd.Parameters.AddWithValue("@placa", textBox9.Text);


                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cadastro realizado com sucesso!!!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }

            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
