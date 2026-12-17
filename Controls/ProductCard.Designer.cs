namespace ShoppingListApp.Controls;

partial class ProductCard
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName = null!;
    private Label lblQuantity = null!;
    private Label lblCategory = null!;
    private CheckBox chkBought = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private TableLayoutPanel layout = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblName = new Label();
        lblQuantity = new Label();
        lblCategory = new Label();
        chkBought = new CheckBox();
        btnEdit = new Button();
        btnDelete = new Button();
        actionsPanel = new FlowLayoutPanel();
        layout = new TableLayoutPanel();
        layout.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // layout
        // 
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        layout.Controls.Add(lblName, 0, 0);
        layout.Controls.Add(actionsPanel, 1, 0);
        layout.Controls.Add(lblQuantity, 0, 1);
        layout.Controls.Add(lblCategory, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(8, 8);
        layout.Name = "layout";
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Size = new Size(564, 84);
        layout.TabIndex = 0;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblName.Location = new Point(3, 0);
        lblName.Margin = new Padding(3, 0, 3, 6);
        lblName.Name = "lblName";
        lblName.Size = new Size(115, 20);
        lblName.TabIndex = 0;
        lblName.Text = "Название товара";
        // 
        // actionsPanel
        // 
        actionsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        actionsPanel.AutoSize = true;
        actionsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        actionsPanel.Controls.Add(chkBought);
        actionsPanel.Controls.Add(btnEdit);
        actionsPanel.Controls.Add(btnDelete);
        actionsPanel.FlowDirection = FlowDirection.LeftToRight;
        actionsPanel.Location = new Point(347, 3);
        actionsPanel.Margin = new Padding(3, 3, 0, 3);
        actionsPanel.Name = "actionsPanel";
        layout.SetRowSpan(actionsPanel, 3);
        actionsPanel.Size = new Size(217, 31);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
        // 
        // chkBought
        // 
        chkBought.AutoSize = true;
        chkBought.Location = new Point(3, 6);
        chkBought.Margin = new Padding(3, 6, 8, 3);
        chkBought.Name = "chkBought";
        chkBought.Size = new Size(74, 19);
        chkBought.TabIndex = 0;
        chkBought.Text = "Куплено";
        chkBought.UseVisualStyleBackColor = true;
        chkBought.CheckedChanged += chkBought_CheckedChanged;
        // 
        // btnEdit
        // 
        btnEdit.AutoSize = true;
        btnEdit.Location = new Point(88, 3);
        btnEdit.Margin = new Padding(3, 3, 6, 3);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(75, 25);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "Изменить";
        btnEdit.UseVisualStyleBackColor = true;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.AutoSize = true;
        btnDelete.Location = new Point(172, 3);
        btnDelete.Margin = new Padding(3, 3, 0, 3);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(45, 25);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Удалить";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.Location = new Point(3, 26);
        lblQuantity.Margin = new Padding(3, 0, 3, 4);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(75, 15);
        lblQuantity.TabIndex = 2;
        lblQuantity.Text = "Количество: -";
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(3, 45);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(48, 15);
        lblCategory.TabIndex = 3;
        lblCategory.Text = "Отдел: -";
        // 
        // ProductCard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(layout);
        Margin = new Padding(6);
        MinimumSize = new Size(480, 90);
        Name = "ProductCard";
        Padding = new Padding(8);
        Size = new Size(580, 100);
        layout.ResumeLayout(false);
        layout.PerformLayout();
        actionsPanel.ResumeLayout(false);
        actionsPanel.PerformLayout();
        ResumeLayout(false);
    }
}
