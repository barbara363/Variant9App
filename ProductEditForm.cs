namespace ShoppingListApp;

public partial class ProductEditForm : Form
{
    public ProductEditForm()
        : this(null)
    {
    }

    public ProductEditForm(Product? product)
    {
        InitializeComponent();

        if (product is not null)
        {
            Text = "Редактирование товара";
            txtName.Text = product.ProductName;
            txtQuantity.Text = product.Quantity;
            txtCategory.Text = product.Category;
            chkBought.Checked = product.IsBought;
        }
        else
        {
            Text = "Новый товар";
        }
    }

    public Product GetProduct()
    {
        return new Product
        {
            ProductName = txtName.Text.Trim(),
            Quantity = txtQuantity.Text.Trim(),
            Category = txtCategory.Text.Trim(),
            IsBought = chkBought.Checked
        };
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show(
                "Введите название товара.",
                "Проверка данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtName.Focus();
            DialogResult = DialogResult.None;
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
