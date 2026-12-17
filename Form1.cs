using Microsoft.EntityFrameworkCore;
using ShoppingListApp.Controls;

namespace ShoppingListApp;

public partial class Form1 : Form
{
    private readonly AppDbContext _dbContext = new();

    public Form1()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        _dbContext.Database.Migrate();
        LoadProducts();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _dbContext.Dispose();
        base.OnFormClosed(e);
    }

    private void LoadProducts()
    {
        flowProducts.SuspendLayout();
        flowProducts.Controls.Clear();

        var products = _dbContext.Products
            .OrderBy(p => p.IsBought)
            .ThenBy(p => p.ProductName)
            .ToList();

        foreach (var product in products)
        {
            var card = new ProductCard();
            card.BindProduct(product);
            card.Width = GetCardWidth();
            card.OnEditRequested += Card_OnEditRequested;
            card.OnDeleteRequested += Card_OnDeleteRequested;
            card.OnStatusChanged += Card_OnStatusChanged;
            flowProducts.Controls.Add(card);
        }

        UpdateEmptyState(products.Count == 0);
        flowProducts.ResumeLayout();
    }

    private void UpdateEmptyState(bool isEmpty)
    {
        lblEmpty.Visible = isEmpty;
        lblEmpty.Text = isEmpty ? "Список покупок пуст. Нажмите «+ Добавить товар»." : string.Empty;
    }

    private int GetCardWidth()
    {
        var width = flowProducts.ClientSize.Width - 25;
        return Math.Max(480, width);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new ProductEditForm();
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var product = form.GetProduct();
        _dbContext.Products.Add(product);
        _dbContext.SaveChanges();
        LoadProducts();
    }

    private void Card_OnEditRequested(object? sender, ProductEventArgs e)
    {
        var product = _dbContext.Products.FirstOrDefault(p => p.Id == e.Product.Id);
        if (product is null)
        {
            MessageBox.Show(
                "Товар не найден. Список будет обновлён.",
                "Обновление",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadProducts();
            return;
        }

        using var form = new ProductEditForm(product);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var updated = form.GetProduct();
        product.ProductName = updated.ProductName;
        product.Quantity = updated.Quantity;
        product.Category = updated.Category;
        product.IsBought = updated.IsBought;

        _dbContext.SaveChanges();
        LoadProducts();
    }

    private void Card_OnDeleteRequested(object? sender, ProductEventArgs e)
    {
        var product = _dbContext.Products.FirstOrDefault(p => p.Id == e.Product.Id);
        if (product is null)
        {
            MessageBox.Show(
                "Товар не найден. Список будет обновлён.",
                "Обновление",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadProducts();
            return;
        }

        var confirm = MessageBox.Show(
            $"Удалить товар \"{product.ProductName}\" из списка?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        _dbContext.Products.Remove(product);
        _dbContext.SaveChanges();
        LoadProducts();
    }

    private void Card_OnStatusChanged(object? sender, ProductEventArgs e)
    {
        var product = _dbContext.Products.FirstOrDefault(p => p.Id == e.Product.Id);
        if (product is null)
        {
            MessageBox.Show(
                "Товар не найден. Список будет обновлён.",
                "Обновление",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            LoadProducts();
            return;
        }

        product.IsBought = e.Product.IsBought;
        _dbContext.SaveChanges();
        LoadProducts();
    }

    private void flowProducts_SizeChanged(object? sender, EventArgs e)
    {
        foreach (Control control in flowProducts.Controls)
        {
            if (control is ProductCard)
            {
                control.Width = GetCardWidth();
            }
        }
    }
}
