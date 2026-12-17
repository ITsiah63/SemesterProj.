using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryDB
{
    public partial class ProductsForm : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public ProductsForm()
        {
            InitializeComponent();
            LoadProducts();
            ValidateProduct();
        }

        private void LoadProducts(string search = "")
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT ProductID,
                       Name,
                       Description,
                       Category,
                       UnitPrice
                FROM Products
                WHERE Name LIKE @Search
                   OR Category LIKE @Search
                ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Search", "%" + search + "%");

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();

                            adapter.Fill(table);

                            productsGrid.DataSource = table;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private bool ValidateProduct()
        {
            if (string.IsNullOrWhiteSpace(productNameBox.Text))
            {
                MessageBox.Show("Product name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(categoryBox.Text))
            {
                MessageBox.Show("Category is required.");
                return false;
            }

            if (!decimal.TryParse(unitPriceBox.Text, out decimal price)
                || price < 0)
            {
                MessageBox.Show("Please enter a valid unit price.");
                return false;
            }

            return true;
        }
        private void AddProduct(Product product)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO Products
                       (Name, Description, Category, UnitPrice)
                       VALUES
                       (@Name, @Description, @Category, @Price)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.UnitPrice);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void UpdateProduct(Product product)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"UPDATE Products
                       SET Name = @Name,
                           Description = @Description,
                           Category = @Category,
                           UnitPrice = @Price
                       WHERE ProductID = @ID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", product.ProductID);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.UnitPrice);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        private bool DeleteProduct(int productID)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string checkSql = @"SELECT COUNT(*)
                            FROM StockOnHand
                            WHERE ProductID = @ID";

                using (SqlCommand cmd =
                    new SqlCommand(checkSql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", productID);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Cannot delete a product with assigned stock.");

                        return false;
                    }
                }

                string sql = @"DELETE FROM Products
                       WHERE ProductID = @ID";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", productID);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateProduct())
            {
                return;
            }

            Product product = new Product(
                productNameBox.Text.Trim(),
                descriptionBox.Text.Trim(),
                categoryBox.Text.Trim(),
                decimal.Parse(unitPriceBox.Text)
            );

            try
            {
                AddProduct(product);

                MessageBox.Show("Product successfully added!");

                LoadProducts();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void ClearFields()
        {
            productIdBox.Clear();
            productNameBox.Clear();
            descriptionBox.Clear();
            categoryBox.Clear();
            unitPriceBox.Clear();

            productsGrid.ClearSelection();

            productNameBox.Focus();
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void productsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    productsGrid.Rows[e.RowIndex];

                productIdBox.Text =
                    row.Cells["ProductID"].Value.ToString();

                productNameBox.Text =
                    row.Cells["Name"].Value.ToString();

                descriptionBox.Text =
                    row.Cells["Description"].Value.ToString();

                categoryBox.Text =
                    row.Cells["Category"].Value.ToString();

                unitPriceBox.Text =
                    row.Cells["UnitPrice"].Value.ToString();
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(productIdBox.Text, out int productID))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            if (!ValidateProduct())
            {
                return;
            }

            Product product = new Product(
                productNameBox.Text.Trim(),
                descriptionBox.Text.Trim(),
                categoryBox.Text.Trim(),
                decimal.Parse(unitPriceBox.Text)
            );

            product.ProductID = productID;

            try
            {
                UpdateProduct(product);

                MessageBox.Show("Product successfully updated!");

                LoadProducts();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(productIdBox.Text, out int productID))
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (DeleteProduct(productID))
                {
                    MessageBox.Show("Product successfully deleted!");

                    LoadProducts();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadProducts(searchBox.Text.Trim());
        }
    }
}
