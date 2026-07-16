namespace Exam_Task_1;

class Program
{
    static void Main(string[] args)
    {
        // Список всих слів та перекладів
        List<TypeOfTranslation> dictionaries =
            new List<TypeOfTranslation>();
        
        // Тип перекладу
        TypeOfTranslation englishUkrainian =
            new TypeOfTranslation("Англо-український");
        
        // Тестові переклади
        WordEntry word1 = new WordEntry("hello");
        word1.Translations.Add("Привіт");
        word1.Translations.Add("Вітаю");
        word1.Translations.Add("Добрий день");

        WordEntry word2 = new WordEntry("cat");
        word2.Translations.Add("Кіт");
        word2.Translations.Add("Кішка");

        WordEntry word3 = new WordEntry("dog");
        word3.Translations.Add("Собака");
        word3.Translations.Add("Пес");

        WordEntry word4 = new WordEntry("computer");
        word4.Translations.Add("Комп'ютер");
        word4.Translations.Add("ЕОМ");
        word4.Translations.Add("Обчислювальна машина");

        WordEntry word5 = new WordEntry("phone");
        word5.Translations.Add("Телефон");
        word5.Translations.Add("Мобільний телефон");
        word5.Translations.Add("Смартфон");

        englishUkrainian.Words.Add(word1);
        englishUkrainian.Words.Add(word2);
        englishUkrainian.Words.Add(word3);
        englishUkrainian.Words.Add(word4);
        englishUkrainian.Words.Add(word5);
        
        dictionaries.Add(englishUkrainian);
        
        AdminMenu adminMenu = new AdminMenu();

        
        bool work = true;
        while (work)
        {
            Console.Clear();

            Console.WriteLine("=========================================");
            Console.WriteLine("            СЛОВНИК ПЕРЕКЛАДІВ"           );
            Console.WriteLine("=========================================");
            Console.WriteLine("1. Створити словник");
            Console.WriteLine("2. Відкрити словник");
            Console.WriteLine("3. Показати всі словники");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("=========================================");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    TypeOfTranslation? newDictionary =
                        adminMenu.CreateDictionary();

                    if (newDictionary != null)
                    {
                        dictionaries.Add(newDictionary);
                        adminMenu.Menu_2(newDictionary);
                    }
                    break;

                case "2":
                    adminMenu.OpenDictionary(dictionaries);
                    break;
                case "3":
                    adminMenu.ShowDictionaries(dictionaries);
                    PovtorMenu();
                    break;

                case "0":
                    work = false;
                    Console.WriteLine("Програму завершено.");
                    break;

                default:
                    Console.WriteLine("Неправильний пункт меню.");
                    PovtorMenu();
                    break;
            }
        }
    }

    static void PovtorMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу...");
        Console.ReadKey();
    }
    }

class WordEntry //Клас слова для перекладу
{
    public string Word { get; set; }
    public List<string> Translations { get; set; }
    public WordEntry(string word)
    {
        Word = word;
        Translations = new List<string>();
    }
}

class TypeOfTranslation //Клас типу словника
{
    public string Type { get; set; }
    public List<WordEntry> Words { get; set; }

    public TypeOfTranslation(string type)
    {
        Type = type;
        Words = new List<WordEntry>();
    }
}

class AdminMenu //Адмін панель з усіма методами
{
    public TypeOfTranslation? CreateDictionary() // Меню створення ловника
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("         СТВОРЕННЯ СЛОВНИКА");
        Console.WriteLine("=========================================");
        Console.WriteLine("1. Англо-український");
        Console.WriteLine("2. Українсько-англійський");
        Console.WriteLine("3. Німецько-український");
        Console.WriteLine("4. Українсько-німецький");
        Console.WriteLine("5. Французько-український");
        Console.WriteLine("6. Власний тип");
        Console.WriteLine("0. Назад");
        Console.WriteLine("-----------------------------------------");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine() ?? "";
        string type = "";

