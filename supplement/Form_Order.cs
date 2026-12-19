using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace supplement
{
    public partial class Form_Order : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=supplement;Integrated Security=True;TrustServerCertificate=True");

        public Form_Order()
        {
            InitializeComponent();
        }

        private void Form_Order_Load(object sender, EventArgs e)
        {
            txtSelectedOrderID.ReadOnly = true;
            ComboBoxlariDoldur();
            SiparisleriListele();
        }

        void ComboBoxlariDoldur()
        {
            
            SqlDataAdapter daCust = new SqlDataAdapter("sp_new_Combo_Customer", baglanti);
            daCust.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtCust = new DataTable();
            daCust.Fill(dtCust);
            cmbCustomer.DataSource = dtCust;
            cmbCustomer.DisplayMember = "AdSoyad";
            cmbCustomer.ValueMember = "CustomerID";
            cmbCustomer.SelectedIndex = -1;

            
            SqlDataAdapter daEmp = new SqlDataAdapter("sp_new_Combo_Employee", baglanti);
            daEmp.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtEmp = new DataTable();
            daEmp.Fill(dtEmp);
            cmbEmployee.DataSource = dtEmp;
            cmbEmployee.DisplayMember = "FullName";
            cmbEmployee.ValueMember = "EmployeeID";
            cmbEmployee.SelectedIndex = -1;

            
            SqlDataAdapter daCamp = new SqlDataAdapter("sp_new_Combo_Campaign", baglanti);
            daCamp.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtCamp = new DataTable();
            daCamp.Fill(dtCamp);
            cmbCampaign.DataSource = dtCamp;
            cmbCampaign.DisplayMember = "CouponCode";
            cmbCampaign.ValueMember = "CampaignID";
            cmbCampaign.SelectedIndex = -1;

            
            SqlDataAdapter daProd = new SqlDataAdapter("sp_new_Combo_Product", baglanti);
            daProd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtProd = new DataTable();
            daProd.Fill(dtProd);
            cmbProduct.DataSource = dtProd;
            cmbProduct.DisplayMember = "UrunBilgi";
            cmbProduct.ValueMember = "ProductID";
            cmbProduct.SelectedIndex = -1;

            
            SqlDataAdapter daSales = new SqlDataAdapter("sp_new_Combo_SalesType", baglanti);
            daSales.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtSales = new DataTable();
            daSales.Fill(dtSales);
            cmbSalesType.DataSource = dtSales;
            cmbSalesType.DisplayMember = "SalesType";
            cmbSalesType.SelectedIndex = -1;

            
            SqlDataAdapter daPay = new SqlDataAdapter("sp_new_Combo_PaymentType", baglanti);
            daPay.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtPay = new DataTable();
            daPay.Fill(dtPay);
            cmbPaymentType.DataSource = dtPay;
            cmbPaymentType.DisplayMember = "PaymentType";
            cmbPaymentType.SelectedIndex = -1;

            
            SqlDataAdapter daStatus = new SqlDataAdapter("sp_new_Combo_OrderStatus", baglanti);
            daStatus.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtStatus = new DataTable();
            daStatus.Fill(dtStatus);
            cmbOrderStatus.DataSource = dtStatus;
            cmbOrderStatus.DisplayMember = "OrderStatus";
            cmbOrderStatus.SelectedIndex = -1;
        }

        void SiparisleriListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_new_Table_Orders", baglanti);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvOrders.DataSource = dt;
        }

        void SiparisDetaylariniListele(int orderId)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_new_Table_OrderDetail", baglanti);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@OrderID", orderId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvOrderDetails.DataSource = dt;
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_new_insert_Table_Orders", baglanti);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@CustomerID", cmbCustomer.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@EmployeeID", cmbEmployee.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@CampaignID", cmbCampaign.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@SalesType", cmbSalesType.Text);
            da.SelectCommand.Parameters.AddWithValue("@PaymentType", cmbPaymentType.Text);
            da.SelectCommand.Parameters.AddWithValue("@OrderStatus", cmbOrderStatus.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            MessageBox.Show("Yeni sipariş oluşturuldu.");
            SiparisleriListele();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dgvOrders.Rows[e.RowIndex].IsNewRow && dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value != DBNull.Value)
            {
                int secilenSiparisId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                txtSelectedOrderID.Text = secilenSiparisId.ToString();
                SiparisDetaylariniListele(secilenSiparisId);
            }

        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSelectedOrderID.Text) || cmbProduct.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Lütfen önce tablodan bir sipariş seçin, ürün belirleyin ve adet girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSelectedOrderID.Text, out int orderId) || !int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Sipariş ID ve Adet alanları geçerli pozitif sayılar olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_new_insert_Table_OrderDetail", baglanti);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@OrderID", orderId);
                da.SelectCommand.Parameters.AddWithValue("@ProductID", cmbProduct.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@Quantity", quantity);

                DataTable dt = new DataTable();
                da.Fill(dt);

                MessageBox.Show("Ürün siparişe eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQuantity.Clear();
                ComboBoxlariDoldur();
                SiparisleriListele();
                SiparisDetaylariniListele(orderId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_new_delete_Table_Orders", baglanti);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@OrderID", Convert.ToInt32(txtSelectedOrderID.Text));

            DataTable dt = new DataTable();
            da.Fill(dt);

            MessageBox.Show("Sipariş silindi.");
            txtSelectedOrderID.Clear();
            dgvOrderDetails.DataSource = null;
            SiparisleriListele();
        }
    }
}
