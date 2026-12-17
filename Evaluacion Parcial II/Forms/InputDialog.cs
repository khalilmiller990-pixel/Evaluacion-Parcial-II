namespace Evaluacion_Parcial_II.Forms;

public sealed record SelectOption(int Id, string Label)
{
    public override string ToString() => Label;
}

public sealed record InputField(string Key, string Label, object? Value = null, IReadOnlyList<SelectOption>? Options = null, bool IsDate = false);

public sealed class InputDialog : Form
{
    private readonly Dictionary<string, Control> controls = new();

    public InputDialog(string title, IEnumerable<InputField> fields)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(16);
        Font = new Font("Segoe UI", 9F);

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill, Padding = new Padding(4) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
        foreach (var field in fields)
        {
            var label = new Label { Text = field.Label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 8, 8) };
            Control control;
            if (field.Options is not null)
            {
                var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 285 };
                combo.Items.AddRange(field.Options.Cast<object>().ToArray());
                if (field.Value is int selectedId)
                    combo.SelectedItem = field.Options.FirstOrDefault(option => option.Id == selectedId);
                if (combo.SelectedIndex < 0 && combo.Items.Count > 0) combo.SelectedIndex = 0;
                control = combo;
            }
            else if (field.IsDate)
            {
                control = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = true, Value = field.Value is DateTime date ? date : DateTime.Now, Width = 285 };
            }
            else
            {
                control = new TextBox { Text = Convert.ToString(field.Value, System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty, Width = 285 };
            }
            control.Margin = new Padding(3, 5, 3, 5);
            control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            controls[field.Key] = control;
            layout.Controls.Add(label);
            layout.Controls.Add(control);
        }

        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 12, 0, 0) };
        var save = new Button { Text = "Guardar", DialogResult = DialogResult.OK, AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
        var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons, 0, layout.RowCount);
        layout.SetColumnSpan(buttons, 2);
        AcceptButton = save;
        CancelButton = cancel;
        Controls.Add(layout);
    }

    public string TextValue(string key) => ((TextBox)controls[key]).Text.Trim();
    public int SelectedId(string key) => ((SelectOption)((ComboBox)controls[key]).SelectedItem!).Id;
    public DateTime DateValue(string key) => ((DateTimePicker)controls[key]).Value;

    public static bool TryShow(IWin32Window owner, string title, IEnumerable<InputField> fields, out InputDialog dialog)
    {
        dialog = new InputDialog(title, fields);
        return dialog.ShowDialog(owner) == DialogResult.OK;
    }
}
