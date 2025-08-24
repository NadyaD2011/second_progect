string[] fruits = { "apple", "cherri", "pear", "peach", "plum", "apricot", "nectarine", "mango", "pineapple", "kiwi", "papaya", "banana" };

Console.WriteLine("Добро пожаловать в игру 'Мемори'!\nПостарайся запомнить последовательность слов и повторить её");

Console.Write("Сколько слов вы хотите запомнить (1-12): ");
int col_words = 0;

while (!int.TryParse(Console.ReadLine(), out col_words) || col_words <  1 || col_words > 12 )
{
    Console.Write("Сколько слов вы хотите запомнить (1-12): ");
}

Random random_num = new Random();

for (int i = fruits.Length - 1; i > 0; i--){
    int j = random_num.Next(i + 1);

    string temp = fruits[i];
    fruits[i] = fruits[j];
    fruits[j] = temp;
}

string[] words = new string[col_words];
Array.Copy(fruits, words, col_words);

Console.WriteLine("Скопированные слова: ");

foreach (string word in words)
{
    Console.WriteLine(word);
}

Console.WriteLine("Приготовьтесь! Слова появятся через 3 секунды...");
Thread.Sleep(3000);

foreach (string word in words)
{
    Console.WriteLine(word);
    Thread.Sleep(3000);
}
Console.Clear();

Console.WriteLine("Теперь введите слова в том порядке, в котором они были показаны.");

string[] words_user = new string[col_words];

for (int i = 0; i < col_words; i++){
    Console.Write($"Слово {i+1}: ");
    string word = Console.ReadLine();
    words_user[i] = word;
}

int col_correct_answers = 0;

for (int i = 0; i < col_words; i++){
    if (words_user[i] == words[i]){
        col_correct_answers++;
    }
}

Console.WriteLine($"Вы правильно вспомнили {col_correct_answers} из {col_words}");
Console.WriteLine($"Вас счёт: {col_correct_answers*10} очков");

if (col_correct_answers*10 == col_words*10) {
    Console.WriteLine("Отлично! Вы победили в этой игре!");
}
else {
    Console.WriteLine("Неплохо! Но можно лучше, попробуй еще!");
}