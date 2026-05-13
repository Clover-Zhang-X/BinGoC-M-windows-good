using Microsoft.Maui.Controls;
using System;

namespace BinGo
{
    public partial class RewardPage : ContentPage
    {
        private int currentPoints = 1200;

        private readonly int[] itemCosts = { 1000, 2000, 3000, 4000 };

        public RewardPage()
        {
            InitializeComponent();
            UpdatePointsUI(); 
        }

        private void OnRedeemClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            int cost = 0;
            string itemName = "";
            if (button == RedeemBtn1)
            {
                cost = itemCosts[0];
                itemName = "Succulent Plant";
            }
            else if (button == RedeemBtn2)
            {
                cost = itemCosts[1];
                itemName = "Notebook Set";
            }
            else if (button == RedeemBtn3)
            {
                cost = itemCosts[2];
                itemName = "Eco Tote Bag";
            }
            else if (button == RedeemBtn4)
            {
                cost = itemCosts[3];
                itemName = "PE Pass";
            }

            if (currentPoints >= cost)
            {
                currentPoints -= cost;
                UpdatePointsUI();

                DisplayAlert("Success", $"You have successfully redeemed {itemName}!\nRemaining Points: {currentPoints}", "OK");

            }
            else
            {
                int needed = cost - currentPoints;
                DisplayAlert("Insufficient Points",
                    $"You need {needed} more points to redeem {itemName}.\nYour current points: {currentPoints}",
                    "OK");
            }
        }
        private void UpdatePointsUI()
        {
            if (MyPointsLabel != null)
            {
                MyPointsLabel.Text = currentPoints.ToString();
            }
        }
    }
}