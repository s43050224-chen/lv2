namespace WordQuiz
{
    public partial class Form1 : Form
    {
        int score = 0; //變數設為0，從0開始算
        // 宣告中文單字陣列
        string[] chineseWords = { "貓", "狗", "猴子", "太陽", "月亮", "樹", "花", "車子", "蘋果", "香蕉","愛","下雨"};

        // 宣告英文單字陣列
        string[] englishWords = { "cat", "dog", "monkey", "sun", "moon", "tree", "flower", "car", "apple", "banana","love","rain" };

        // 宣告亂數物件，產生隨機的數字
        Random rand = new Random();

        // 宣告一個整數變數，用來記住目前是哪一個索引值
        int currentIndex = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // 用 Random 隨機選一個 0 到 9 之間的索引值
            currentIndex = rand.Next(chineseWords.Length);

            // 將隨機選到的中文單字顯示在 lblQuestion 上
            lblQuestion.Text = chineseWords[currentIndex];

            // 清空輸入框（txtAnswer），讓使用者輸入答案
            txtAnswer.Text = "";
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            // 判斷使用者在輸入框（txtAnswer）輸入的英文，有沒有等於目前題目對應的英文答案
            if (txtAnswer.Text == englishWords[currentIndex])
            {
                // 如果答對了：在 lblResult 顯示
                lblResult.Text = "答對了！";

                // 答對題數加 1
                score = score + 1;

                // lblScore 顯示目前的答對題數
                lblScore.Text = "答對：" + score + " 題";
            }
            else
            {
                // 如果答錯了，在 lblResult 顯示錯誤訊息，然後再顯示正確答案
                lblResult.Text = "答錯了！正確答案是：" + englishWords[currentIndex];
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // 將計分變數重新歸零
            score = 0;

            // lblScore 歸零後的題數
            lblScore.Text = "答對：" + score + " 題";

            // 將題目恢復成預設提示文字
            lblQuestion.Text = "出題";

            // 清空輸入框與對錯結果提示欄
            txtAnswer.Text = "";
            lblResult.Text = "";
        }
    }
}
    
