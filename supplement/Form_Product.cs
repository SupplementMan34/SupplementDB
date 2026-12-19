using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace supplement
{
    public partial class Form_Product : Form
    {
        private string connectionString;

        public Form_Product()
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
                    string querySub = "SELECT SubCategoryID, SubCategoryName FROM Table_SubCategory";
                    SqlDataAdapter daSub = new SqlDataAdapter(querySub, connection);
                    DataTable dtSub = new DataTable();
                    daSub.Fill(dtSub);

                    combo_subcategory.DataSource = dtSub;
                    combo_subcategory.DisplayMember = "SubCategoryName";
                    combo_subcategory.ValueMember = "SubCategoryID";
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string queryBrand = "SELECT BrandID, BrandName FROM Table_Brand";
                    SqlDataAdapter daBrand = new SqlDataAdapter(queryBrand, connection);
                    DataTable dtBrand = new DataTable();
                    daBrand.Fill(dtBrand);

                    combo_brand.DataSource = dtBrand;
                    combo_brand.DisplayMember = "BrandName";
                    combo_brand.ValueMember = "BrandID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_Table_Product", connection))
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

        private void Temizle()
        {
            txt_barcode.Clear();
            txt_product_name.Clear();
            txt_flavor.Clear();
            txt_weight.Clear();
            txt_buy_price.Clear();
            txt_sell_price.Clear();
            txt_stock.Clear();
            txt_critical_stock.Clear();

            combo_subcategory.SelectedIndex = -1;
            combo_brand.SelectedIndex = -1;
        }

        private void Form_Product_Load(object sender, EventArgs e)
        {
            ComboLoadData();
            combo_subcategory.SelectedIndex = -1;
            combo_brand.SelectedIndex = -1;
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                int subCatId = Convert.ToInt32(combo_subcategory.SelectedValue);
                int brandId = Convert.ToInt32(combo_brand.SelectedValue);
                string barcode = txt_barcode.Text;
                string productName = txt_product_name.Text;
                string flavor = txt_flavor.Text;
                int weight = int.Parse(txt_weight.Text);
                decimal buyPrice = decimal.Parse(txt_buy_price.Text);
                decimal sellPrice = decimal.Parse(txt_sell_price.Text);
                int stock = int.Parse(txt_stock.Text);
                int criticalStock = int.Parse(txt_critical_stock.Text);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Product", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@SubCategoryID", subCatId);
                        cmd.Parameters.AddWithValue("@BrandID", brandId);
                        cmd.Parameters.AddWithValue("@Barcode", barcode);
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.Parameters.AddWithValue("@Flavor", flavor);
                        cmd.Parameters.AddWithValue("@WeightGram", weight);
                        cmd.Parameters.AddWithValue("@BuyPrice", buyPrice);
                        cmd.Parameters.AddWithValue("@SellPrice", sellPrice);
                        cmd.Parameters.AddWithValue("@Stock", stock);
                        cmd.Parameters.AddWithValue("@CriticalStock", criticalStock);

                        connection.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Ürün başarıyla eklendi!");
                        Listele();
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_update_baslat_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                combo_subcategory.SelectedValue = selectedRow.Cells[1].Value;
                combo_brand.SelectedValue = selectedRow.Cells[2].Value;
                txt_barcode.Text = selectedRow.Cells[3].Value.ToString();
                txt_product_name.Text = selectedRow.Cells[4].Value.ToString();
                txt_flavor.Text = selectedRow.Cells[5].Value.ToString();
                txt_weight.Text = selectedRow.Cells[6].Value.ToString();
                txt_buy_price.Text = selectedRow.Cells[7].Value.ToString();
                txt_sell_price.Text = selectedRow.Cells[8].Value.ToString();
                txt_stock.Text = selectedRow.Cells[9].Value.ToString();
                txt_critical_stock.Text = selectedRow.Cells[10].Value.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir satır seçiniz.");
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    int subCatId = Convert.ToInt32(combo_subcategory.SelectedValue);
                    int brandId = Convert.ToInt32(combo_brand.SelectedValue);
                    string barcode = txt_barcode.Text;
                    string productName = txt_product_name.Text;
                    string flavor = txt_flavor.Text;
                    int weight = int.Parse(txt_weight.Text);
                    decimal buyPrice = decimal.Parse(txt_buy_price.Text);
                    decimal sellPrice = decimal.Parse(txt_sell_price.Text);
                    int stock = int.Parse(txt_stock.Text);
                    int criticalStock = int.Parse(txt_critical_stock.Text);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Product", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@ProductID", selected_ID);
                            cmd.Parameters.AddWithValue("@SubCategoryID", subCatId);
                            cmd.Parameters.AddWithValue("@BrandID", brandId);
                            cmd.Parameters.AddWithValue("@Barcode", barcode);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.Parameters.AddWithValue("@Flavor", flavor);
                            cmd.Parameters.AddWithValue("@WeightGram", weight);
                            cmd.Parameters.AddWithValue("@BuyPrice", buyPrice);
                            cmd.Parameters.AddWithValue("@SellPrice", sellPrice);
                            cmd.Parameters.AddWithValue("@Stock", stock);
                            cmd.Parameters.AddWithValue("@CriticalStock", criticalStock);

                            connection.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Ürün başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Listele();
                            Temizle();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir ürün seçiniz.");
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
                            using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Product", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@ProductID", selected_ID);

                                connection.Open();
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("Ürün başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Listele();
                                Temizle();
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
                MessageBox.Show("Lütfen silinecek bir ürün seçiniz.");
            }
        }
    }
}
