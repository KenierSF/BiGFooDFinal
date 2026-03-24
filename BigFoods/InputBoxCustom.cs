using System;
using System.Windows.Forms;

namespace BigFoods
{
    public static class InputBoxCustom
    {
        public static DialogResult Show(string titulo, string mensaje, ref string valor)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = titulo,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label lblTexto = new Label() { Left = 20, Top = 20, Text = mensaje, Width = 340 };
            TextBox txtEntrada = new TextBox() { Left = 20, Top = 50, Width = 340, Text = valor };
            Button btnOk = new Button() { Text = "Aceptar", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button btnCancel = new Button() { Text = "Cancelar", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(lblTexto);
            prompt.Controls.Add(txtEntrada);
            prompt.Controls.Add(btnOk);
            prompt.Controls.Add(btnCancel);
            prompt.AcceptButton = btnOk;
            prompt.CancelButton = btnCancel;

            DialogResult result = prompt.ShowDialog();
            if (result == DialogResult.OK)
            {
                valor = txtEntrada.Text;
            }

            return result;
        }
    }
}
