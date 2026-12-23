using System.Drawing;
using System.Windows.Forms;

namespace LAB12
{
    public class ContactDetailsForm : Form
    {
        public ContactDetailsForm(Contact contact)
        {
            Text = "Подробности о контакте";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(340, 150);

            Label labelName = new Label
            {
                Text = $"Имя: {contact.Name}",
                Location = new Point(20, 24),
                AutoSize = true
            };

            Label labelCity = new Label
            {
                Text = $"Город: {contact.City}",
                Location = new Point(20, 56),
                AutoSize = true
            };

            Label labelPhone = new Label
            {
                Text = $"Телефон: {contact.Phone}",
                Location = new Point(20, 88),
                AutoSize = true
            };

            Controls.AddRange(new Control[] { labelName, labelCity, labelPhone });
        }
    }
}