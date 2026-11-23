using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Model;

namespace ConsoleApp1.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string _studentName = string.Empty;
        private string _speciality = string.Empty;
        private string _group = string.Empty;
        private Student? _selectedStudent;
        private int _nextId = 4;

        public ObservableCollection<Student> Students { get; } = new();

        public string StudentName
        {
            get => _studentName;
            set => SetField(ref _studentName, value);
        }

        public string Speciality
        {
            get => _speciality;
            set => SetField(ref _speciality, value);
        }

        public string Group
        {
            get => _group;
            set => SetField(ref _group, value);
        }

        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set => SetField(ref _selectedStudent, value);
        }

        public int TotalStudents => Students.Count;

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(AddStudent);
            DeleteCommand = new RelayCommand(DeleteStudent, CanDeleteStudent);

            Students.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalStudents));

            SeedData();
        }

        private void SeedData()
        {
            Students.Add(new Student { Id = 1, Name = "Иванов Иван Иванович", Speciality = "Информатика", Group = "ПИ-101" });
            Students.Add(new Student { Id = 2, Name = "Петров Петр Петрович", Speciality = "Информатика", Group = "ПИ-101" });
            Students.Add(new Student { Id = 3, Name = "Сидорова Анна Сергеевна", Speciality = "Математика", Group = "М-201" });
        }

        private void AddStudent()
        {
            if (string.IsNullOrWhiteSpace(StudentName))
            {
                MessageBox.Show("ФИО студента не может быть пустым.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Speciality))
            {
                MessageBox.Show("Направление подготовки не может быть пустым.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Group))
            {
                MessageBox.Show("Группа не может быть пустой.", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Students.Add(new Student
            {
                Id = _nextId++,
                Name = StudentName.Trim(),
                Speciality = Speciality.Trim(),
                Group = Group.Trim()
            });

            StudentName = string.Empty;
            Speciality = string.Empty;
            Group = string.Empty;
        }

        private bool CanDeleteStudent() => SelectedStudent != null;

        private void DeleteStudent()
        {
            if (SelectedStudent != null)
            {
                Students.Remove(SelectedStudent);
            }
        }
    }
}
