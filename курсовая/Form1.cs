using System;
using System.Drawing; //для работы с графигой
using System.IO; //для работы с файлами записываем и достаем информацию
using System.Windows.Forms; //оконное приложение

namespace курсовая
{
    public partial class жизнь : Form //обьевляем класс наследует он у готового класса винды для окна
    {
        // размер игрового поля(начальное)
        private int Rows = 30;
        private int Columns = 30;
        // Массив клеток
        private bool[,] cells = new bool[30, 30]; // у клетки 2 состояния живая или мертвая
        private Random random = new Random(); // для случайно 
        // Таймер игры(чтобы игра переходила к нвому покалени через какое то время) 
        private System.Windows.Forms.Timer gameTimer;
        private int generation = 0;//начальное поколение
        public жизнь()
        {
            InitializeComponent();//для интерфейса
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 300;//таймер и настройка его
            gameTimer.Tick += GameTimer_Tick;//чтобы менялись поколение после 
            gamePanel.MouseClick += gamePanel_MouseClick;//чтобы после нажатия кнопки менядись поколения
        }

        // Отрисовка игрового поля
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;//инструменты дял рисования
            //расчитываем клетку 
            float cellWidth = (float)gamePanel.Width / Columns;//ширину на колличестчво столбцов
            float cellHeight = (float)gamePanel.Height / Rows;//высоту на строки
            for (int row = 0; row < Rows; row++)//перебираем все строчки
            {
                for (int col = 0; col < Columns; col++)// перебираем все столбики
                {
                    //вычесление координат
                    float x = col * cellWidth;
                    float y = row * cellHeight;
                    if (cells[row, col])// тут мы красим в зеленифй если жива 
                    {
                        g.FillRectangle(
                            Brushes.LightGreen,
                            x + 1,
                            y + 1,
                            cellWidth - 2,
                            cellHeight - 2
                        );
                    }
                    //рисуем прямоуголник
                    g.DrawRectangle(
                        Pens.Gray,
                        x,
                        y,
                        cellWidth,
                        cellHeight
                    );
                }
            }
        }

        // Нажатие на клетку мышкой
        private void gamePanel_MouseClick(object? sender, MouseEventArgs e)
        {
            int col = (int)(e.X / ((float)gamePanel.Width / Columns));//коордиаты делим на размер кледки и получаем столбец который нажали
            int row = (int)(e.Y / ((float)gamePanel.Height / Rows));//коорлинаты делим на размер клетки и получаем строчку на котоорую нажали
            //проверка есть ли клетка
            if (row >= 0 && row < Rows &&
                col >= 0 && col < Columns)
            {//если клетка была муртовои стнет живои и наоброт
                cells[row, col] = !cells[row, col];
                gamePanel.Invalidate();
            }
        }

