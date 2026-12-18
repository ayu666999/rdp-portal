using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RDP_Portal {
    /**
     * Shared palette, fonts and small helpers for the modern flat UI.
     */
    public static class Theme {
        public static readonly Color Background = Color.FromArgb(243, 246, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentDark = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentDarker = Color.FromArgb(30, 64, 175);
        public static readonly Color AccentSoft = Color.FromArgb(219, 234, 254);
        public static readonly Color AccentSofter = Color.FromArgb(239, 246, 255);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 9.75F, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font ListTitleFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font ListSubFont = new Font("Segoe UI", 8.25F, FontStyle.Regular);

        public static GraphicsPath RoundRect(Rectangle bounds, int radius) {
            var path = new GraphicsPath();
            var diameter = Math.Max(1, radius * 2);
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            if (radius <= 0) {
                path.AddRectangle(bounds);
                return path;
            }

            // top left
            path.AddArc(arc, 180, 90);
            // top right
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            // bottom right
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            // bottom left
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void RoundControl(Control control, int radius) {
            if (control.Width <= 0 || control.Height <= 0) {
                return;
            }

            using (var path = RoundRect(new Rectangle(0, 0, control.Width, control.Height), radius)) {
                var old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }
        }

        public static void StylePrimaryButton(Button button) {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = AccentDark;
            button.FlatAppearance.MouseDownBackColor = AccentDarker;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            RoundControl(button, 8);
        }

        public static void StyleSecondaryButton(Button button) {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = BorderStrong;
            button.FlatAppearance.MouseOverBackColor = AccentSofter;
            button.FlatAppearance.MouseDownBackColor = AccentSoft;
            button.BackColor = Surface;
            button.ForeColor = TextPrimary;
            button.Font = BaseFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            RoundControl(button, 8);
        }

        public static void StyleDangerButton(Button button) {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            button.FlatAppearance.MouseOverBackColor = DangerSoft;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 202, 202);
            button.BackColor = Surface;
            button.ForeColor = Danger;
            button.Font = BaseFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            RoundControl(button, 8);
        }

        public static void StyleTextBox(TextBox textBox) {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Surface;
            textBox.ForeColor = TextPrimary;
            textBox.Font = BaseFont;
            textBox.AutoSize = false;
        }

        public static void StyleComboBox(ComboBox comboBox) {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Surface;
            comboBox.ForeColor = TextPrimary;
            comboBox.Font = BaseFont;
        }
    }

    /**
     * White rounded card with a subtle border, painted by hand for a cleaner look.
     */
    public class CardPanel : Panel {
        public int CornerRadius { get; set; } = 14;
        public Color BorderColor { get; set; } = Theme.Border;
        public Color FillColor { get; set; } = Theme.Surface;
        public Color CanvasColor { get; set; } = Theme.Background;

        public CardPanel() {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            BackColor = Theme.Background;
        }

        protected override void OnPaintBackground(PaintEventArgs e) {
            if (Width <= 0 || Height <= 0) {
                return;
            }

            e.Graphics.Clear(CanvasColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundRect(rect, CornerRadius))
            using (var brush = new SolidBrush(FillColor))
            using (var pen = new Pen(BorderColor, 1f)) {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    /**
     * Top banner with a blue gradient and soft decorative circles.
     */
    public class GradientHeaderPanel : Panel {
        public Color ColorFrom { get; set; } = Color.FromArgb(15, 23, 42);
        public Color ColorTo { get; set; } = Color.FromArgb(37, 99, 235);

        public GradientHeaderPanel() {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.FromArgb(15, 23, 42);
        }

        protected override void OnPaintBackground(PaintEventArgs e) {
            if (Width <= 0 || Height <= 0) {
                return;
            }

            var rect = ClientRectangle;
            using (var brush = new LinearGradientBrush(rect, ColorFrom, ColorTo, 0f)) {
                e.Graphics.FillRectangle(brush, rect);
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var soft = new SolidBrush(Color.FromArgb(16, 255, 255, 255))) {
                e.Graphics.FillEllipse(soft, rect.Width - 230, -120, 330, 330);
                e.Graphics.FillEllipse(soft, rect.Width - 80, 18, 180, 180);
                e.Graphics.FillEllipse(soft, rect.Width - 320, 74, 130, 130);
            }
        }
    }
}
