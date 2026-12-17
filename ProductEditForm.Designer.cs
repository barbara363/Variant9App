namespace ShoppingListApp;

partial class ProductEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName = null!;
    private Label lblQuantity = null!;
    private Label lblCategory = null!;
    private TextBox txtName = null!;
    private TextBox txtQuantity = null!;
    private TextBox txtCategory = null!;
    private CheckBox chkBought = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private TableLayoutPanel layout = null!;
    private FlowLayoutPanel buttonsPanel = null!;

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
        txtName = new TextBox();
        txtQuantity = new TextBox();
        txtCategory = new TextBox();
        chkBought = new CheckBox();
        btnSave = new Button();
        btnCancel = new Button();
        layout = new TableLayoutPanel();
        buttonsPanel = new FlowLayoutPanel();
        layout.SuspendLayout();
        buttonsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // layout
        // 
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(lblName, 0, 0);
        layout.Controls.Add(txtName, 1, 0);
        layout.Controls.Add(lblQuantity, 0, 1);
        layout.Controls.Add(txtQuantity, 1, 1);
        layout.Controls.Add(lblCategory, 0, 2);
        layout.Controls.Add(txtCategory, 1, 2);
        layout.Controls.Add(chkBought, 1, 3);
        layout.Controls.Add(buttonsPanel, 0, 4);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(12, 12);
        layout.Name = "layout";
        layout.RowCount = 5;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.Size = new Size(460, 192);
        layout.TabIndex = 0;
        // 
        // lblName
        // 
        lblName.Anchor = AnchorStyles.Left;
        lblName.AutoSize = true;
        lblName.Location = new Point(3, 10);
        lblName.Name = "lblName";
        lblName.Size = new Size(98, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Название товара";
        // 
        // txtName
        // 
        txtName.Dock = DockStyle.Fill;
        txtName.Location = new Point(133, 6);
        txtName.Margin = new Padding(3, 6, 3, 3);
        txtName.Name = "txtName";
        txtName.Size = new Size(324, 23);
        txtName.TabIndex = 1;
        // 
        // lblQuantity
        // 
        lblQuantity.Anchor = AnchorStyles.Left;
        lblQuantity.AutoSize = true;
        lblQuantity.Location = new Point(3, 46);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(121, 15);
        lblQuantity.TabIndex = 2;
        lblQuantity.Text = "Количество/единица";
        // 
        // txtQuantity
        // 
        txtQuantity.Dock = DockStyle.Fill;
        txtQuantity.Location = new Point(133, 42);
        txtQuantity.Margin = new Padding(3, 6, 3, 3);
        txtQuantity.Name = "txtQuantity";
        txtQuantity.Size = new Size(324, 23);
        txtQuantity.TabIndex = 3;
        // 
        // lblCategory
        // 
        lblCategory.Anchor = AnchorStyles.Left;
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(3, 82);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(41, 15);
        lblCategory.TabIndex = 4;
        lblCategory.Text = "Отдел";
        // 
        // txtCategory
        // 
        txtCategory.Dock = DockStyle.Fill;
        txtCategory.Location = new Point(133, 78);
        txtCategory.Margin = new Padding(3, 6, 3, 3);
        txtCategory.Name = "txtCategory";
        txtCategory.Size = new Size(324, 23);
        txtCategory.TabIndex = 5;
        // 
        // chkBought
        // 
        chkBought.Anchor = AnchorStyles.Left;
        chkBought.AutoSize = true;
        chkBought.Location = new Point(133, 116);
        chkBought.Name = "chkBought";
        chkBought.Size = new Size(130, 19);
        chkBought.TabIndex = 6;
        chkBought.Text = "Уже в корзине";
        chkBought.UseVisualStyleBackColor = true;
        // 
        // buttonsPanel
        // 
        buttonsPanel.Anchor = AnchorStyles.Right;
        buttonsPanel.AutoSize = true;
        buttonsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layout.SetColumnSpan(buttonsPanel, 2);
        buttonsPanel.Controls.Add(btnSave);
        buttonsPanel.Controls.Add(btnCancel);
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Location = new Point(292, 152);
        buttonsPanel.Margin = new Padding(0);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Size = new Size(168, 31);
        buttonsPanel.TabIndex = 7;
        buttonsPanel.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.Location = new Point(90, 3);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(75, 25);
        btnSave.TabIndex = 0;
        btnSave.Text = "Сохранить";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.AutoSize = true;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(9, 3);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(75, 25);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // ProductEditForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(484, 216);
        Controls.Add(layout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProductEditForm";
        Padding = new Padding(12);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Товар";
        layout.ResumeLayout(false);
        layout.PerformLayout();
        buttonsPanel.ResumeLayout(false);
        buttonsPanel.PerformLayout();
        ResumeLayout(false);
    }
}
