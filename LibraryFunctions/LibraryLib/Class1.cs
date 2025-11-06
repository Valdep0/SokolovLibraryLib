namespace LibraryLib
{
    public class LibraryFunctions
    {
        // Данные библиотеки
        private string libraryName = "Городская библиотека г. Чита";
        private string chiefLibrarian = "Иванова Мария Петровна";
        private List<string> staff = new List<string>
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };
        // 1. Возвращает ФИО главного библиотекаря
        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }
        // 2. Возвращает название библиотеки
        public string GetLibraryName()
        {
            return libraryName;
        }
        // 3. Изменяет ФИО главного библиотекаря (только если есть в списке сотрудников)
        public bool SetChiefLibrarian(string fullName)
        {
            if (staff.Contains(fullName))
            {
                chiefLibrarian = fullName;
                return true; // Успешно изменено
            }
            return false; // Сотрудник не найден
        }

        // 4. Формирует код книги вида CAT_number
        public string GenerateBookCode(string category, int number)
        {
            return $"{category}_{number}";
        }
        // 5. Возвращает список сотрудников библиотеки
        public List<string> GetStaff()
        {
            return staff;
        }
        // 6. Добавляет нового сотрудника в список
        public void AddStaff(string employee)
        {
            staff.Add(employee);
        }
    }
}
