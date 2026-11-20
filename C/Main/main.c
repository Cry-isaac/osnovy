#include <stdio.h>
#include <stdlib.h>
#include <time.h>
#include <locale.h>
#include <windows.h>

void fill_from_keyboard(int a[], int n)
{
    int i;
    for (i = 0; i < n; i++)
    {
        printf("a[%d] = ", i);
        scanf("%d", &a[i]);
    }
}

void fill_random(int a[], int n)
{
    int i;
    for (i = 0; i < n; i++)
    {
        a[i] = rand() % 201 - 100;
    }
}

void print_array(int a[], int n)
{
    int i;
    for (i = 0; i < n; i++)
    {
        printf("%d ", a[i]);
    }
    printf("\n");
}

int min_positive_not_multiple(int a[], int n, int k, int *min)
{
    int i;
    int found = 0;

    for (i = 0; i < n; i++)
    {
        if (a[i] > 0 && a[i] % k != 0)
        {
            if (found == 0 || a[i] < *min)
            {
                *min = a[i];
                found = 1;
            }
        }
    }

    return found;
}

int first_negative_odd(int a[], int n)
{
    int i = 0;
    while (i < n)
    {
        if (a[i] < 0 && a[i] % 2 != 0)
        {
            return i;
        }
        i++;
    }
    return -1;
}

int main()
{
    SetConsoleCP(65001);
    SetConsoleOutputCP(65001);

    int mode, n, k, min, index;
    int *arr1, *arr2;

    srand(time(NULL));

    printf("Как заполнить массивы?\n");
    printf("1 - с клавиатуры (маленький размер)\n");
    printf("2 - случайными числами (большой размер)\n");
    printf("Ваш выбор: ");
    scanf("%d", &mode);

    printf("Введите размер массивов: ");
    scanf("%d", &n);

    if (n <= 0)
    {
        printf("Ошибка: размер должен быть больше 0.\n");
        return 1;
    }

    arr1 = (int *)malloc(n * sizeof(int));
    arr2 = (int *)malloc(n * sizeof(int));

    if (arr1 == NULL || arr2 == NULL)
    {
        printf("Ошибка: не хватает памяти.\n");
        return 1;
    }

    if (mode == 1)
    {
        printf("Заполните массив для задания 1:\n");
        fill_from_keyboard(arr1, n);
        printf("Заполните массив для задания 2:\n");
        fill_from_keyboard(arr2, n);
    }
    else
    {
        fill_random(arr1, n);
        fill_random(arr2, n);
    }

    // ---------- Задание 1 ----------
    printf("\n--- Задание 1 ---\n");
    if (n <= 20)
    {
        printf("Массив: ");
        print_array(arr1, n);
    }

    printf("Введите число k (не 0): ");
    scanf("%d", &k);

    if (k == 0)
    {
        printf("Ошибка: на 0 делить нельзя.\n");
    }
    else
    {
        if (min_positive_not_multiple(arr1, n, k, &min) == 1)
        {
            printf("Минимальный положительный элемент, некратный %d: %d\n", k, min);
        }
        else
        {
            printf("Положительных элементов, некратных %d, в массиве нет.\n", k);
        }
    }

    // ---------- Задание 2 ----------
    printf("\n--- Задание 2 ---\n");
    if (n <= 20)
    {
        printf("Массив: ");
        print_array(arr2, n);
    }

    index = first_negative_odd(arr2, n);

    if (index == -1)
    {
        printf("Отрицательных нечётных элементов в массиве нет.\n");
    }
    else
    {
        printf("Индекс первого отрицательного нечётного элемента: %d\n", index);
        printf("Сам элемент: %d\n", arr2[index]);
    }

    free(arr1);
    free(arr2);

    return 0;
}