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
using System.Windows.Shapes;

namespace PR_15.Windows
{
    /// <summary>
    /// Логика взаимодействия для add.xaml
    /// </summary>
    public partial class add : Window
    {

        public Classes.Passport EditPassports;

        public add(Classes.Passport EditPassports)
        {
            InitializeComponent();
            // Если паспорт изменения не равен пустому значению
            // !Если происходит изменение
            if (EditPassports != null)
            {
                NameInput.Text = EditPassports.Name;      
                FirstName.Text = EditPassports.FirstName;
                LastName.Text = EditPassports.LastName;
                Issued.Text = EditPassports.Issued;
                DateOfIssued.Text = EditPassports.DateOfIssued;
                DepartmentCode.Text = EditPassports.DepartmentCode;
                SeriesAndNumber.Text = EditPassports.SeriesAndNumber;
                DateOfBirth.Text = EditPassports.DateOfBirth;
                PlaceOfBirth.Text = EditPassports.PlaceOfBirth;
                // Запоминаем паспорт который изменяем
                this.EditPassports = EditPassports;
                // Изменяем текст на кнопке
                Preview.Source = EditPassports.Photo;
                BthAdd.Content = "Изменить";
            }
        }

        private void ChoosePhoto(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                var image = new System.Windows.Media.Imaging.BitmapImage();
                using (var stream = dialog.OpenFile())
                {
                    image.BeginInit();
                    image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                    image.DecodePixelWidth = 400;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                Preview.Source = image;
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is NotSupportedException ||
                ex is UnauthorizedAccessException || ex is System.IO.FileFormatException)
            {
                MessageBox.Show("Не удалось открыть изображение. Выберите другой файл.");
            }
        }

        private void AddPassport(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameInput.Text) || !Classes.common.CheckRegex.Match("^[а-яА-я]*$", NameInput.Text))
            {

                MessageBox.Show("Не правильно указано имя пользователя");
                return;
            }

            if (string.IsNullOrEmpty(FirstName.Text) || !Classes.common.CheckRegex.Match("^[а-яА-я]*$", FirstName.Text))
            {
                MessageBox.Show("Не правильно указано фамилия пользователя");
                return;
            }

            if (string.IsNullOrEmpty(LastName.Text) || !Classes.common.CheckRegex.Match("^[а-яА-я]*$", LastName.Text))
            {

                MessageBox.Show("Не правильно указано отчество пользователя");
                return;
            }
            if (!Classes.common.CheckRegex.Match(@"^(?=.*[А-Яа-яЁё])[А-Яа-яЁё0-9 .№,()«»""/-]+$", Issued.Text))
            {
                MessageBox.Show("Укажите, кем выдан паспорт.");
                return;
            }

            DateTime issued;
            DateTime birth;
            if (!DateTime.TryParseExact(DateOfIssued.Text, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out issued) || issued > DateTime.Today)
            {
                MessageBox.Show("Введите дату выдачи в формате ДД.ММ.ГГГГ не позднее сегодняшнего дня.");
                return;
            }

            if (!Classes.common.CheckRegex.Match(@"^[0-9]{3}-[0-9]{3}$", DepartmentCode.Text))
            {
                MessageBox.Show("Код подразделения должен быть в формате 123-456.");
                return;
            }

            if (!Classes.common.CheckRegex.Match(@"^[0-9]{2} ?[0-9]{2} ?[0-9]{6}$", SeriesAndNumber.Text))
            {
                MessageBox.Show("Введите 4 цифры серии и 6 цифр номера, например 1234 567890.");
                return;
            }

            if (!DateTime.TryParseExact(DateOfBirth.Text, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out birth) || birth > issued)
            {
                MessageBox.Show("Введите дату рождения в формате ДД.ММ.ГГГГ не позднее даты выдачи.");
                return;
            }

            if (!Classes.common.CheckRegex.Match(@"^(?=.*[А-Яа-яЁё])[А-Яа-яЁё0-9 .,()/-]+$", PlaceOfBirth.Text))
            {
                MessageBox.Show("Укажите место рождения русскими буквами.");
                return;
            }

            // Если паспорт не редактируется, а создаётся новый
            if (EditPassports == null)
            {
                // Создаём новый объект класса
                EditPassports = new Classes.Passport();
                // Добавляем объект класса в список находящийся на главном окне
                MainWindow.init.Passports.Add(EditPassports);
            }
            // В созданный или редактируемый объект вносим наименование
            EditPassports.Photo = Preview.Source;
            EditPassports.Name = NameInput.Text;
            // В созданный или редактируемый объект вносим фамилию
            EditPassports.FirstName = FirstName.Text;
            // В созданный или редактируемый объект вносим отчество
            EditPassports.LastName = LastName.Text;
            EditPassports.Issued = Issued.Text;
            EditPassports.DateOfIssued = DateOfIssued.Text;
            EditPassports.DepartmentCode = DepartmentCode.Text;
            EditPassports.SeriesAndNumber = SeriesAndNumber.Text;
            EditPassports.DateOfBirth = DateOfBirth.Text;
            EditPassports.PlaceOfBirth = PlaceOfBirth.Text;
            // Вызываем метод загрузки паспортов в интерфейс программы
            MainWindow.init.LoadPassport();
            // Закрываем окно
            this.Close();

        }
    }
}
