using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;

namespace supplement
{
    public partial class Form_User_Login : Form
    {
        private string connectionString;
        public Form_User_Login()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["supplementConnectionString"].ConnectionString;
        }

        private void ComboLoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query1 = "SELECT DISTINCT Gender FROM Table_Customer";
                    SqlDataAdapter da1 = new SqlDataAdapter(query1, connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_gender.DataSource = dt1;
                    combo_gender.DisplayMember = "Gender";
                    combo_gender.ValueMember = "Gender";


                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query1 = "SELECT DISTINCT City FROM Table_Customer";
                    SqlDataAdapter da1 = new SqlDataAdapter(query1, connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_city.DataSource = dt1;
                    combo_city.DisplayMember = "City";
                    combo_city.ValueMember = "City";


                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query1 = "SELECT DISTINCT CustomerType FROM Table_Customer";
                    SqlDataAdapter da1 = new SqlDataAdapter(query1, connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_type.DataSource = dt1;
                    combo_type.DisplayMember = "CustomerType";
                    combo_type.ValueMember = "CustomerType";


                }


            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata = " + ex);

            }

        }

        private void Form_User_Login_Load(object sender, EventArgs e)
        {

            ComboLoadData();
            combo_gender.SelectedIndex = -1;
            combo_city.SelectedIndex = -1;
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            string c_type = combo_type.Text.ToString();
            string c_name = txt_name.Text.ToString();
            string c_surname = txt_surname.Text.ToString();
            string c_gender = combo_gender.Text.ToString();
            string c_city = combo_city.Text.ToString();
            string c_tel = txt_tel.Text.ToString();
            c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace("-", "");
            c_tel = "0" + c_tel;
            string c_address = txt_address.Text.ToString();
            int c_points = int.Parse(txt_points.Text.ToString());

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Customer", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@CustomerType", c_type);
                        cmd.Parameters.AddWithValue("@FirstName", c_name);
                        cmd.Parameters.AddWithValue("@LastName", c_surname);
                        cmd.Parameters.AddWithValue("@Gender", c_gender);
                        cmd.Parameters.AddWithValue("@City", c_city);
                        cmd.Parameters.AddWithValue("@Phone", c_tel);
                        cmd.Parameters.AddWithValue("@Address", c_address);
                        cmd.Parameters.AddWithValue("@Points", c_points);

                        connection.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Kayıt başarıyla eklendi!");


                    }


                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata = " + ex);
            }


        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_Table_Customer", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);

                        connection.Open();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_starting_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int c_id = int.Parse(selectedRow.Cells[0].Value.ToString());
                string c_type = selectedRow.Cells[1].Value.ToString();
                string c_name = selectedRow.Cells[2].Value.ToString();
                string c_surname = selectedRow.Cells[3].Value.ToString();
                string c_tel = selectedRow.Cells[4].Value.ToString();
                string c_city = selectedRow.Cells[5].Value.ToString();
                string c_address = selectedRow.Cells[6].Value.ToString();
                int c_points = int.Parse(selectedRow.Cells[7].Value.ToString());
                string c_gender = selectedRow.Cells[8].Value.ToString();

                if (c_tel.StartsWith("0"))
                {
                    c_tel = c_tel.Remove(0, 1);
                    c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");

                }
                try
                {
                    combo_type.SelectedIndex = combo_type.FindStringExact(c_type);
                    txt_name.Text = c_name;
                    txt_surname.Text = c_surname;
                    combo_gender.SelectedIndex = combo_gender.FindStringExact(c_gender);
                    combo_city.SelectedIndex = combo_city.FindStringExact(c_city);
                    txt_tel.Text = c_tel;
                    txt_address.Text = c_address;
                    txt_points.Text = c_points.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Aktarma işlemi esnasında hata oluştu" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen, güncellenecek bir kayıt seçin.");
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir kayıt seçin.");
                return;
            }

            int selected_ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string c_type = combo_type.Text;
            string c_name = txt_name.Text;
            string c_surname = txt_surname.Text;
            string c_gender = combo_gender.Text;
            string c_city = combo_city.Text;
            string c_tel = txt_tel.Text;
            string c_address = txt_address.Text;
            int c_points = 0;
            int.TryParse(txt_points.Text, out c_points);

            if (!string.IsNullOrWhiteSpace(txt_points.Text))
            {
                int.TryParse(txt_points.Text, out c_points);
            }


            c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");
            if (!c_tel.StartsWith("0"))
            {
                c_tel = "0" + c_tel;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Customer", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@CustomerID", selected_ID);
                        cmd.Parameters.AddWithValue("@CustomerType", c_type);
                        cmd.Parameters.AddWithValue("@FirstName", c_name);
                        cmd.Parameters.AddWithValue("@LastName", c_surname);
                        cmd.Parameters.AddWithValue("@Gender", c_gender);
                        cmd.Parameters.AddWithValue("@City", c_city);
                        cmd.Parameters.AddWithValue("@Phone", c_tel);
                        cmd.Parameters.AddWithValue("@Address", c_address);
                        cmd.Parameters.AddWithValue("@Points", c_points);

                        connection.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Kayıt başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_name.Clear();
                        txt_surname.Clear();
                        txt_tel.Clear();
                        txt_address.Clear();
                        txt_points.Clear();

                        combo_type.SelectedIndex = -1;
                        combo_city.SelectedIndex = -1;
                        combo_gender.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult cevap = MessageBox.Show("Bu işlem geri alınamaz. Silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Customer", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@CustomerID", selected_ID);
                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Kayıt başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçiniz");
            }
        }

        private void btn_Siparisler_Click(object sender, EventArgs e)
        {
            Form_Order frm = new Form_Order();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btn_Urunler_Click (object sender, EventArgs e)
        {
            Form_Product frm = new Form_Product();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}