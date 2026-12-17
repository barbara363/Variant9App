namespace ShoppingListApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel topPanel = null!;
    private Label lblTitle = null!;
    private Button btnAdd = null!;
    private FlowLayoutPanel flowProducts = null!;
    private Label lblEmpty = null!;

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
        rootLayout = new TableLayoutPanel();
        topPanel = new Panel();
        lblTitle = new Label();
        btnAdd = new Button();
        flowProducts = new FlowLayoutPanel();
        lblEmpty = new Label();
        rootLayout.SuspendLayout();
        topPanel.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(topPanel, 0, 0);
        rootLayout.Controls.Add(flowProducts, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(984, 561);
        rootLayout.TabIndex = 0;
        // 
        // topPanel
        // 
        topPanel.Controls.Add(btnAdd);
        topPanel.Controls.Add(lblTitle);
        topPanel.Dock = DockStyle.Fill;
        topPanel.Location = new Point(3, 3);
        topPanel.Name = "topPanel";
        topPanel.Padding = new Padding(12, 10, 12, 10);
        topPanel.Size = new Size(978, 58);
        topPanel.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.Location = new Point(12, 15);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(157, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Список покупок";
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.AutoSize = true;
        btnAdd.Location = new Point(828, 14);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(135, 30);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "+ Добавить товар";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // flowProducts
        // 
        flowProducts.AutoScroll = true;
        flowProducts.BackColor = Color.WhiteSmoke;
        flowProducts.Controls.Add(lblEmpty);
        flowProducts.Dock = DockStyle.Fill;
        flowProducts.FlowDirection = FlowDirection.TopDown;
        flowProducts.Location = new Point(3, 67);
        flowProducts.Name = "flowProducts";
        flowProducts.Padding = new Padding(8);
        flowProducts.Size = new Size(978, 491);
        flowProducts.TabIndex = 1;
        flowProducts.WrapContents = false;
        flowProducts.SizeChanged += flowProducts_SizeChanged;
        // 
        // lblEmpty
        // 
        lblEmpty.AutoSize = true;
        lblEmpty.ForeColor = Color.DimGray;
        lblEmpty.Location = new Point(16, 16);
        lblEmpty.Margin = new Padding(8);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(247, 15);
        lblEmpty.TabIndex = 0;
        lblEmpty.Text = "Список покупок пуст. Нажмите «+ Добавить товар».";
        lblEmpty.Visible = false;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.Add(rootLayout);
        MinimumSize = new Size(800, 500);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список покупок";
        rootLayout.ResumeLayout(false);
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        ResumeLayout(false);
    }
}
