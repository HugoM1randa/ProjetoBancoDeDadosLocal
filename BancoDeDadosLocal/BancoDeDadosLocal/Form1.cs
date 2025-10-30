using System.Data.SqlClient;

namespace BancoDeDadosLocal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCriarTabela_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "CREATE TABLE Cadastro(Id int, Nome nchar(100),Telefone nchar(9), Idade int)";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
                MessageBox.Show("Tabela Criada!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void buttonDeletarTabela_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "DROP TABLE Cadastro";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
                MessageBox.Show("Tabela Deletada!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void buttonInserirItem_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "INSERT INTO Cadastro(Id, Nome, Telefone, Idade) VALUES(1, 'Hugo', 123456789, 30)";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();
                sqlCommand.ExecuteNonQuery();
                MessageBox.Show("Item inserido!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }
        private void buttonApagarItem_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "DELETE FROM Cadastro WHERE Id = 1";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();
                int linhasAfetadas = sqlCommand.ExecuteNonQuery();
                MessageBox.Show($"{linhasAfetadas} registro(s) deletado(s)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void buttonAtualizarItem_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "UPDATE Cadastro SET Nome = 'Hugo Atualizado', Telefone = '987654321', Idade = 31 WHERE Id = 1";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();
                int linhasAfetadas = sqlCommand.ExecuteNonQuery();
                MessageBox.Show($"{linhasAfetadas} registro(s) atualizado(s)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void buttonPegarItens_Click(object sender, EventArgs e)
        {
            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "SELECT * FROM Cadastro";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);
                con.Open();

                SqlDataReader reader = sqlCommand.ExecuteReader();
                string resultado = "";

                while (reader.Read())
                {
                    resultado += $"Id: {reader["Id"]}, Nome: {reader["Nome"]}, Telefone: {reader["Telefone"]}, Idade: {reader["Idade"]}\n";
                }

                MessageBox.Show(string.IsNullOrEmpty(resultado) ? "Nenhum registro encontrado." : resultado);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

        private void buttonVariaveis_Click(object sender, EventArgs e)
        {
            int id = 2;
            string nome = "Lucas";
            string telefone = "998877665";
            int idade = 25;

            string stringDeconexao = "Data Source=LAPTOP-0OM4QOAP\\SQLEXPRESS;Initial Catalog=MinhaBaseDeDados;Integrated Security=True;Encrypt=False";
            string stringDocomando = "INSERT INTO Cadastro(Id, Nome, Telefone, Idade) VALUES(@Id, @Nome, @Telefone, @Idade)";
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(stringDeconexao);
                SqlCommand sqlCommand = new SqlCommand(stringDocomando, con);

                sqlCommand.Parameters.AddWithValue("@Id", id);
                sqlCommand.Parameters.AddWithValue("@Nome", nome);
                sqlCommand.Parameters.AddWithValue("@Telefone", telefone);
                sqlCommand.Parameters.AddWithValue("@Idade", idade);

                con.Open();
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Item inserido com variáveis!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EXCEÇAO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null)
                    con.Close();
            }
        }

    }
}
