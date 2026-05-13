using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace BinGo
{
    public partial class LeaderboardPage : ContentPage
    {
        public LeaderboardPage()
        {
            InitializeComponent();
            LoadLeaderboard("School"); // 默认加载学校榜
        }

        private void OnSchoolButtonClicked(object sender, EventArgs e)
        {
            LoadLeaderboard("School");
        }

        private void OnClassButtonClicked(object sender, EventArgs e)
        {
            LoadLeaderboard("Class");
        }

        private void OnDormButtonClicked(object sender, EventArgs e)
        {
            LoadLeaderboard("Dorm");
        }

        private void LoadLeaderboard(string mode)
        {
            List<LeaderboardItem> items = new List<LeaderboardItem>();
            int myRank = 0;
            int myPoints = 0;

            if (mode == "School")
            {
                // 学校榜
                items.Add(new LeaderboardItem { Name = "Alice", Score = 1520, Rank = 1 });
                items.Add(new LeaderboardItem { Name = "Bob", Score = 1340, Rank = 2 });
                items.Add(new LeaderboardItem { Name = "Charlie", Score = 1280, Rank = 3 });
                items.Add(new LeaderboardItem { Name = "Diana", Score = 1150, Rank = 4 });

                // 模拟当前用户 (You)
                myRank = 5;
                myPoints = 780;
                items.Add(new LeaderboardItem { Name = "Clove", Score = myPoints, Rank = myRank, IsCurrentUser = true });

                items.Add(new LeaderboardItem { Name = "Eve", Score = 760, Rank = 6 });
                items.Add(new LeaderboardItem { Name = "Frank", Score = 700, Rank = 7 });
            }
            else if (mode == "Class")
            {
                // 班级榜
                items.Add(new LeaderboardItem { Name = "2202", Score = 30020, Rank = 1 });
                myRank = 2;
                myPoints = 29600;
                items.Add(new LeaderboardItem { Name = "2303", Score = myPoints, Rank = myRank,IsCurrentUser = true });
                items.Add(new LeaderboardItem { Name = "2510", Score = 24500, Rank = 3 });
                items.Add(new LeaderboardItem { Name = "2405", Score = 23730, Rank = 4 });
                items.Add(new LeaderboardItem { Name = "2305", Score = 22280, Rank = 5});

                items.Add(new LeaderboardItem { Name = "2208", Score = 22140, Rank = 6 });
                items.Add(new LeaderboardItem { Name = "2503", Score = 20250, Rank = 7 });
            }
            else if (mode == "Dorm")
            {
                // 宿舍榜
                myRank = 1;
                myPoints = 2120;
                items.Add(new LeaderboardItem { Name = "520", Score = myPoints, Rank = myRank,IsCurrentUser = true });
                items.Add(new LeaderboardItem { Name = "421", Score = 2010, Rank = 2 });
                items.Add(new LeaderboardItem { Name = "329", Score = 1980, Rank = 3 });
                items.Add(new LeaderboardItem { Name = "230", Score = 1850, Rank = 4 });
                items.Add(new LeaderboardItem { Name = "305", Score = 1790, Rank = 5});
                items.Add(new LeaderboardItem { Name = "114", Score = 1570, Rank = 6 });
                items.Add(new LeaderboardItem { Name = "208", Score = 1430, Rank = 7 });
            }

            // 更新底部 "Your Rank" 部分
            MyRankLabel.Text = $"{myRank}th";
            MyPointsLabel.Text = $"{myPoints} pts";

            // 绑定数据到列表
            LeaderboardListView.ItemsSource = items;
        }

        // 数据模型类
        public class LeaderboardItem
        {
            public string Name { get; set; }
            public int Score { get; set; }
            public int Rank { get; set; }
            public bool IsCurrentUser { get; set; } // 用于标记是否是自己

            public string RankString => Rank <= 3 ? GetMedal(Rank) : $"{Rank}.";
            public string ScoreDisplay => $"{Score} pts";

            // 如果是自己，名字显示加粗或者特殊颜色（可选）
            public string NameColor => IsCurrentUser ? "#F9A825" : "#333333";

            private string GetMedal(int rank)
            {
                if (rank == 1) return "🥇";
                if (rank == 2) return "🥈";
                if (rank == 3) return "🥉";
                return rank.ToString();
            }
        }
    }
}