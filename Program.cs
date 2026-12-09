using System.Globalization;

namespace MeridianERP;

internal static class Program
{
    [STAThread]
    static void Main() { CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR"); CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR"); CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture; CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture; ApplicationConfiguration.Initialize(); Application.Run(new MainForm()); }
}

sealed class MainForm : Form
{
    static readonly Color Ink = Color.FromArgb(28, 39, 55), Muted = Color.FromArgb(126, 138, 153), Blue = Color.FromArgb(62, 112, 232), Line = Color.FromArgb(231, 235, 241), Canvas = Color.FromArgb(247, 249, 252);
    readonly DataStore store = new();
    StoreData data; Panel content = null!; string page = "Genel Bakış";
    public MainForm()
    {
        Text = "Meridian ERP"; StartPosition = FormStartPosition.CenterScreen; MinimumSize = new Size(1000, 680); Size = new Size(1280, 820); BackColor = Canvas; Font = new Font("Segoe UI", 9.5f); DoubleBuffered = true;
        data = store.Load(); BuildShell(); ShowPage("Overview");
    }
    void Save() => store.Save(data);
    void BuildShell()
    {
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 228, BackColor = Color.White, Padding = new Padding(18, 22, 14, 16) }; Controls.Add(sidebar);
        var logo = new Panel { Height = 46, Dock = DockStyle.Top }; logo.Controls.Add(new Label { Text = "◈", ForeColor = Blue, Font = new Font("Segoe UI Symbol", 23, FontStyle.Bold), AutoSize = true, Location = new Point(2, -2) }); logo.Controls.Add(new Label { Text = "meridian", ForeColor = Ink, Font = new Font("Segoe UI", 17, FontStyle.Bold), AutoSize = true, Location = new Point(39, 5) }); sidebar.Controls.Add(logo);
        var nav = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 210, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 18, 0, 0) }; sidebar.Controls.Add(nav);
        foreach (var item in new[] { ("Overview", "Genel Bakış", "▦"), ("Inventory", "Stoklar", "▤"), ("Orders", "Siparişler", "⇄"), ("Movements", "Stok hareketleri", "↕") }) { var b = NavButton(item.Item3 + "    " + item.Item2); b.Click += (_, _) => ShowPage(item.Item1); nav.Controls.Add(b); }
        var bottom = new Label { Text = "ÇALIŞMA ALANI\n\n  Meridian Tedarik\n  Ücretsiz plan", Dock = DockStyle.Bottom, Height = 84, ForeColor = Muted, Font = new Font("Segoe UI", 9), TextAlign = ContentAlignment.MiddleLeft }; sidebar.Controls.Add(bottom);
        var top = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(28, 15, 28, 12) }; Controls.Add(top); top.BringToFront(); top.Controls.Add(new Label { Text = "Meridian Tedarik  ▾", AutoSize = true, ForeColor = Ink, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(28, 26) }); var user = new Label { Text = "MA", BackColor = Color.FromArgb(231, 238, 255), ForeColor = Blue, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(38, 38), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(top.Width - 72, 18) }; top.Controls.Add(user); top.Resize += (_, _) => user.Left = top.ClientSize.Width - 66;
        content = new Panel { Dock = DockStyle.Fill, BackColor = Canvas, Padding = new Padding(30, 25, 30, 22), AutoScroll = true }; Controls.Add(content); content.BringToFront();
    }
    Button NavButton(string text) => new() { Text = text, Width = 190, Height = 43, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, BackColor = Color.White, ForeColor = Muted, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand, Padding = new Padding(12, 0, 0, 0) };
    Label LabelText(string text, int size = 10, bool bold = false, Color? color = null) => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color ?? Ink };
    void ShowPage(string name)
    {
        page = name; content.Controls.Clear(); content.SuspendLayout();
        var wrap = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Width = 960, BackColor = Canvas }; content.Controls.Add(wrap);
        string title = name == "Overview" ? "Genel Bakış" : name == "Inventory" ? "Stoklar" : name == "Orders" ? "Siparişler" : "Stok hareketleri";
        var head = new Panel { Width = 960, Height = 66, Margin = new Padding(0, 0, 0, 16) }; head.Controls.Add(LabelText(title, 23, true)); var sub = LabelText(name == "Overview" ? "İşletmenizde bugün neler oluyor, göz atın." : name == "Inventory" ? "Ürünleri, stok seviyelerini ve tedarik bilgilerini yönetin." : name == "Orders" ? "Siparişleri oluşturun ve durumlarını takip edin." : "Stok giriş ve çıkışlarının kayıtlarını inceleyin.", 10, false, Muted); sub.Location = new Point(0, 39); head.Controls.Add(sub); wrap.Controls.Add(head);
        if (name == "Overview") BuildOverview(wrap); else if (name == "Inventory") BuildInventory(wrap); else if (name == "Orders") BuildOrders(wrap); else BuildMovements(wrap);
        content.ResumeLayout();
    }
    Panel Card(int width, int height) => new() { Width = width, Height = height, BackColor = Color.White, Margin = new Padding(0, 0, 14, 14), Padding = new Padding(18), BorderStyle = BorderStyle.FixedSingle };
    void BuildOverview(FlowLayoutPanel wrap)
    {
        int low = data.Products.Count(p => p.Stock <= p.ReorderAt); decimal revenue = data.Orders.Where(o => o.Status != "Cancelled").Sum(o => o.Total);
        var row = new FlowLayoutPanel { Width = 960, Height = 126, WrapContents = false }; wrap.Controls.Add(row);
        AddMetric(row, "TOPLAM CİRO", revenue.ToString("C0"), "↑ %12,8  geçen aya göre", "↗"); AddMetric(row, "SİPARİŞLER", data.Orders.Count.ToString(), "↑ %8,2  geçen aya göre", "⇄"); AddMetric(row, "ÜRÜNLER", data.Products.Count.ToString(), "Tüm kategoriler", "▤"); AddMetric(row, "AZALAN STOK", low.ToString(), low == 0 ? "Stoklar yeterli görünüyor" : "İlginiz gerekiyor", "⚠");
        var two = new FlowLayoutPanel { Width = 960, Height = 328, WrapContents = false }; wrap.Controls.Add(two);
        var orders = Card(584, 310); orders.Controls.Add(LabelText("Son siparişler", 12, true)); var view = SmallButton("Tümünü gör →"); view.Size = new Size(90, 28); view.Location = new Point(465, 12); view.Click += (_, _) => ShowPage("Orders"); orders.Controls.Add(view); var grid = MakeGrid(orders, ["SİPARİŞ", "MÜŞTERİ", "DURUM", "TUTAR"], new[] { 105, 175, 120, 95 }); grid.Location = new Point(14, 49); grid.Size = new Size(552, 238); foreach (var o in data.Orders.Take(5)) grid.Rows.Add(o.Id, o.Customer, o.Status, o.Total.ToString("C")); two.Controls.Add(orders);
        var stock = Card(346, 310); stock.Controls.Add(LabelText("Stok uyarıları", 12, true)); var lowList = data.Products.Where(p => p.Stock <= p.ReorderAt).ToList(); if (lowList.Count == 0) stock.Controls.Add(new Label { Text = "✓  Tüm ürünlerin stok seviyesi yeterli.", Location = new Point(18, 78), AutoSize = true, ForeColor = Color.FromArgb(30, 143, 96) }); else { int y = 62; foreach (var p in lowList.Take(5)) { stock.Controls.Add(new Label { Text = p.Name, Location = new Point(18, y), AutoSize = true, ForeColor = Ink }); stock.Controls.Add(new Label { Text = $"{p.Stock} adet", Location = new Point(245, y), AutoSize = true, ForeColor = Color.FromArgb(205, 112, 44), Font = new Font("Segoe UI", 9, FontStyle.Bold) }); y += 42; } } two.Controls.Add(stock);
        var note = new Panel { Width = 944, Height = 74, BackColor = Color.FromArgb(235, 241, 255), Margin = new Padding(0, 2, 0, 0), Padding = new Padding(16) }; note.Controls.Add(new Label { Text = "✦  İşletmenizin operasyonları senkronize", AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(49, 82, 158), Location = new Point(16, 12) }); note.Controls.Add(new Label { Text = "Stok ve sipariş güncellemeleriniz bu cihazda saklanır.", AutoSize = true, ForeColor = Color.FromArgb(78, 102, 153), Location = new Point(16, 37) }); wrap.Controls.Add(note);
    }
    void AddMetric(FlowLayoutPanel row, string title, string value, string trend, string icon)
    {
        var p = Card(225, 108); p.Controls.Add(LabelText(title, 8, true, Muted)); p.Controls.Add(new Label { Text = icon, ForeColor = Blue, Font = new Font("Segoe UI", 15, FontStyle.Bold), AutoSize = true, Location = new Point(183, 13) }); var v = LabelText(value, 23, true); v.Location = new Point(17, 31); p.Controls.Add(v); var t = LabelText(trend, 8, false, trend.StartsWith("↑") ? Color.FromArgb(36, 150, 104) : Muted); t.Location = new Point(17, 73); p.Controls.Add(t); row.Controls.Add(p);
    }
    void BuildInventory(FlowLayoutPanel wrap)
    {
        DataGridView grid = null!;
        var bar = new Panel { Width = 944, Height = 50, Margin = new Padding(0, 0, 0, 10) }; var add = PrimaryButton("＋  Ürün ekle"); add.Size = new Size(142, 38); add.Location = new Point(790, 3); add.Click += (_, _) => EditProduct(null); bar.Controls.Add(add); var movement = SmallButton("↕  Stok işle"); movement.Size = new Size(146, 38); movement.Location = new Point(630, 3); movement.Click += (_, _) => { var sku = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Tag?.ToString() : null; var product = data.Products.FirstOrDefault(p => p.Sku == sku); if (product == null) { MessageBox.Show(this, "Önce stok hareketi yapılacak ürünü seçin.", "Ürün seçilmedi"); return; } ChangeStock(product); }; bar.Controls.Add(movement); var search = new TextBox { PlaceholderText = "Ürün ara…", Width = 245, Location = new Point(0, 8), Font = new Font("Segoe UI", 10) }; bar.Controls.Add(search); wrap.Controls.Add(bar);
        var card = Card(944, 455); grid = MakeGrid(card, ["STOK KODU", "ÜRÜN", "KATEGORİ", "STOK", "ALT SINIR", "BİRİM FİYAT", ""], new[] { 92, 220, 130, 86, 92, 104, 72 }); grid.Location = new Point(10, 15); grid.Size = new Size(918, 425); wrap.Controls.Add(card);
        void Fill(string filter = "") { grid.Rows.Clear(); foreach (var p in data.Products.Where(p => (p.Name + p.Sku + p.Category).Contains(filter, StringComparison.OrdinalIgnoreCase))) { int i = grid.Rows.Add(p.Sku, p.Name, p.Category, p.Stock, p.ReorderAt, p.Price.ToString("C"), "Düzenle"); grid.Rows[i].Tag = p.Sku; if (p.Stock <= p.ReorderAt) grid.Rows[i].Cells[3].Style.ForeColor = Color.FromArgb(204, 112, 43); } }
        Fill(); search.TextChanged += (_, _) => Fill(search.Text); grid.CellClick += (_, e) => { if (e.RowIndex >= 0 && e.ColumnIndex == 6) EditProduct(data.Products.FirstOrDefault(p => p.Sku == grid.Rows[e.RowIndex].Tag?.ToString())); };
    }
    void BuildOrders(FlowLayoutPanel wrap)
    {
        DataGridView grid = null!;
        var bar = new Panel { Width = 944, Height = 50, Margin = new Padding(0, 0, 0, 10) }; var add = PrimaryButton("＋  Sipariş oluştur"); add.Size = new Size(150, 38); add.Location = new Point(780, 3); add.Click += (_, _) => AddOrder(); bar.Controls.Add(add); wrap.Controls.Add(bar);
        var status = SmallButton("Durumu güncelle"); status.Size = new Size(146, 38); status.Location = new Point(620, 3); status.Click += (_, _) => { if (grid.SelectedRows.Count == 0) { MessageBox.Show(this, "Önce bir sipariş seçin.", "Sipariş seçilmedi"); return; } UpdateOrderStatus(grid.SelectedRows[0].Tag?.ToString()); }; bar.Controls.Add(status);
        var card = Card(944, 455); grid = MakeGrid(card, ["SİPARİŞ NO", "MÜŞTERİ", "TARİH", "DURUM", "TUTAR"], new[] { 135, 220, 190, 145, 120 }); grid.Location = new Point(10, 15); grid.Size = new Size(918, 425); foreach (var o in data.Orders) { int i = grid.Rows.Add(o.Id, o.Customer, o.Date, o.Status, o.Total.ToString("C")); grid.Rows[i].Tag = o.Id; } wrap.Controls.Add(card);
    }
    void BuildMovements(FlowLayoutPanel wrap)
    {
        var card = Card(944, 455); var grid = MakeGrid(card, ["TARİH", "STOK KODU", "ÜRÜN", "İŞLEM", "ADET", "AÇIKLAMA"], new[] { 145, 105, 190, 115, 70, 250 }); grid.Location = new Point(10, 15); grid.Size = new Size(918, 425);
        foreach (var m in data.Movements.OrderByDescending(m => m.Date)) grid.Rows.Add(m.Date, m.Sku, m.ProductName, m.Action, m.Quantity, m.Note);
        wrap.Controls.Add(card);
    }
    DataGridView MakeGrid(Control parent, string[] headers, int[] widths)
    {
        var g = new DataGridView { AllowUserToAddRows = false, AllowUserToResizeRows = false, RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, GridColor = Line, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 38, RowTemplate = { Height = 39 }, Font = new Font("Segoe UI", 9), SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None };
        for (int i = 0; i < headers.Length; i++) g.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = headers[i], Width = widths[i], SortMode = DataGridViewColumnSortMode.Automatic });
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(249, 250, 252), ForeColor = Muted, Font = new Font("Segoe UI", 8, FontStyle.Bold), SelectionBackColor = Color.FromArgb(249, 250, 252), SelectionForeColor = Muted }; g.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, ForeColor = Ink, SelectionBackColor = Color.FromArgb(237, 242, 252), SelectionForeColor = Ink, Padding = new Padding(4, 0, 2, 0) }; g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 253, 255); parent.Controls.Add(g); return g;
    }
    Button PrimaryButton(string text) { var b = new Button { Text = text, Size = new Size(142, 38), BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; return b; }
    Button SmallButton(string text) => new() { Text = text, Size = new Size(76, 28), FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, BackColor = Color.White, ForeColor = Blue, Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand };
    void EditProduct(Product? p)
    {
        using var d = new Form { Text = p == null ? "Yeni ürün kartı" : "Ürün kartını düzenle", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(390, 570), MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, Font = Font };
        var fields = new Dictionary<string, Control>();
        void TextField(string key, string label, string value, int y, int height = 25) { d.Controls.Add(new Label { Text = label, Location = new Point(22, y), AutoSize = true, ForeColor = Muted }); var t = new TextBox { Text = value, Location = new Point(22, y + 20), Width = 344, Height = height }; d.Controls.Add(t); fields[key] = t; }
        TextField("Name", "Ürün adı *", p?.Name ?? "", 16); TextField("Sku", "Stok kodu *", p?.Sku ?? "MR-" + Random.Shared.Next(1000,9999), 72);
        d.Controls.Add(new Label { Text = "Kategori", Location = new Point(22, 128), AutoSize = true, ForeColor = Muted }); var category = new ComboBox { Location = new Point(22, 148), Width = 344, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems }; category.Items.AddRange(["Aksesuarlar", "Adaptörler", "Ekranlar", "Kameralar", "Ses Sistemleri", "Genel"]); category.Text = p?.Category ?? "Genel"; d.Controls.Add(category); fields["Category"] = category;
        TextField("Stock", "Mevcut stok *", (p?.Stock ?? 0).ToString(), 184); TextField("ReorderAt", "Minimum stok seviyesi *", (p?.ReorderAt ?? 10).ToString(), 240); TextField("Price", "Birim satış fiyatı (₺) *", (p?.Price ?? 0).ToString("0.00"), 296); TextField("Supplier", "Tedarikçi", p?.Supplier ?? "", 352);
        d.Controls.Add(new Label { Text = "Ürün açıklaması", Location = new Point(22, 408), AutoSize = true, ForeColor = Muted }); var description = new TextBox { Text = p?.Description ?? "", Location = new Point(22, 428), Width = 344, Height = 58, Multiline = true, ScrollBars = ScrollBars.Vertical }; d.Controls.Add(description); fields["Description"] = description;
        var cancel = SmallButton("Vazgeç"); cancel.Size = new Size(90, 38); cancel.Location = new Point(172, 515); cancel.Click += (_, _) => d.Close(); d.Controls.Add(cancel);
        var save = PrimaryButton("Kaydet"); save.Location = new Point(266, 515); save.Click += (_, _) =>
        {
            string sku = fields["Sku"].Text.Trim(); string productName = fields["Name"].Text.Trim();
            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(productName) || !int.TryParse(fields["Stock"].Text, out int stock) || stock < 0 || !int.TryParse(fields["ReorderAt"].Text, out int reorderAt) || reorderAt < 0 || !decimal.TryParse(fields["Price"].Text, out decimal price) || price < 0) { MessageBox.Show(d, "Zorunlu alanları kontrol edin. Stok ve minimum stok negatif olamaz; fiyat geçerli olmalıdır.", "Ürün bilgilerini kontrol edin"); return; }
            if (data.Products.Any(x => x.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase) && x.Sku != p?.Sku)) { MessageBox.Show(d, "Bu stok kodu başka bir üründe kullanılıyor.", "Stok kodu zaten mevcut"); return; }
            var item = new Product(sku, productName, category.Text.Trim(), stock, reorderAt, price, fields["Supplier"].Text.Trim(), description.Text.Trim());
            if (p == null) { data.Products.Add(item); if (stock > 0) data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), sku, productName, "Açılış stoğu", stock, "Ürün kaydı oluşturuldu")); }
            else { int index = data.Products.IndexOf(p); data.Products[index] = item; if (p.Stock != stock) data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), sku, productName, "Stok düzeltme", stock - p.Stock, "Ürün kartından düzenlendi")); }
            Save(); d.DialogResult = DialogResult.OK; d.Close();
        }; d.Controls.Add(save); d.AcceptButton = save; d.CancelButton = cancel; if (d.ShowDialog(this) == DialogResult.OK) ShowPage("Inventory");
    }
    void ChangeStock(Product product)
    {
        using var d = new Form { Text = "Stok hareketi kaydet", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(380, 330), MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, Font = Font };
        d.Controls.Add(new Label { Text = product.Name + "  ·  Mevcut stok: " + product.Stock, Location = new Point(22, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Ink });
        d.Controls.Add(new Label { Text = "İşlem türü", Location = new Point(22, 65), AutoSize = true, ForeColor = Muted }); var action = new ComboBox { Location = new Point(22, 86), Width = 336, DropDownStyle = ComboBoxStyle.DropDownList }; action.Items.AddRange(["Stok girişi", "Stok çıkışı"]); action.SelectedIndex = 0; d.Controls.Add(action);
        d.Controls.Add(new Label { Text = "Adet", Location = new Point(22, 127), AutoSize = true, ForeColor = Muted }); var quantity = new NumericUpDown { Location = new Point(22, 148), Width = 336, Minimum = 1, Maximum = 100000, Value = 1 }; d.Controls.Add(quantity);
        d.Controls.Add(new Label { Text = "Açıklama", Location = new Point(22, 190), AutoSize = true, ForeColor = Muted }); var note = new TextBox { Location = new Point(22, 211), Width = 336, PlaceholderText = "Örn. tedarikçi teslimatı" }; d.Controls.Add(note);
        var cancel = SmallButton("Vazgeç"); cancel.Size = new Size(90, 38); cancel.Location = new Point(108, 270); cancel.Click += (_, _) => d.Close(); d.Controls.Add(cancel);
        var save = PrimaryButton("Hareketi kaydet"); save.Size = new Size(150, 38); save.Location = new Point(208, 270); save.Click += (_, _) =>
        {
            int amount = (int)quantity.Value; bool incoming = action.SelectedIndex == 0;
            // Elle yapılan çıkışlar stoğu negatife düşürmesin.
            if (!incoming && amount > product.Stock) { MessageBox.Show(d, "Stok çıkışı mevcut stoktan fazla olamaz.", "Yetersiz stok"); return; }
            int delta = incoming ? amount : -amount; int index = data.Products.FindIndex(p => p.Sku == product.Sku); data.Products[index] = product with { Stock = product.Stock + delta };
            data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), product.Sku, product.Name, action.Text, delta, note.Text.Trim())); Save(); d.DialogResult = DialogResult.OK; d.Close();
        }; d.Controls.Add(save); if (d.ShowDialog(this) == DialogResult.OK) ShowPage("Inventory");
    }
    void UpdateOrderStatus(string? orderId)
    {
        var current = data.Orders.FirstOrDefault(o => o.Id == orderId); if (current == null) return;
        using var d = new Form { Text = "Sipariş durumunu güncelle", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(380, 180), MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, Font = Font };
        d.Controls.Add(new Label { Text = current.Id + "  ·  " + current.Customer, Location = new Point(22, 22), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Ink });
        d.Controls.Add(new Label { Text = "Yeni durum", Location = new Point(22, 62), AutoSize = true, ForeColor = Muted }); var status = new ComboBox { Location = new Point(22, 83), Width = 336, DropDownStyle = ComboBoxStyle.DropDownList }; status.Items.AddRange(["Hazırlanıyor", "Kargolandı", "Teslim Edildi", "İptal Edildi"]); status.SelectedItem = status.Items.Contains(current.Status) ? current.Status : "Hazırlanıyor"; d.Controls.Add(status);
        var save = PrimaryButton("Durumu kaydet"); save.Size = new Size(150, 38); save.Location = new Point(208, 126); save.Click += (_, _) =>
        {
            string nextStatus = status.Text;
            if (current.Status == "İptal Edildi" && nextStatus != "İptal Edildi" && current.Quantity > 0)
            {
                // İptalden geri alınan sipariş için önce ürünleri yeniden ayır.
                int idx = data.Products.FindIndex(p => p.Sku == current.Sku); if (idx >= 0) { var product = data.Products[idx]; if (product.Stock < current.Quantity) { MessageBox.Show(d, "Bu sipariş için stokta yeterli ürün yok.", "Yetersiz stok"); return; } data.Products[idx] = product with { Stock = product.Stock - current.Quantity }; data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), product.Sku, product.Name, "Sipariş çıkışı", -current.Quantity, current.Id + " yeniden etkinleştirildi")); }
            }
            if (nextStatus == "İptal Edildi" && current.Status != "İptal Edildi" && current.Quantity > 0)
            {
                // Sipariş iptalinde daha önce düşülen adedi stoğa geri koy.
                int idx = data.Products.FindIndex(p => p.Sku == current.Sku); if (idx >= 0) { var product = data.Products[idx]; data.Products[idx] = product with { Stock = product.Stock + current.Quantity }; data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), product.Sku, product.Name, "Sipariş iadesi", current.Quantity, current.Id + " iptal edildi")); }
            }
            data.Orders[data.Orders.IndexOf(current)] = current with { Status = nextStatus }; Save(); d.DialogResult = DialogResult.OK; d.Close();
        }; d.Controls.Add(save); if (d.ShowDialog(this) == DialogResult.OK) ShowPage("Orders");
    }
    void AddOrder()
    {
        if (data.Products.Count == 0) { MessageBox.Show(this, "Sipariş oluşturmadan önce en az bir ürün ekleyin.", "Ürün bulunamadı"); return; }
        using var d = new Form { Text = "Yeni sipariş", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(390, 310), MaximizeBox = false, MinimizeBox = false, BackColor = Color.White, Font = Font };
        d.Controls.Add(new Label { Text = "Müşteri adı", Location = new Point(22, 20), AutoSize = true, ForeColor = Muted }); var customer = new TextBox { Location = new Point(22, 41), Width = 344 }; d.Controls.Add(customer);
        d.Controls.Add(new Label { Text = "Ürün", Location = new Point(22, 79), AutoSize = true, ForeColor = Muted }); var productBox = new ComboBox { Location = new Point(22, 100), Width = 344, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = data.Products.ToList(), DisplayMember = "Name" }; d.Controls.Add(productBox);
        d.Controls.Add(new Label { Text = "Adet", Location = new Point(22, 138), AutoSize = true, ForeColor = Muted }); var quantity = new NumericUpDown { Location = new Point(22, 159), Width = 344, Minimum = 1, Maximum = 1000, Value = 1 }; d.Controls.Add(quantity);
        var total = new Label { Location = new Point(22, 201), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Ink }; d.Controls.Add(total);
        void UpdateTotal() { if (productBox.SelectedItem is Product selected) total.Text = $"Sipariş tutarı: {(selected.Price * quantity.Value).ToString("C")}"; }
        productBox.SelectedIndexChanged += (_, _) => UpdateTotal(); quantity.ValueChanged += (_, _) => UpdateTotal(); UpdateTotal();
        var save = PrimaryButton("Siparişi oluştur"); save.Size = new Size(160, 38); save.Location = new Point(206, 252); save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(customer.Text) || productBox.SelectedItem is not Product selected) { MessageBox.Show(d, "Müşteri adı ve ürün seçimi zorunludur.", "Sipariş bilgilerini kontrol edin"); return; }
            int amount = (int)quantity.Value; if (amount > selected.Stock) { MessageBox.Show(d, "Sipariş miktarı mevcut stoktan fazla.", "Yetersiz stok"); return; }
            // Tutarı ürün fiyatından hesapla, elle girilen toplamların hatalı olmasını önle.
            string id = "#SIP-" + Random.Shared.Next(2409, 9999); decimal sum = selected.Price * amount; data.Orders.Insert(0, new Order(id, customer.Text.Trim(), DateTime.Now.ToString("dd.MM.yyyy HH:mm"), "Hazırlanıyor", sum, selected.Sku, amount));
            int i = data.Products.FindIndex(p => p.Sku == selected.Sku); data.Products[i] = selected with { Stock = selected.Stock - amount }; data.Movements.Add(new StockMovement(DateTime.Now.ToString("dd.MM.yyyy HH:mm"), selected.Sku, selected.Name, "Sipariş çıkışı", -amount, id)); Save(); d.DialogResult = DialogResult.OK; d.Close();
        }; d.Controls.Add(save); if (d.ShowDialog(this) == DialogResult.OK) ShowPage("Orders");
    }
}
