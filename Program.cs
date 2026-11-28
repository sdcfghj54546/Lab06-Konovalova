// Пример 1
// for (int i = 1; i <= 5; i++)
// {
//     Console.WriteLine(i);
// }

// Пример 2
// int n = 1;

// while (n <= 5)
// {
//     Console.WriteLine(n);
//     n++;
// }


// Пример 3
// int answer;
// do
// {
//     Console.Write("Введите число больше 0: ");
//     answer = Convert.ToInt32(Console.ReadLine());
// }
// while (answer <= 0);


// Пример 4
// for (int i = 1; i <= 10; i++)
// {
//     if (i == 3)
//         continue;

//     if (i == 7)
//         break;

//     Console.WriteLine(i);
// }


// Пример 5
// int sum = 0;

// for (int i = 1; i <= 10; i++)
// {
//     sum += i;
// }

// Console.WriteLine($"Сумма: {sum}");


// Пример 6
// int count = 0;

// for (int i = 1; i <= 20; i++)
// {
//     if (i % 5 == 0)
//     {
//         count++;
//     }
// }

// Console.WriteLine($"Чисел, кратных 5: {count}");


// Пример 7
// int number = Convert.ToInt32(Console.ReadLine());
// int total = 0;

// while (number != 0)
// {
//     total += number;
//     number = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine($"Сумма: {total}");


// Пример 8
// string password;

// do
// {
//     Console.Write("Введите пароль: ");
//     password = Console.ReadLine();
// }
// while (password != "qwerty");

// Console.WriteLine("Доступ разрешён");

// Задание 1.1
// for (int i = 10; i >= 1; i--)
// {
//     Console.WriteLine(i);
// }

// Задание 1.2
// for (int i = 2; i <= 50; i += 2)
// {
//     Console.WriteLine(i);
// }

// Задание 2
// int sum = 0;
// int count = 0;

// for (int i = 1; i <= 100; i++)
// {
//     if (i % 3 == 0)
//     {
//         sum += i;
//     }

//     if (i % 7 == 0)
//     {
//         count++;
//     }
// }

// Console.WriteLine($"Сумма кратных 3: {sum}");
// Console.WriteLine($"Количество кратных 7: {count}");

// Задание 3
// int positive = 0;
// int negative = 0;

// Console.WriteLine("Введите числа. 0 — остановка.");

// int number = Convert.ToInt32(Console.ReadLine());

// while (number != 0)
// {
//     if (number > 0)
//     {
//         positive++;
//     }
//     else if (number < 0)
//     {
//         negative++;
//     }

//     number = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine($"Положительных: {positive}");
// Console.WriteLine($"Отрицательных: {negative}");

// Задание 4
// string password = "";
// bool success = false;

// for (int i = 1; i <= 3; i++)
// {
//     Console.Write("Введите пароль: ");
//     password = Console.ReadLine();

//     if (password == "qwerty")
//     {
//         Console.WriteLine("Доступ разрешён");
//         success = true;
//         break;
//     }
// }

// if (success == false)
// {
//     Console.WriteLine("Доступ заблокирован");
// }

// // Задание 5
// Console.Write("Введите число от 1 до 9: ");
// int n = Convert.ToInt32(Console.ReadLine());

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine($"{n} x {i} = {n * i}");
// }


// Задание 6
// for (int i = 1; i <= 30; i++)
// {
//     if (i > 20 && i % 10 == 0)
//     {
//         break;
//     }
//     if (i % 3 == 0)
//     {
//         continue;
//     }
//     Console.WriteLine(i);
// }

// Итоговая задача. Угадай число
int secret = 42;
bool guessed = false;
for (int i = 1; i <= 5; i++)
{
    Console.Write("Угадайте число: ");
    int guess = Convert.ToInt32(Console.ReadLine());
    if (guess == secret)
    {
        Console.WriteLine($"Победа! Попыток: {i}");
        guessed = true;
        break;
    }
    else if (guess < secret)
    {
        Console.WriteLine("Больше");
    }
    else
    {
        Console.WriteLine("Меньше");
    }
}
if (guessed == false)
{
    Console.WriteLine($"Вы проиграли, число было {secret}");
}

// Дополнительное задание
// Console.Write("Введите положительное число: ");
// int n = Convert.ToInt32(Console.ReadLine());

// int sum = 0;
// int count = 0;

// while (n > 0)
// {
//     int digit = n % 10;
//     sum += digit;
//     count++;
//     n /= 10;
// }

// Console.WriteLine($"Сумма цифр: {sum}");
// Console.WriteLine($"Количество цифр: {count}");