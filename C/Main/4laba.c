#include <stdio.h>
#include <math.h>

// int F(int n)
// {
//     if (n < 2)
//     {
//         return 1;
//     }
//     else if (n >= 2 && n % 3 == 0)
//     {
//         return F(n / 3) + 1;
//     }
//     else
//     {
//         return F(n - 2) + 5;
//     }
// }

// int main()
// {
//     int k = 0;
//     for (int n = 1; n < 100001; n++)
//     {
//         if (F(n) == 55)
//         {
//             k++;
//         }
//     }
//     printf("Кол-во значений, равных 55: %d\n", k);

//     // Задача 2
//     int countNe = 0;
//     printf("Введите ваше число: ");
//     int x = 0;
//     scanf("%d", &x);
//     int f = F(x);
//     printf("F = %d", f);
//     while (f > 0)
//     {
//         if (f % 10 % 2 != 0)
//         {
//             countNe++;
//         }
//         f /= 10;
//     }
//     printf("\nКол-во нечетных цифр: %d", countNe);
// }

double rec(int n, double x)
{
    return (double)(n + 1) * x * x / ((double)n * (2 * n + 1));
}

double f(int n, double x)
{
    if (n <= 0)
        return 0.0;

    double num = 2.0 * n * pow(x, 2.0 * n - 1.0);
    double den = 1.0;
    for (int i = 2 * n - 1; i > 1; i -= 2)
        den *= i;

    return num / den;
}

double pr(int n, double x)
{
    double sum = 0.0;
    for (int i = 1; i <= n; i++)
        sum += f(i, x);
    return sum;
}

int main(void)
{
    int n = 0;
    double x = 0.0;

    printf("Введите n: ");
    if (scanf("%d", &n) != 1 || n < 1)
    {
        printf("Ошибка: нужно n >= 1\n");
        return 1;
    }

    printf("Введите x: ");
    if (scanf("%lf", &x) != 1)
    {
        printf("Ошибка ввода x\n");
        return 1;
    }

    double direct = pr(n, x);

    double a = f(1, x);
    double sum = a;
    for (int k = 1; k < n; k++)
    {
        a *= rec(k, x);
        sum += a;
    }

    printf("Сумма          = %.2f\n", direct);
    printf("Рекуррентная   = %.2f\n", sum);
    return 0;
}