using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public class AddContactForm : Form
    {
        private readonly TextBox _textBoxName = new TextBox();
        private readonly TextBox _textBoxCity = new TextBox();
        private readonly TextBox _textBoxPhone = new TextBox();
        private readonly Button _buttonAdd = new Button();
        private readonly Button _buttonCancel = new Button();

        public Contact CreatedContact { get; private set; }

        public AddContactForm()
        {
            Text = "Добавить контакт";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(340, 180);
            MaximizeBox = false;
            MinimizeBox = false;

            Label labelName = new Label { Text = "Имя:", Location = new Point(16, 20), AutoSize = true };
            _textBoxName.Location = new Point(110, 16);
            _textBoxName.Width = 210;

            Label labelCity = new Label { Text = "Город:", Location = new Point(16, 56), AutoSize = true };
            _textBoxCity.Location = new Point(110, 52);
            _textBoxCity.Width = 210;

            Label labelPhone = new Label { Text = "Телефон:", Location = new Point(16, 92), AutoSize = true };
            _textBoxPhone.Location = new Point(110, 88);
            _textBoxPhone.Width = 210;

            _buttonAdd.Text = "Добавить";
            _buttonAdd.Location = new Point(134, 132);
            _buttonAdd.Width = 90;
            _buttonAdd.Click += ButtonAdd_Click;

            _buttonCancel.Text = "Отмена";
            _buttonCancel.Location = new Point(230, 132);
            _buttonCancel.Width = 90;
            _buttonCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[]
            {
                labelName, _textBoxName,
                labelCity, _textBoxCity,
                labelPhone, _textBoxPhone,
                _buttonAdd, _buttonCancel
            });

            AcceptButton = _buttonAdd;
            CancelButton = _buttonCancel;
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            string name = _textBoxName.Text.Trim();
            string city = _textBoxCity.Text.Trim();
            string phone = _textBoxPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Поле «Имя» обязательно для заполнения.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _textBoxName.Focus();
                return;
            }

            CreatedContact = new Contact
            {
                Name = name,
                City = city,
                Phone = phone
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}