using System.Drawing;
using System.Windows.Forms;

namespace ESporYonetimSistemi.Forms
{
    /// <summary>
    /// Modern koyu tema renkleri ve kontrol stillendirme yardımcıları.
    /// Guna UI olmadığında bile profesyonel görünüm sağlar.
    /// </summary>
    public static class Tema
    {
        // Koyu e-spor renk paleti
        public static readonly Color ArkaPlan      = Color.FromArgb(18, 18, 24);
        public static readonly Color Panel         = Color.FromArgb(28, 28, 38);
        public static readonly Color PanelAcik     = Color.FromArgb(38, 38, 52);
        public static readonly Color Vurgu         = Color.FromArgb(231, 76, 60);   // kırmızı - e-spor
        public static readonly Color VurguHover    = Color.FromArgb(192, 57, 43);
        public static readonly Color VurguMavi     = Color.FromArgb(52, 152, 219);
        public static readonly Color BasariYesil   = Color.FromArgb(46, 204, 113);
        public static readonly Color UyariSari     = Color.FromArgb(241, 196, 15);
        public static readonly Color Metin         = Color.FromArgb(236, 240, 241);
        public static readonly Color MetinSilik    = Color.FromArgb(149, 165, 166);
        public static readonly Color KenarCizgi    = Color.FromArgb(52, 52, 70);

        // Fontlar
        public static readonly Font BaslikFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font ButonFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        public static void FormStyle(Form form)
        {
            form.BackColor = ArkaPlan;
            form.ForeColor = Metin;
            form.Font = NormalFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
        }

        public static Button ModernButon(string metin, Color? arkaPlan = null)
        {
            var btn = new Button
            {
                Text = metin,
                BackColor = arkaPlan ?? Vurgu,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = ButonFont,
                Cursor = Cursors.Hand,
                Height = 42
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(btn.BackColor, 0.05f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(btn.BackColor, 0.05f);
            return btn;
        }

        public static TextBox ModernTextBox()
        {
            var tb = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = PanelAcik,
                ForeColor = Metin,
                Font = NormalFont,
                Height = 30
            };
            return tb;
        }

        public static Label ModernLabel(string metin, bool baslik = false)
        {
            return new Label
            {
                Text = metin,
                ForeColor = baslik ? Metin : MetinSilik,
                Font = baslik ? AltBaslikFont : NormalFont,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        public static void GridStyle(DataGridView grid)
        {
            grid.BackgroundColor = Panel;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = KenarCizgi;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;

            grid.DefaultCellStyle.BackColor = Panel;
            grid.DefaultCellStyle.ForeColor = Metin;
            grid.DefaultCellStyle.SelectionBackColor = Vurgu;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = NormalFont;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PanelAcik;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Metin;
            grid.ColumnHeadersDefaultCellStyle.Font = ButonFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PanelAcik;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            grid.RowTemplate.Height = 34;
            grid.AlternatingRowsDefaultCellStyle.BackColor = PanelAcik;
        }
    }
}
