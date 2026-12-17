namespace ShoppingListApp.Controls;

public partial class ProductCard : UserControl
{
    private Product? _product;
    private bool _suppressStatusEvent;

    public event EventHandler<ProductEventArgs>? OnEditRequested;
    public event EventHandler<ProductEventArgs>? OnDeleteRequested;
    public event EventHandler<ProductEventArgs>? OnStatusChanged;

    public ProductCard()
    {
        InitializeComponent();
    }

    public Product? Product => _product;

    public void BindProduct(Product product)
    {
        _product = product;

        lblName.Text = product.ProductName;
        lblQuantity.Text = string.IsNullOrWhiteSpace(product.Quantity)
            ? "Количество: -"
            : $"Количество: {product.Quantity}";
        lblCategory.Text = string.IsNullOrWhiteSpace(product.Category)
            ? "Отдел: -"
            : $"Отдел: {product.Category}";

        _suppressStatusEvent = true;
        chkBought.Checked = product.IsBought;
        _suppressStatusEvent = false;

        ApplyBoughtStyle(product.IsBought);
    }

    private void ApplyBoughtStyle(bool isBought)
    {
        lblName.Font = new Font(lblName.Font, isBought ? FontStyle.Strikeout : FontStyle.Regular);
        lblName.ForeColor = isBought ? Color.Gray : SystemColors.ControlText;
        BackColor = isBought ? Color.FromArgb(245, 245, 245) : Color.White;
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (_product is null) return;
        OnEditRequested?.Invoke(this, new ProductEventArgs(_product));
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_product is null) return;
        OnDeleteRequested?.Invoke(this, new ProductEventArgs(_product));
    }

    private void chkBought_CheckedChanged(object? sender, EventArgs e)
    {
        if (_product is null || _suppressStatusEvent) return;

        _product.IsBought = chkBought.Checked;
        ApplyBoughtStyle(_product.IsBought);
        OnStatusChanged?.Invoke(this, new ProductEventArgs(_product));
    }
}

public class ProductEventArgs : EventArgs
{
    public ProductEventArgs(Product product)
    {
        Product = product;
    }

    public Product Product { get; }
}
