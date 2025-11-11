using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFHospital
{
    /// <summary>
    /// Логика взаимодействия для EditPatientPage.xaml
    /// </summary>
    public partial class EditPatientPage : Page
    {
        private Patients _currentPatient;


        public EditPatientPage(Patients selectedPatient)
        {
            InitializeComponent();
            _currentPatient = selectedPatient ?? new Patients();
            if (_currentPatient.Patient_id == 0 && _currentPatient.Birthday == default(DateTime))
            {
                _currentPatient.Birthday = DateTime.Today;
            }
            DataContext = _currentPatient;
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentPatient.FIO_last))
                errors.AppendLine("Укажите фамилию");
            if (string.IsNullOrWhiteSpace(_currentPatient.FIO_first))
                errors.AppendLine("Укажите имя");
            if (string.IsNullOrWhiteSpace(_currentPatient.Address))
                errors.AppendLine("Укажите адрес");
            if (_currentPatient.Birthday == default(DateTime))
                errors.AppendLine("Укажите дату рождения");
            if (string.IsNullOrWhiteSpace(_currentPatient.Gender) ||
    (_currentPatient.Gender != "М" && _currentPatient.Gender != "Ж"))
                errors.AppendLine("Выберите пол");
            if (string.IsNullOrWhiteSpace(_currentPatient.PolicyNumber))
                errors.AppendLine("Укажите номер полиса ОМС");
            if (!System.Text.RegularExpressions.Regex.IsMatch(_currentPatient.PolicyNumber, @"^\d{9}$"))
                errors.AppendLine("Номер полиса ОМС должен содержать 9 символов");
            if (string.IsNullOrWhiteSpace(_currentPatient.Phone))
                errors.AppendLine("Укажите номер телефона");
            else
            {
                var phone = _currentPatient.Phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^8\d{10}$"))
                    errors.AppendLine("Номер телефона должен начинаться с 8 и содержать 11 цифр (например, 80000000000)");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = HospitalBDEntities.GetContext();
                if (_currentPatient.Patient_id == 0)
                    context.Patients.Add(_currentPatient);
                context.SaveChanges();

                MessageBox.Show("Данные сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPatient.Patient_id == 0)
            {
                MessageBox.Show("Нельзя удалить несохранённого пациента");
                return;
            }

            var context = HospitalBDEntities.GetContext();
            var hasHistory = context.Medical_history.Any(mh => mh.Patient_id == _currentPatient.Patient_id);

            if (hasHistory)
            {
                MessageBox.Show("Нельзя удалить пациента: есть записи в истории болезни.");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить пациента?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    context.Patients.Remove(_currentPatient);
                    context.SaveChanges();
                    MessageBox.Show("Пациент удалён");
                    Manager.MainFrame.Navigate(new PatientPage());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}
