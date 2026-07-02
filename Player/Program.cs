using static System.Console;

namespace Player
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OutputEncoding = System.Text.Encoding.UTF8;

            Player player = new Player();
            Write("Введіть ім'я гравця: ");
            player.Name = ReadLine();
            Write("Введіть к-сть очок: ");
            player.Score = int.Parse(ReadLine() ?? "0");
            Write("Гравець: {0} \nРівень: {1} \nОчки: {2}", player.Name, player.Level, player.Score);
        }
    }
}