        switch (choice)
        {
            case "1":
                type = "Англо-український";
                break;

            case "2":
                type = "Українсько-англійський";
                break;

            case "3":
                type = "Німецько-український";
                break;

            case "4":
                type = "Українсько-німецький";
                break;

            case "5":
                type = "Французько-український";
                break;

            case "6":
                Console.Write("Введіть тип словника: ");
                type = Console.ReadLine() ?? "";
                break;

            case "0":
                return null;

            default:
                Console.WriteLine("Невірний вибір!");
                return null;
        }

        if (string.IsNullOrWhiteSpace(type))
        {
            Console.WriteLine("Тип словника не може бути порожнім.");
            return null;
        }

        return new TypeOfTranslation(type);
    }
    public void ShowDictionaries(List<TypeOfTranslation> dictionaries) // Метод перегляду всих перекладів
    {
        Console.Clear();
        Console.WriteLine("=========================================");
        Console.WriteLine("           СПИСОК СЛОВНИКІВ");
        Console.WriteLine("=========================================");

        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Словників ще немає.");
            return;
        }

        for (int i = 0; i < dictionaries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {dictionaries[i].Type}");
            Console.WriteLine($"   Кількість слів: {dictionaries[i].Words.Count}");
            Console.WriteLine("-----------------------------------------");
        }
    }
    public void OpenDictionary(List<TypeOfTranslation> dictionaries) //Метод з можливістю обрати створенні словники
    {
        Console.Clear();
        Console.WriteLine("=========================================");
        Console.WriteLine("         ВІДКРИТИ СЛОВНИК");
        Console.WriteLine("=========================================");

        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Словників ще немає.");
            return;
        }

        for (int i = 0; i < dictionaries.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {dictionaries[i].Type}");
        }

        Console.WriteLine("0. Назад");
        Console.WriteLine("-----------------------------------------");
        Console.Write("Оберіть словник: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Неправильне введення.");
            return;
        }

        if (choice == 0)
        {
            return;
        }

        if (choice < 1 || choice > dictionaries.Count)
        {
            Console.WriteLine("Такого словника не існує.");
            return;
        }

        TypeOfTranslation selectedDictionary = dictionaries[choice - 1];

        Menu_2(selectedDictionary);
    }
    public void Menu_2(TypeOfTranslation dictionary) // Головне меню словника
{
    bool work = true;

    while (work)
    {
        Console.Clear();

        Console.WriteLine("========================================");
        Console.WriteLine("            МЕНЮ СЛОВНИКА");
        Console.WriteLine("========================================");
        Console.WriteLine($"Тип словника: {dictionary.Type}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("1. Додати слово");
        Console.WriteLine("2. Показати всі слова");
        Console.WriteLine("3. Знайти слово");
        Console.WriteLine("4. Замінити слово");
        Console.WriteLine("5. Замінити переклад");
        Console.WriteLine("6. Видалити слово");
        Console.WriteLine("7. Видалити переклад");
        Console.WriteLine("8. Зберегти словник");
        Console.WriteLine("9. Експортувати слово");
        Console.WriteLine("0. Назад");
        Console.WriteLine("========================================");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                AddWords(dictionary);
                PovtorMenu();
                break;

            case "2":
                AllTranslation(dictionary);
                PovtorMenu();
                break;

            case "3":
                Search(dictionary);
                PovtorMenu();
                break;
            case "4":
                ReplaceWord(dictionary);
                PovtorMenu();
                break;

            case "5":
                ReplaceTranslation(dictionary);
                PovtorMenu();
                break;

            case "6":
                DeleteWord(dictionary);
                PovtorMenu();
                break;
            
            case "7":
                DeleteTranslation(dictionary);
                PovtorMenu();
                break;
            
            case "8":
                Save(dictionary);
                PovtorMenu();
                break;
            
            case "9":
                Export(dictionary);
                PovtorMenu();
                break;
            
            case "0":
                work = false;
                break;

            default:
                Console.WriteLine("Неправильний пункт меню.");
                PovtorMenu();
                break;
        }
    }
}

