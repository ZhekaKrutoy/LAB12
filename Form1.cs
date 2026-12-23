using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Contact> _contacts = new BindingList<Contact>();
        private readonly BindingSource _bindingSource = new BindingSource();
        private readonly DataGridView _gridContacts = new DataGridView();
        private readonly Label _labelStatus = new Label();

        public Form1()
        {
            InitializeComponent();

            Text = "Мои контакты";
            ClientSize = new Size(540, 360);
            StartPosition = FormStartPosition.CenterScreen;

            ConfigureGrid();
            ConfigureControls();
            SeedContacts();
            BindData();
        }

        private void ConfigureGrid()
        {
            _gridContacts.Location = new Point(16, 16);
            _gridContacts.Size = new Size(508, 250);
            _gridContacts.AutoGenerateColumns = false;
            _gridContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridContacts.MultiSelect = false;
            _gridContacts.ReadOnly = true;
            _gridContacts.AllowUserToAddRows = false;
            _gridContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _gridContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Contact.Name),
                HeaderText = "Имя"
            });
            _gridContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Contact.City),
                HeaderText = "Город"
            });
            _gridContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Contact.Phone),
                HeaderText = "Телефон"
            });
        }

        private void ConfigureControls()
        {
            Button buttonAdd = new Button
            {
                Text = "Добавить",
                Location = new Point(16, 282),
                Size = new Size(110, 32)
            };
            buttonAdd.Click += ButtonAdd_Click;

            Button buttonDetails = new Button
            {
                Text = "Подробности",
                Location = new Point(136, 282),
                Size = new Size(110, 32)
            };
            buttonDetails.Click += ButtonDetails_Click;

            Button buttonDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(256, 282),
                Size = new Size(110, 32)
            };
            buttonDelete.Click += ButtonDelete_Click;

            _labelStatus.Text = "Готово";
            _labelStatus.Location = new Point(16, 326);
            _labelStatus.AutoSize = true;

            Controls.AddRange(new Control[]
            {
                _gridContacts,
                buttonAdd,
                buttonDetails,
                buttonDelete,
                _labelStatus
            });
        }

        private void SeedContacts()
        {
            _contacts.Add(new Contact { Name = "Ефрасий", City = "Рим", Phone = "+30 29 111-22-33" });
            _contacts.Add(new Contact { Name = "Иван", City = "Гродно", Phone = "+375 33 444-55-66" });
            _contacts.Add(new Contact { Name = "Мария", City = "Пинск", Phone = "+375 25 777-88-99" });
        }

        private void BindData()
        {
            _bindingSource.DataSource = _contacts;
            _gridContacts.DataSource = _bindingSource;
        }

        private Contact GetSelectedContact()
        {
            return _bindingSource.Current as Contact;
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            using (AddContactForm dialog = new AddContactForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.CreatedContact != null)
                {
                    _contacts.Add(dialog.CreatedContact);
                    _bindingSource.Position = _contacts.Count - 1;
                    _labelStatus.Text = $"Добавлен контакт: {dialog.CreatedContact.Name}";

                    MessageBox.Show(
                        "Контакт успешно добавлен.",
                        "Информация",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    _labelStatus.Text = "Добавление отменено";
                }
            }
        }

        private void ButtonDetails_Click(object sender, EventArgs e)
        {
            Contact selected = GetSelectedContact();
            if (selected == null || _gridContacts.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Выберите контакт в списке для просмотра подробностей.",
                    "Подсказка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ContactDetailsForm detailsForm = new ContactDetailsForm(selected);
            detailsForm.Show();
            _labelStatus.Text = $"Открыты подробности: {selected.Name}";
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            Contact selected = GetSelectedContact();
            if (selected == null || _gridContacts.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Выберите контакт в списке для удаления.",
                    "Подсказка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить контакт «{selected.Name}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string deletedName = selected.Name;
                _contacts.Remove(selected);
                _labelStatus.Text = $"Удалён контакт: {deletedName}";

                MessageBox.Show(
                    "Контакт удалён.",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}