using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WPFHospital
{
    public partial class PatientPage : Page
    {
        private List<Patients> _allPatients;
        private int _totalPatientsCount;

        public PatientPage()
        {
            InitializeComponent();
            LoadPatients();
            ComboSort.SelectedIndex = 0;
        }

        private void LoadPatients()
        {
            _allPatients = HospitalBDEntities.GetContext().Patients.ToList();
            _totalPatientsCount = _allPatients.Count;
            ApplyFiltersAndSorting();
        }
        private string _selectedGender = null; // может быть "М", "Ж" или null
        private void ApplyFiltersAndSorting()
        {

            var filtered = _allPatients.AsQueryable();

            // Поиск
            string searchText = TBoxSearch.Text.ToLower().Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p =>
            p.FIO_last.ToLower().Contains(searchText) ||
            (p.Phone != null && p.Phone.ToLower().Contains(searchText)) ||
            (p.PolicyNumber != null && p.PolicyNumber.ToLower().Contains(searchText)));

            }
            if (_selectedGender != null)
            {
                filtered = filtered.Where(p => p.Gender == _selectedGender);
            }
            // Сортировка и фильтрация по полу
            switch (ComboSort.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(p => p.FIO_last);
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(p => p.FIO_last);
                    break;
                case 3:
                    filtered = filtered.OrderBy(p => p.Birthday);
                    break;
                case 4:
                    filtered = filtered.OrderByDescending(p => p.Birthday);
                    break;
                case 5:
                    filtered = filtered.Where(p => p.Gender == "М").OrderBy(p => p.FIO_last);
                    break;
                case 6:
                    filtered = filtered.Where(p => p.Gender == "Ж").OrderBy(p => p.FIO_last);
                    break;
            }


            PatientListView.ItemsSource = filtered.ToList();
            var result = filtered.ToList();
            PatientListView.ItemsSource = result;

            TBCount.Text = result.Count.ToString();
            TBAllRecords.Text = $" из {_totalPatientsCount}";
        }
        private void GenderFilter_Changed(object sender, RoutedEventArgs e)
        {
            // Запрещаем выбирать оба пола одновременно
            if (ChkMale.IsChecked == true && ChkFemale.IsChecked == true)
            {
                // Определяем, какой CheckBox только что изменили
                if (sender == ChkMale)
                    ChkFemale.IsChecked = false;
                else
                    ChkMale.IsChecked = false;
            }

            // Устанавливаем выбранное значение
            if (ChkMale.IsChecked == true)
                _selectedGender = "М";
            else if (ChkFemale.IsChecked == true)
                _selectedGender = "Ж";
            else
                _selectedGender = null;

            ApplyFiltersAndSorting();
        }
        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltersAndSorting();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSorting();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new EditPatientPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var patient = (sender as Button).DataContext as Patients;
            Manager.MainFrame.Navigate(new EditPatientPage(patient));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var patient = (sender as Button).DataContext as Patients;
            if (patient == null) return;

            var context = HospitalBDEntities.GetContext();
            bool hasHistory = context.Medical_history.Any(mh => mh.Patient_id == patient.Patient_id);

            if (hasHistory)
            {
                MessageBox.Show("Нельзя удалить пациента: есть записи в истории болезни.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пациента {patient.FIO_last}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    context.Patients.Remove(patient);
                    context.SaveChanges();
                    MessageBox.Show("Пациент удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadPatients(); // Обновить список
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                HospitalBDEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                LoadPatients();
            }
        }
    }
}