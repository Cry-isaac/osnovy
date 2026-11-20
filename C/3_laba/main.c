#include <stdio.h>
#include <string.h>
#include <windows.h>

void remove_char_std(char *str, char to_remove)
{
    char *ptr;

    while ((ptr = strchr(str, to_remove)) != NULL)
    {
        memmove(ptr, ptr + 1, strlen(ptr + 1) + 1);
    }
}

int charInt(char list[])
{
    int result = 0;

    for (int i = 0; list[i] != '\0'; i++)
    {
        int current_digit = list[i] - '0';
        result = result * 10 + current_digit;
    }

    return result;
}

void workFile(FILE *f, FILE *out)
{

    char listNumbers[] = "0123456789";
    char line[1024];
    int num = 0, i = 0, tally = 0;

    while (fgets(line, sizeof line, f) != NULL)
    {
        line[strcspn(line, "\r\n")] = '\0';
        size_t length = strlen(line);

        for (i; i < length; i++)
        {
            char current_char = line[i];

            if (strchr(listNumbers, current_char) != NULL)
            {
                remove_char_std(listNumbers, current_char);
            }
        }

        if (strlen(listNumbers) == 0)
        {
            tally = -1;
        }
        else
        {
            tally = charInt(listNumbers);
        }

        fprintf(out, "Полученное число: %d\n", tally);
        fflush(out);
        i = 0;
        strcpy(listNumbers, "0123456789");
    }
}

int main()
{
    SetConsoleOutputCP(CP_UTF8);

    FILE *f = fopen("text.txt", "rb");
    if (f == NULL)
    {
        perror("fopen");
        return 1;
    }

    FILE *out = fopen("result.txt", "w");
    if (out == NULL)
    {
        perror("fopen result.txt");
        fclose(f);
        return 1;
    }

    workFile(f, out);

    fclose(f);
    fclose(out);

    return 0;
}