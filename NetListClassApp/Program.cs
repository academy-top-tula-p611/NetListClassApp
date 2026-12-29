
List<string> tasks = new List<string>();

while(true)
{
    Console.Clear();

    Console.WriteLine("1. Добавить задачу");
    Console.WriteLine("2. Посмотреть задачи");
    Console.WriteLine("3. Удалить задачу");
    Console.WriteLine("4. Выход");
    
    Console.Write("Введите номер действия: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("Введите новую задачу: ");
            string task = Console.ReadLine();
            tasks.Add(task);
            Console.WriteLine("Задача успешно добавлена");
            break;
        case 2:
            Console.WriteLine("Список задач");
            if(tasks.Count == 0)
                Console.WriteLine("\tСписок пуст");
            else
                for(int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"\t{i + 1}. {tasks[i]}");

            break;
        case 3:
            Console.WriteLine("Список задач");
            if (tasks.Count == 0)
            {
                Console.WriteLine("\tСписок пуст");
                break;
            }
            else
                for (int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"\t{i + 1}. {tasks[i]}");
            
            Console.Write("Введите номер задачи для удаления: ");
            int index = Convert.ToInt32(Console.ReadLine()) - 1;

            if(index < 0 || index >= tasks.Count)
                Console.WriteLine("Неверный номер задачи");
            else
            {
                tasks.RemoveAt(index);
                Console.WriteLine("Задача удалена");
            }
            break;
        case 4:
            Console.WriteLine("Программа завершена");
            return;
        default:
            break;
    }

    Console.WriteLine("Для продолжения нажмите любую клавишу");
    Console.ReadKey();
}