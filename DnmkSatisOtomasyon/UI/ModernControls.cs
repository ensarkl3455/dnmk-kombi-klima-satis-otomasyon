using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace DnmkSatisOtomasyon.UI
{
    public class ModernPanel : Panel
    {
        public int CornerRadius { get; set; } = 14;
        public Color BorderColor { get; set; } = Color.FromArgb(226, 232, 240);
        public Color FillColor { get; set; } = Color.White;
        public int BorderThickness { get; set; } = 1;

        public ModernPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color outerBg = ThemeHelper.GetEffectiveBackColor(Parent);
            e.Graphics.Clear(outerBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = ThemeHelper.RoundedRect(rect, CornerRadius))
            using (var fill = new SolidBrush(FillColor))
            {
                e.Graphics.FillPath(fill, path);
                if (BorderThickness > 0)
                {
                    using (var pen = new Pen(BorderColor, BorderThickness))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    public class ModernButton : Button
    {
        public int CornerRadius { get; set; } = 10;
        public Color BaseColor { get; set; } = Color.FromArgb(2, 132, 199);
        public Color HoverColor { get; set; } = Color.FromArgb(3, 105, 161);
        private bool _hovering;

        public ModernButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 9.5F);
            UseVisualStyleBackColor = false;
            UseMnemonic = false;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color parentBg = ThemeHelper.GetEffectiveBackColor(Parent);
            e.Graphics.Clear(parentBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color bg = !Enabled ? Color.FromArgb(148, 163, 184) : (_hovering ? HoverColor : BaseColor);
            Color effectiveBg = (bg == Color.Transparent || bg.A == 0) ? parentBg : bg;

            if (bg != Color.Transparent && bg.A > 0)
            {
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                using (var path = ThemeHelper.RoundedRect(rect, CornerRadius))
                using (var br = new SolidBrush(bg))
                {
                    e.Graphics.FillPath(br, path);
                }
            }

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;
            if (TextAlign == ContentAlignment.MiddleLeft) flags |= TextFormatFlags.Left;
            else if (TextAlign == ContentAlignment.MiddleRight) flags |= TextFormatFlags.Right;
            else flags |= TextFormatFlags.HorizontalCenter;

            int padX = TextAlign == ContentAlignment.MiddleLeft ? Padding.Left + 10 : 6;
            int padRight = TextAlign == ContentAlignment.MiddleRight ? Padding.Right + 10 : 6;
            var textRect = new Rectangle(padX, 2, Math.Max(1, Width - padX - padRight), Math.Max(1, Height - 4));
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, ForeColor, effectiveBg, flags);
        }
    }

    public static class ThemeHelper
    {
        public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive = Color.FromArgb(2, 132, 199);
        public static readonly Color CanvasBg = Color.FromArgb(244, 247, 251);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderLight = Color.FromArgb(226, 232, 240);
        public static readonly Color Primary = Color.FromArgb(2, 132, 199);
        public static readonly Color PrimaryDark = Color.FromArgb(3, 105, 161);
        public static readonly Color Success = Color.FromArgb(16, 185, 129);
        public static readonly Color SuccessDark = Color.FromArgb(5, 150, 105);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color WarningDark = Color.FromArgb(217, 119, 6);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color DangerDark = Color.FromArgb(220, 38, 38);
        public static readonly Color Purple = Color.FromArgb(124, 58, 237);
        public static readonly Color PurpleDark = Color.FromArgb(109, 40, 217);
        public static readonly Color Slate = Color.FromArgb(71, 85, 105);
        public static readonly Color SlateDark = Color.FromArgb(51, 65, 85);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Font FontDisplay = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontHeading = new Font("Segoe UI Semibold", 12F);
        public static readonly Font FontBody = new Font("Segoe UI", 9.5F);
        public static readonly Font FontBold = new Font("Segoe UI Semibold", 9.5F);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.5F);

        public static Color GetEffectiveBackColor(Control control)
        {
            Control cur = control;
            while (cur != null)
            {
                if (cur is ModernPanel mp && mp.FillColor != Color.Transparent && mp.FillColor.A > 0)
                    return mp.FillColor;
                if (cur.BackColor != Color.Transparent && cur.BackColor.A > 0)
                    return cur.BackColor;
                cur = cur.Parent;
            }
            return CanvasBg;
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (radius <= 0) { path.AddRectangle(bounds); return path; }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StyleForm(Form form, string title, int width = 1280, int height = 780)
        {
            form.Text = title;
            form.Size = new Size(width, height);
            form.MinimumSize = new Size(960, 620);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = CanvasBg;
            form.Font = FontBody;
        }

        public static ModernButton CreateButton(string text, Color baseColor, Color hoverColor, int width = 130, int height = 38, int radius = 9)
        {
            return new ModernButton
            {
                Text = text,
                BaseColor = baseColor,
                HoverColor = hoverColor,
                Size = new Size(width, height),
                CornerRadius = radius,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        public static Label CreateLabel(string text, int x, int y, bool muted = false)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = muted ? TextMuted : TextDark,
                Font = muted ? FontSmall : FontBold,
                BackColor = Color.Transparent
            };
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeColumns = true;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 36;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI Semibold", 9F),
                Padding = new Padding(10, 8, 10, 8),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                WrapMode = DataGridViewTriState.False
            };
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextDark,
                SelectionBackColor = Color.FromArgb(224, 242, 254),
                SelectionForeColor = SidebarBg,
                Font = FontBody,
                Padding = new Padding(10, 4, 10, 4),
                WrapMode = DataGridViewTriState.False
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 252, 255)
            };

            dgv.DataBindingComplete += (s, e) => FitColumnsReadable(dgv);
            dgv.SizeChanged += (s, e) => FitColumnsReadable(dgv);
        }

        public static void FitColumnsReadable(DataGridView dgv)
        {
            if (dgv == null || dgv.IsDisposed || dgv.Columns.Count == 0 || dgv.ClientSize.Width <= 40) return;

            int visibleCount = 0;
            int totalIdeal = 0;
            int[] ideals = new int[dgv.Columns.Count];

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                var col = dgv.Columns[i];
                if (!col.Visible) continue;
                visibleCount++;
                int pref = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true) + 18;
                int minW = col.Name == "Id" ? 56 : 95;
                int maxW = 340;
                int w = Math.Max(minW, Math.Min(maxW, pref));
                ideals[i] = w;
                totalIdeal += w;
            }

            if (visibleCount == 0) return;

            int avail = dgv.ClientSize.Width - 20;
            if (totalIdeal < avail && totalIdeal > 0)
            {
                double scale = (double)avail / totalIdeal;
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (!dgv.Columns[i].Visible) continue;
                    dgv.Columns[i].Width = Math.Max(ideals[i], (int)(ideals[i] * scale));
                }
            }
            else
            {
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (!dgv.Columns[i].Visible) continue;
                    dgv.Columns[i].Width = ideals[i];
                }
            }
        }

        public static Panel CreatePageHeader(string title, string subtitle)
        {
            var pnl = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.White,
                Padding = new Padding(24, 12, 24, 10)
            };
            pnl.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderLight))
                    e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
            };
            pnl.Controls.Add(new Label
            {
                Text = title,
                UseMnemonic = false,
                Font = FontDisplay,
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(22, 10)
            });
            pnl.Controls.Add(new Label
            {
                Text = subtitle,
                UseMnemonic = false,
                Font = FontSmall,
                ForeColor = TextMuted,
                AutoSize = true,
                Location = new Point(24, 44)
            });
            return pnl;
        }

        public static int SafeInt(object value, int fallback = 0)
        {
            if (value == null || value == DBNull.Value) return fallback;
            try { return Convert.ToInt32(value); }
            catch { return fallback; }
        }

        public static decimal SafeDecimal(object value, decimal fallback = 0)
        {
            if (value == null || value == DBNull.Value) return fallback;
            try { return Convert.ToDecimal(value); }
            catch { return fallback; }
        }

        public static bool SafeBool(object value, bool fallback = false)
        {
            if (value == null || value == DBNull.Value) return fallback;
            try { return Convert.ToBoolean(value); }
            catch { return fallback; }
        }

        public static void SetNumericSafe(NumericUpDown control, object value, decimal fallback = 0)
        {
            decimal val = SafeDecimal(value, fallback);
            if (val < control.Minimum) val = control.Minimum;
            if (val > control.Maximum) val = control.Maximum;
            control.Value = val;
        }

        public static string FormatDbError(Exception ex, string duplicateMessage = null, string fkDeleteMessage = null)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    return !string.IsNullOrWhiteSpace(duplicateMessage) ? duplicateMessage : "Bu kayýt sistemde zaten mevcut.";
                if (sqlEx.Number == 547)
                    return !string.IsNullOrWhiteSpace(fkDeleteMessage) ? fkDeleteMessage : "Bu kayýt baþka kayýtlarla iliþkili olduðu için iþlem tamamlanamadý.";
            }
            return ex != null ? ex.Message : "Beklenmeyen bir hata oluþtu.";
        }
    }
}
