using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace Responsi2
{
    public partial class Form1 : Form
    {
        private DatabaseHandler dbHandler;
        private string connString = "Host=localhost;Port=5433;Username=hafidz;Password=hafidz;Database=responsi2";
        private DataGridView row;
        public DataGridView Row { get => row; set => row = value; }

        public Form1()
        {
            InitializeComponent();
            dbHandler = new DatabaseHandler(connString);
            LoadData();
        }

        private void HandleStatusCode(int statusCode, string successMessage, string errorMessage)
        {
            if (statusCode == 200|| statusCode == 201 || statusCode == 204)
            {
                MessageBox.Show(successMessage, "Success");
                LoadData();
            }
            else if (statusCode == 409|| statusCode == 404)
            {
                throw new Exception ($"[{statusCode}] {errorMessage}");
            }
        }

        private int GetStatusKontrak()
        {
            if (rbFreelance.Checked)
            {
                return 1;
            }
            else if (rbFullTime.Checked)
            {
                return 2;
            }
            return 0;
        }

        private void InsertData()
        {
            string id_dev = tbNamaDev.Text;
            string nama_dev = tbNamaDev.Text;
            if (rbFreelance.Checked)
            {
                string status_kontrak = "Freelance";
            }
            else if (rbFullTime.Checked)
            {
                string status_kontrak = "Full Time";
            }
            int fitur_selesai = tbFitur;
            int jumlah_bug = tbBug;

            if (GetStatusKontrak () == 0)
            {
                MessageBox.Show("Please select a contract status.", "Error");
                return;
            }

            string sql "SELECT * FROM insert_developer(@id_dev, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug)";
            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter ("@id_dev", id_dev),
                new NpgsqlParameter ("@nama_dev", nama_dev),
                new NpgsqlParameter ("@status_kontrak", GetStatusKontrak()),
                new NpgsqlParameter ("@fitur_selesai", fitur_selesai),
                new NpgsqlParameter ("@jumlah_bug", jumlah_bug)
            };
            try
            {
                int statusCode = dbHandler.ExecuteNonQuery(sql, parameters);
                HandleStatusCode(statusCode, "Data inserted successfully.", "Failed to insert data.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void EditData()
        {
           if (row == null)
           {
                MessageBox.Show("Please select a row to edit.", "Error");
                return;
            }   
           string id_dev = tbNamaDev.Text;
              string nama_dev = tbNamaDev.Text;
        }

        private void DeleteData()
        {
            if (row == null)
            {
                MessageBox.Show("Please select a row to delete.", "Error");
                return;
            }
            string id_dev = row.Cells["id_dev"].Value.ToString();
            string sql = "SELECT * FROM delete_developer(@id_dev)";
            NpgsqlParameter[] parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter ("@id_dev", id_dev)
            };
            try
            {
                int statusCode = dbHandler.ExecuteNonQuery(sql, parameters);
                HandleStatusCode(statusCode, "Data deleted successfully.", "Failed to delete data.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            InsertData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditData();
        }   

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteData();
        }

        private void tbProyek_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            string sql = "SELECT id_dev, nama_dev, status_kontrak, fitur_selesai, jumlah_bug" + "FROM developer";
            try
            {
                DataTable dt = dbHandler.ExecuteSelectQuery(sql, null);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        public class DatabaseHandler
        {
            private string connString;
            private NpgsqlConnection conn;
            public DatabaseHandler(string connString)
            {
                this.connString = connString;
            }

            private void OpenConnection()
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
            }
            private void CloseConnection()
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            public DataTable ExecuteSelectQuery(string sql, NpgsqlParameter[] parameters)
            {
                try
                {
                    OpenConnection();
                    var cmd = new NpgsqlCommand(sql, conn);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    return dt;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);
                }
                finally
                {
                    CloseConnection();
                }
            }

            public int ExecuteNonQuery(string sql, NpgsqlParameter[] parameters)
            {
                try
                {
                    OpenConnection();
                    var cmd = new NpgsqlCommand(sql, conn);
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return (int)cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);
                }
                finally
                {
                    CloseConnection();
                }
            }
        }
    }
}
