
namespace курсовая
{
    partial class жизнь
    {
        private System.ComponentModel.IContainer components = null;//контейнер позволяет управлять некоторыми компонентами и освобождать их ресурсы при закрытии формы
        protected override void Dispose(bool disposing)//метод освобождения ресурсов
        {//освобождение компонентов еслиразрешено освобождение управляемых ресурсов и коллекция компонентов существует
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }
        //метод создания интерфейса
        private void InitializeComponent()
        {//элементы интерфейса
            gamePanel = new DoubleBufferedPanel();
            btnStart = new Button();
            btnStep = new Button();
            btnRandom = new Button();
            btnPause = new Button();
            btnClear = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            numRows = new NumericUpDown();
            numColumns = new NumericUpDown();
            btnApplySize = new Button();
            labelRows = new Label();
            labelColumns = new Label();
            //начальная настройка числовых полей
            ((System.ComponentModel.ISupportInitialize)numRows).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numColumns).BeginInit();
            SuspendLayout();
            // gamePanel
            gamePanel.BackColor = Color.DarkSlateGray;
            gamePanel.Location = new Point(21, 24);
            gamePanel.Margin = new Padding(3, 4, 3, 4);
            gamePanel.Name = "gamePanel";
            gamePanel.Size = new Size(650, 573);
            gamePanel.TabIndex = 0;
            gamePanel.Paint += panel1_Paint;
            // btnStart
            btnStart.Location = new Point(711, 26);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(150, 44);
            btnStart.TabIndex = 1;
            btnStart.Text = "Старт";
            btnStart.Click += button1_Click;
            // btnStep 
            btnStep.Location = new Point(711, 78);
            btnStep.Margin = new Padding(3, 4, 3, 4);
            btnStep.Name = "btnStep";
            btnStep.Size = new Size(150, 44);
            btnStep.TabIndex = 2;
            btnStep.Text = "Следующий шаг";
            btnStep.Click += btnStep_Click;
            // btnRandom
            btnRandom.Location = new Point(711, 130);
            btnRandom.Margin = new Padding(3, 4, 3, 4);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(150, 44);
            btnRandom.TabIndex = 3;
            btnRandom.Text = "Случайно";
            btnRandom.Click += btnRandom_Click;
            // btnPause
            btnPause.Location = new Point(711, 182);
            btnPause.Margin = new Padding(3, 4, 3, 4);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(150, 44);
            btnPause.TabIndex = 4;
            btnPause.Text = "Пауза";
            btnPause.Click += button3_Click;
            // btnClear
            btnClear.Location = new Point(711, 234);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 44);
            btnClear.TabIndex = 5;
            btnClear.Text = "Очистить";
            btnClear.Click += btnClear_Click;
            // btnSave
            btnSave.Location = new Point(711, 286);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 44);
            btnSave.TabIndex = 6;
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click; 
            // btnLoad
            btnLoad.Location = new Point(711, 338);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(150, 44);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Загрузить";
            btnLoad.Click += btnLoad_Click;
            // Настройка количества строк
            labelRows.Text = "Строки:";
            labelRows.Location = new Point(711, 410);
            labelRows.Size = new Size(70, 25);
            numRows.Location = new Point(790, 410);
            numRows.Size = new Size(70, 25);
            numRows.Minimum = 5;
            numRows.Maximum = 100;
            numRows.Value = 30;
            // Настройка количества столбцов
            labelColumns.Text = "Столбцы:";
            labelColumns.Location = new Point(711, 445);
            labelColumns.Size = new Size(70, 25);
            numColumns.Location = new Point(790, 445);
            numColumns.Size = new Size(70, 25);
            numColumns.Minimum = 5;
            numColumns.Maximum = 100;
            numColumns.Value = 30;
            // Кнопка применения размера
            btnApplySize.Location = new Point(711, 485);
            btnApplySize.Size = new Size(150, 44);
            btnApplySize.Text = "Применить размер";
            btnApplySize.Click += btnApplySize_Click;
            ((System.ComponentModel.ISupportInitialize)numRows).EndInit();
            ((System.ComponentModel.ISupportInitialize)numColumns).EndInit();
            //настройка самого окна
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(894, 621);
            //добавление элементов на форму
            Controls.Add(gamePanel);
            Controls.Add(btnStart);
            Controls.Add(btnStep);
            Controls.Add(btnRandom);
            Controls.Add(btnPause);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(numRows);
            Controls.Add(numColumns);
            Controls.Add(btnApplySize);
            Controls.Add(labelRows);
            Controls.Add(labelColumns);
            Margin = new Padding(3, 4, 3, 4);
            Name = "жизнь";
            Text = "Игра Жизнь";
            Load += жизнь_Load;
            ResumeLayout(false);
        }
        //объявление элементов формы
        private DoubleBufferedPanel gamePanel;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStep;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.NumericUpDown numRows;
        private System.Windows.Forms.NumericUpDown numColumns;
        private System.Windows.Forms.Button btnApplySize;
        private System.Windows.Forms.Label labelRows;
        private System.Windows.Forms.Label labelColumns;
    }
}