private void PovtorMenu() // Метод для повторного повернення назад
{
    Console.WriteLine();
    Console.WriteLine("Натисніть будь-яку клавішу...");
    Console.ReadKey();
}
    public void AddWords(TypeOfTranslation dictionary) // Метод додавання слова з кількістю перекладів та самими перекладами
    {
        Console.Clear();
        Console.WriteLine("========== ДОДАВАННЯ СЛОВА ==========");

        Console.Write("Введіть слово: ");
        string word = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(word))
        {
            Console.WriteLine("Слово не може бути порожнім.");
            return;
        }

        WordEntry newWord = new WordEntry(word);

        Console.Write("Скільки перекладів додати: ");

        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Потрібно ввести додатне число.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            Console.Write($"Введіть переклад №{i + 1}: ");
            string translation = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(translation))
            {
                newWord.Translations.Add(translation);
            }
        }

        dictionary.Words.Add(newWord);

        Console.WriteLine("Слово та переклади успішно додано.");
    }
    public void AllTranslation(TypeOfTranslation dictionary) // Метод який виводить список всих слів та їх переклади
    {
        Console.Clear();

        Console.WriteLine("==============================================");
        Console.WriteLine("              СПИСОК УСІХ СЛІВ");
        Console.WriteLine("==============================================");

        if (dictionary.Words.Count == 0)
        {
            Console.WriteLine("Словник порожній.");
            return;
        }

        int number = 1;

        foreach (WordEntry word in dictionary.Words)
        {
            Console.WriteLine($"{number}. Слово: {word.Word}");
            Console.WriteLine("   Переклади:");

            for (int i = 0; i < word.Translations.Count; i++)
            {
                Console.WriteLine($"   {i + 1}) {word.Translations[i]}");
            }

            Console.WriteLine("----------------------------------------------");

            number++;
        }
    }
    public void Search(TypeOfTranslation dictionary) // Метод який шукає слово та його переклади
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("              ПОШУК СЛОВА");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово: ");
        string searchWord = Console.ReadLine();

        WordEntry FindWorld = dictionary.Words.FirstOrDefault(w => w.Word == searchWord);

        if (FindWorld == null)
        {
            Console.WriteLine();
            Console.WriteLine($"Слово '{searchWord}' не знайдене!");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Слово: {FindWorld.Word}");
        Console.WriteLine("Переклади:");

        foreach (string translation in FindWorld.Translations)
        {
            Console.WriteLine($"➜ {translation}");
        }
    }
    public void ReplaceTranslation(TypeOfTranslation dictionary) // Метод замінює один конкретний переклад у вибраному слові.
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("          ЗАМІНА ПЕРЕКЛАДУ");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово: ");
        string word = Console.ReadLine() ?? "";

        WordEntry? entry = dictionary.Words.FirstOrDefault(
            w => w.Word.Equals(word, StringComparison.OrdinalIgnoreCase));

        if (entry == null)
        {
            Console.WriteLine("Слово не знайдено.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Переклади:");

        for (int i = 0; i < entry.Translations.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {entry.Translations[i]}");
        }

        Console.WriteLine();
        Console.Write("Оберіть номер перекладу: ");

        if (!int.TryParse(Console.ReadLine(), out int index))
        {
            Console.WriteLine("Неправильне введення.");
            return;
        }

        index--;

        if (index < 0 || index >= entry.Translations.Count)
        {
            Console.WriteLine("Такого перекладу не існує.");
            return;
        }

        Console.Write("Введіть новий переклад: ");
        string newTranslation = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(newTranslation))
        {
            Console.WriteLine("Переклад не може бути порожнім.");
            return;
        }

        entry.Translations[index] = newTranslation;

        Console.WriteLine("Переклад успішно змінено.");
    }
    public void DeleteWord(TypeOfTranslation dictionary) // Метод для видалення слова з перекладамит
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("            ВИДАЛЕННЯ СЛОВА");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово для видалення: ");
        string word = Console.ReadLine() ?? "";

        WordEntry entry = dictionary.Words.FirstOrDefault(w => w.Word == word);

        if (entry == null)
        {
            Console.WriteLine("Слово не знайдено.");
            return;
        }

        dictionary.Words.Remove(entry);

        Console.WriteLine();
        Console.WriteLine($"Слово \"{word}\" успішно видалено.");
    }
    public void ReplaceWord(TypeOfTranslation dictionary) // Метод який змінює слово а переклади залишаються
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("             ЗАМІНА СЛОВА");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово для заміни: ");
        string Word = Console.ReadLine() ?? "";

        WordEntry? entry = dictionary.Words.FirstOrDefault(w => w.Word == Word);

        if (entry == null)
        {
            Console.WriteLine("Слово не знайдено.");
            return;
        }

        Console.Write("Введіть нове слово: ");
        string newWord = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(newWord))
        {
            Console.WriteLine("Нове слово не може бути порожнім.");
            return;
        }
        WordEntry? checkWord = dictionary.Words.FirstOrDefault(w => w.Word == newWord);

        if (checkWord != null)
        {
            Console.WriteLine("Таке слово вже існує.");
            return;
        }

        entry.Word = newWord;

        Console.WriteLine();
        Console.WriteLine("Слово успішно замінено.");
    }
    public void DeleteTranslation(TypeOfTranslation dictionary) // Метод який видаляє один переклад але не останній
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("         ВИДАЛЕННЯ ПЕРЕКЛАДУ");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово: ");
        string word = Console.ReadLine() ?? "";

        WordEntry? entry = dictionary.Words.FirstOrDefault(w => w.Word == word);

        if (entry == null)
        {
            Console.WriteLine("Слово не знайдено.");
            return;
        }

        if (entry.Translations.Count == 1)
        {
            Console.WriteLine("Неможливо видалити останній переклад.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Переклади:");

        for (int i = 0; i < entry.Translations.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {entry.Translations[i]}");
        }

        Console.WriteLine();
        Console.Write("Оберіть номер перекладу для видалення: ");

        if (!int.TryParse(Console.ReadLine(), out int index))
        {
            Console.WriteLine("Неправильне введення.");
            return;
        }

        index--;

        if (index < 0 || index >= entry.Translations.Count)
        {
            Console.WriteLine("Такого перекладу не існує.");
            return;
        }

        entry.Translations.RemoveAt(index);

        Console.WriteLine();
        Console.WriteLine("Переклад успішно видалено.");
    }
    public void Save(TypeOfTranslation dictionary) // Метод збереження в файл
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("         ЗБЕРЕЖЕННЯ СЛОВНИКА");
        Console.WriteLine("=========================================");

        if (dictionary.Words.Count == 0)
        {
            Console.WriteLine("Словник порожній. Немає слів для збереження.");
            return;
        }

        string fileName = dictionary.Type + ".txt";

        using StreamWriter writer = new StreamWriter(fileName);

        writer.WriteLine($"Тип словника: {dictionary.Type}");
        writer.WriteLine("-----------------------------------------");

        foreach (WordEntry word in dictionary.Words)
        {
            writer.WriteLine($"Слово: {word.Word}");
            writer.WriteLine("Переклади:");

            for (int i = 0; i < word.Translations.Count; i++)
            {
                writer.WriteLine($"{i + 1}. {word.Translations[i]}");
            }

            writer.WriteLine("-----------------------------------------");
        }

        Console.WriteLine($"Словник успішно збережено у файл: {fileName}");
    }
    public void Export(TypeOfTranslation dictionary) // Метод який зберігає одне слово з перекладами
    {
        Console.Clear();

        Console.WriteLine("=========================================");
        Console.WriteLine("          ЕКСПОРТ СЛОВА");
        Console.WriteLine("=========================================");

        Console.Write("Введіть слово: ");
        string word = Console.ReadLine() ?? "";

        WordEntry? entry = dictionary.Words.FirstOrDefault(w => w.Word == word);

        if (entry == null)
        {
            Console.WriteLine("Слово не знайдено.");
            return;
        }

        string fileName = entry.Word + "Експорт слова.txt";

        using StreamWriter writer = new StreamWriter(fileName);

        writer.WriteLine($"Слово: {entry.Word}");
        writer.WriteLine("Переклади:");
        writer.WriteLine("--------------------------------");

        foreach (string translation in entry.Translations)
        {
            writer.WriteLine(translation);
        }

        Console.WriteLine();
        Console.WriteLine($"Слово успішно експортовано у файл {fileName}");
    }
}