        // Случайное заполнение
        private void btnRandom_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();//останавливаем чтобы автозаполнение не шло одовресменно с изменением поколений
            //перебираем все строчки
            for (int row = 0; row < Rows; row++)
            {//перебираем все столбы
                for (int col = 0; col < Columns; col++)
                {//генерирует случайное число и в зависимости от него оживляет или наоброт умертвляет клетку
                    cells[row, col] = random.Next(2) == 1;
                }
            }
            //сбрасывает счетчик
            generation = 0;
            gamePanel.Invalidate();//перерисовывает панель
        }

        // Один шаг игры
        private void btnStep_Click(object sender, EventArgs e)
        {
            NextGeneration();//вызываем метод которые расчитывает поколение
        }

        // Расчёт следующего поколения(здесь прописываны правли игры)
        private void NextGeneration()
        {
            bool[,] newCells = new bool[Rows, Columns];//расчитаваем нвое кпоколение отдельно от старого
            for (int row = 0; row < Rows; row++)//проходим по строкам
            {
                for (int col = 0; col < Columns; col++)//проходим по столбам
                {
                    int neighbors = CountNeighbors(row, col);//считаем живых соседей
                    //проверка жива ли клетка в старом поколении
                    if (cells[row, col])
                    {//проверке живая кледка отстается живой если 2 или 3 клеьки рядом живые
                        newCells[row, col] =
                            neighbors == 2 || neighbors == 3;
                    }
                    else
                    {//чтобы стать живой должно быть 3 соседа живых
                        newCells[row, col] =
                            neighbors == 3;
                    }
                }
            }

            cells = newCells;//тут хранится расчитанное поколение
            generation++;//счетчик поколений
            gamePanel.Invalidate();//просим перерисовать игровую панель
        }

        // Подсчёт соседей клетки
        private int CountNeighbors(int row, int col)
        {//счетчик соседей
            int count = 0;
            //смещение
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                        continue;//нужно чтобы не считать саму себя как соседа
                    //перебираются все 9 позиций
                    //вычесление номера клетки
                    int newRow = row + i;
                    int newCol = col + j;
                    //проверка что клетка внутри поля
                    if (newRow >= 0 && newRow < Rows &&
                        newCol >= 0 && newCol < Columns)
                    {//жива ли
                        if (cells[newRow, newCol])
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        // Запуск игры
        private void button1_Click(object sender, EventArgs e)
        {
            gameTimer.Start();
        }

        // Остановка игры
        private void button3_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
        }

        // Работа таймера
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            NextGeneration();
        }

        // Очистка поля
        private void btnClear_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();

            cells = new bool[Rows, Columns];
            generation = 0;

            gamePanel.Invalidate();
        }
        // Изменение размера игрового поля
        private void btnApplySize_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();//останавливаем таймер
            Rows = (int)numRows.Value;//очищаем строчки
            Columns = (int)numColumns.Value;//и столбцы

            cells = new bool[Rows, Columns];//новое масив с настроенными размерами

            generation = 0;//обновляем поле

            gamePanel.Invalidate();//ресуем
        }
        // Сохранение игры
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())//окно сохранения
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";//в текстовом

                if (dialog.ShowDialog() == DialogResult.OK)//сохранил ли
                {//сохрняем размер поля и состояние клеток
                    string[] lines = new string[Rows + 1];
                    lines[0] = Rows + " " + Columns;
                    for (int row = 0; row < Rows; row++)
                    {
                        string line = "";
                        for (int col = 0; col < Columns; col++)
                        {
                            line += cells[row, col] ? "1" : "0";//запиывается живая или мертвая
                        }
                        lines[row + 1] = line;//записываем в масси
                    }
                    File.WriteAllLines(dialog.FileName, lines);//в файл
                }
            }
        }

        // Загрузка игры
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())//берем файл
            {
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";//должно быть текстовое

                if (dialog.ShowDialog() == DialogResult.OK)//выбрал ли и потвердил
                {
                    try//всякие проверки
                    {
                        string[] lines = File.ReadAllLines(dialog.FileName);

                        string[] dimensions = lines[0].Split(' ');

                        int savedRows = int.Parse(dimensions[0]);
                        int savedColumns = int.Parse(dimensions[1]);

                        if (savedRows != Rows || savedColumns != Columns ||
                            lines.Length != Rows + 1)
                        {
                            throw new Exception("Размеры поля не совпадают");
                        }

                        bool[,] loadedCells = new bool[Rows, Columns];

                        for (int row = 0; row < Rows; row++)
                        {
                            if (lines[row + 1].Length != Columns)
                            {
                                throw new Exception("Неверный формат файла");
                            }

                            for (int col = 0; col < Columns; col++)
                            {
                                char value = lines[row + 1][col];

                                if (value != '0' && value != '1')
                                {
                                    throw new Exception("В файле есть неверные символы");
                                }

                                loadedCells[row, col] = value == '1';
                            }
                        }

                        gameTimer.Stop();//останавлмваем
                        cells = loadedCells;//заменяем на то что из файла
                        generation = 0;//счетчик сбрасываем
                        gamePanel.Invalidate();//перерисовываем
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки: " + ex.Message);
                    }
                }
            }
        }
        private void жизнь_Load(object sender, EventArgs e)//метод нужен для загрузки
        {
        }
    }
    // Панель с двойной буферизацией для устранения мерцания в начале продумывает поле потом кго генерируеи
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true
            );

            UpdateStyles();
        }
    }
}