using System.Diagnostics;

namespace s43050221gojo
{
    public partial class Form1 : Form
    {
        // 宣告變數與亂數產生器（放在所有事件外面）
        Random rnd = new Random();          // 亂數產生器
        bool isWaiting = false;             // 是否正在等待變綠（true = 還在等）
        bool isPlaying = false;             // 遊戲是否正在進行中
        int greenTime = 0;                  // 記錄變成綠色的那一瞬間（毫秒）

        public Form1()
        {
            InitializeComponent();
        }

        // 1. 按下「開始」按鈕（功能 A：顯示準備、隨機等 1～3 秒）
        private void btnStart_Click(object sender, EventArgs e)
        {
            isPlaying = true;                           // 遊戲開始
            isWaiting = true;                           // 進入等待變綠的狀態

            picBox.BackColor = Color.Red;               // 方塊變紅色（代表還不能點）
            lblStatus.Text = "準備⋯（看到綠色再點！）"; // 顯示準備提示

            tmrWait.Interval = rnd.Next(1000, 3001);    // 隨機設定 1000～3000 毫秒（1～3秒）
            tmrWait.Start();                            // 啟動計時器開始倒數
        }

        // 2. 計時器時間到（功能 A：方塊變綠色、開始計時）
        private void tmrWait_Tick(object sender, EventArgs e)
        {
            tmrWait.Stop();                             // 停止計時器（只需觸發一次）
            isWaiting = false;                          // 等待結束，現在可以點擊了

            picBox.BackColor = Color.LimeGreen;         // 方塊變成綠色
            lblStatus.Text = "點我！";                  // 顯示點擊提示

            greenTime = Environment.TickCount;          // 記下變綠瞬間的系統毫秒數
        }

        // 3. 點擊 PictureBox 方塊（功能 B、功能 C、功能 D）
        private void picBox_Click(object sender, EventArgs e)
        {
            // 確認有按「開始」進行遊戲才做判斷
            if (isPlaying == true)
            {
                // 【功能 C】還在等變綠就偷跑點擊
                if (isWaiting == true)
                {
                    tmrWait.Stop();                     // 停止計時器
                    isPlaying = false;                  // 本回合結束
                    isWaiting = false;

                    picBox.BackColor = Color.Gray;      // 方塊變回灰色
                    lblStatus.Text = "太早了！請按開始重新挑戰。";
                }
                // 【功能 B】已經變綠色才點擊（成功！）
                else
                {
                    isPlaying = false;                  // 本回合結束

                    // 計算反應時間（現在時間 - 變綠時間）
                    int reactionTime = Environment.TickCount - greenTime;

                    // 【功能 D】依反應時間給評語
                    string comment = "";
                    if (reactionTime <= 250)
                    {
                        comment = "閃電！";
                    }
                    else if (reactionTime <= 400)
                    {
                        comment = "不錯喔！";
                    }
                    else
                    {
                        comment = "要加油！";
                    }

                    picBox.BackColor = Color.Gray;      // 方塊變回灰色
                    lblStatus.Text = "反應時間：" + reactionTime + " 毫秒（" + comment + "）";
                }
            }
        }
    }
}



