using System.Drawing;
using System.Drawing.Drawing2D;

namespace POS;

internal sealed class CashierDialog : Form
{
    private readonly TextBox _nameInput = new();
    private readonly Button _useNewButton = new();
    private readonly string? _currentCashier;
    private string? _selectedCashier;

    private CashierDialog(string? currentCashier)
    {
        _currentCashier = string.IsNullOrWhiteSpace(currentCashier)
            ? null
            : currentCashier.Trim();

        Text = "Cashier Login";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(460, 370);
        BackColor = Color.FromArgb(220, 226, 236);
        Padding = new Padding(1);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        Panel surface = new()
        {
            BackColor = Color.White,
            Dock = DockStyle.Fill
        };
        Controls.Add(surface);

        Panel icon = new()
        {
            BackColor = Color.FromArgb(240, 242, 255),
            Location = new Point(24, 23),
            Size = new Size(40, 40)
        };
        icon.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen pen = new(Color.FromArgb(79, 70, 229), 1.8F);
            e.Graphics.DrawEllipse(pen, 14, 8, 12, 12);
            e.Graphics.DrawArc(pen, 10, 21, 20, 15, 195, 150);
        };

        Label title = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 35, 60),
            Location = new Point(78, 22),
            Text = "Cashier Login"
        };
        Label subtitle = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(106, 124, 153),
            Location = new Point(79, 48),
            Text = _currentCashier is null
                ? "Enter the cashier for this shift"
                : "Verify active terminal operator or switch shift"
        };
        Button closeButton = new()
        {
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 15F),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(410, 20),
            Size = new Size(28, 28),
            Text = "×",
            TabStop = false
        };
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.Click += (_, _) => Close();

        Panel sessionCard = new()
        {
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            Location = new Point(24, 83),
            Size = new Size(412, 67)
        };
        Panel avatar = new()
        {
            BackColor = sessionCard.BackColor,
            Location = new Point(14, 14),
            Size = new Size(36, 36)
        };
        avatar.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Brush brush = new SolidBrush(avatar.BackColor);
            e.Graphics.FillEllipse(brush, 0, 0, 35, 35);
            using Font font = new("Segoe UI", 10F, FontStyle.Bold);
            using Brush textBrush = new SolidBrush(Color.White);
            string initial = _currentCashier is null ? "?" : _currentCashier[..1].ToUpperInvariant();
            SizeF textSize = e.Graphics.MeasureString(initial, font);
            e.Graphics.DrawString(
                initial,
                font,
                textBrush,
                (36 - textSize.Width) / 2,
                (36 - textSize.Height) / 2);
        };
        Label sessionHeading = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.FromArgb(124, 143, 171),
            Location = new Point(62, 12),
            Text = _currentCashier is null ? "NEW SESSION" : "ACTIVE SESSION"
        };
        Label sessionName = new()
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 35, 60),
            Location = new Point(62, 31),
            Size = new Size(190, 22),
            Text = _currentCashier ?? "No saved cashier"
        };
        Label sessionStatus = new()
        {
            BackColor = Color.FromArgb(237, 253, 247),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.FromArgb(18, 137, 99),
            Location = new Point(286, 19),
            Size = new Size(108, 27),
            Text = _currentCashier is null ? "Ready" : "Signed In",
            TextAlign = ContentAlignment.MiddleCenter
        };
        sessionCard.Controls.AddRange([avatar, sessionHeading, sessionName, sessionStatus]);

        Label switchLabel = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(20, 35, 60),
            Location = new Point(24, 169),
            Text = _currentCashier is null ? "Cashier Name" : "Switch Cashier (optional)"
        };
        _nameInput.Font = new Font("Segoe UI", 10F);
        _nameInput.AutoSize = false;
        _nameInput.Location = new Point(24, 195);
        _nameInput.Size = new Size(412, 42);
        _nameInput.BorderStyle = BorderStyle.FixedSingle;
        _nameInput.PlaceholderText = _currentCashier is null
            ? "Enter cashier name..."
            : "Enter new cashier name to change...";

        Label hint = new()
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(106, 124, 153),
            Location = new Point(24, 242),
            Size = new Size(412, 22),
            Text = _currentCashier is null
                ? "Enter a name to start your session."
                : $"Leave blank to continue your session as {_currentCashier}."
        };
        Label errorLabel = new()
        {
            AutoEllipsis = true,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(160, 32, 32),
            Location = new Point(24, 264),
            Size = new Size(412, 20),
            Visible = false
        };

        Panel footer = new()
        {
            BackColor = Color.FromArgb(248, 250, 252),
            Location = new Point(0, 292),
            Size = new Size(458, 76)
        };
        Panel divider = new()
        {
            BackColor = Color.FromArgb(231, 236, 244),
            Dock = DockStyle.Top,
            Height = 1
        };
        footer.Controls.Add(divider);

        Button cancelButton = new()
        {
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(43, 58, 82),
            Location = new Point(24, 17),
            Size = new Size(86, 40),
            Text = "Cancel"
        };
        cancelButton.FlatAppearance.BorderSize = 0;

        _useNewButton.FlatStyle = FlatStyle.Flat;
        _useNewButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _useNewButton.Location = new Point(120, 17);
        _useNewButton.Size = new Size(100, 40);
        _useNewButton.Text = _currentCashier is null ? "Continue" : "Use New";
        _useNewButton.Enabled = _currentCashier is null;
        _useNewButton.Click += (_, _) =>
        {
            if (!TrySelectEnteredCashier(errorLabel))
            {
                return;
            }

            CompleteSelection();
        };
        if (_currentCashier is null)
        {
            _useNewButton.BackColor = Color.FromArgb(79, 70, 229);
            _useNewButton.ForeColor = Color.White;
            _useNewButton.Location = new Point(330, 17);
            _useNewButton.Size = new Size(106, 40);
        }
        else
        {
            _useNewButton.BackColor = Color.White;
            _useNewButton.ForeColor = Color.FromArgb(79, 70, 229);
            _useNewButton.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 241);
            _useNewButton.FlatAppearance.BorderSize = 1;
        }

        Button continueButton = new()
        {
            AutoEllipsis = true,
            BackColor = Color.FromArgb(79, 70, 229),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(230, 17),
            Size = new Size(206, 40),
            Text = _currentCashier is null ? "" : $"Continue as {_currentCashier}",
            Visible = _currentCashier is not null
        };
        continueButton.FlatAppearance.BorderSize = 0;
        continueButton.Click += (_, _) =>
        {
            _selectedCashier = _currentCashier;
            CompleteSelection();
        };

        footer.Controls.AddRange([cancelButton, _useNewButton, continueButton]);
        surface.Controls.AddRange([
            icon, title, subtitle, closeButton, sessionCard,
            switchLabel, _nameInput, hint, errorLabel, footer
        ]);

        AcceptButton = _currentCashier is null ? _useNewButton : continueButton;
        CancelButton = cancelButton;
        _nameInput.TextChanged += (_, _) =>
        {
            if (_currentCashier is not null)
            {
                _useNewButton.Enabled = !string.IsNullOrWhiteSpace(_nameInput.Text);
            }

            errorLabel.Visible = false;
        };
        Shown += (_, _) => _nameInput.Focus();
    }

    internal string? CashierName => _selectedCashier;

    private bool TrySelectEnteredCashier(Label errorLabel)
    {
        if (string.IsNullOrWhiteSpace(_nameInput.Text))
        {
            errorLabel.Text = "Enter a cashier name to continue.";
            errorLabel.Visible = true;
            return false;
        }

        _selectedCashier = _nameInput.Text.Trim();
        return true;
    }

    private void CompleteSelection()
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    internal static string? Prompt(string? currentCashier = null, IWin32Window? owner = null)
    {
        using CashierDialog dialog = new(currentCashier);
        return dialog.ShowDialog(owner) == DialogResult.OK
            ? dialog.CashierName
            : null;
    }
}
