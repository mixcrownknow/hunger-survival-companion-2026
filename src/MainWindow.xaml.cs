using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace HungerCompanion;

/// <summary>
/// Main window of the HUNGER survival companion.
/// Hosts the extraction routes, the merchant tracker and the co-op role reference.
/// </summary>
public partial class MainWindow : Window
{
    private readonly RoutePlanner _routePlanner = new RoutePlanner();

    private readonly MerchantTracker _merchantTracker = new MerchantTracker();

    private readonly CoopRoles _coopRoles = new CoopRoles();

    public MainWindow()
    {
        InitializeComponent();

        ExtractionDataGrid.ItemsSource = _routePlanner.GetExtractionPoints();
        CoopRolesListBox.ItemsSource = _coopRoles.GetRoles();

        if (ExtractionDataGrid.Items.Count > 0)
        {
            ExtractionDataGrid.SelectedIndex = 0;
        }

        UpdateSuggestions();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _merchantTracker.Load();
        RefreshMerchantData();

        StoragePathTextBlock.Text = "Price file: " + _merchantTracker.StoragePath;
    }

    private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MainTabControl == null || e.Source != MainTabControl)
        {
            return;
        }

        if (MainTabControl.SelectedIndex == 1 && MerchantDataGrid != null)
        {
            RefreshMerchantData();
        }

        if (MainTabControl.SelectedIndex == 2 && CoopRolesListBox != null && CoopRolesListBox.ItemsSource == null)
        {
            CoopRolesListBox.ItemsSource = _coopRoles.GetRoles();
        }
    }

    private void CoopModeCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        UpdateSuggestions();
    }

    private void UpdateSuggestions()
    {
        bool isCoop = CoopModeCheckBox.IsChecked == true;
        SuggestionsListBox.ItemsSource = _routePlanner.GetRouteSuggestions(isCoop);
    }

    private void ExtractionDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ExtractionDataGrid.SelectedItem is ExtractionPoint point)
        {
            ExtractionDetailsTextBlock.Text =
                point.Name + " · Risk " + point.RiskLevel + "/5 · " + point.RecommendedFor + Environment.NewLine +
                point.Notes;
        }
    }

    private void LogPriceButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(MerchantTextBox.Text) || string.IsNullOrWhiteSpace(ItemTextBox.Text))
        {
            BestSellTextBlock.Text = "Enter a merchant name and an item name.";
            return;
        }

        if (!int.TryParse(BuyPriceTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int buyPrice) ||
            !int.TryParse(SellPriceTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int sellPrice))
        {
            BestSellTextBlock.Text = "Enter whole numbers for the buy and sell price.";
            return;
        }

        _merchantTracker.LogPrice(MerchantTextBox.Text, ItemTextBox.Text, buyPrice, sellPrice);

        RefreshMerchantData();
        UpdateBestSell();
    }

    private void ShowHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshMerchantData();
    }

    private void BestSellButton_Click(object sender, RoutedEventArgs e)
    {
        UpdateBestSell();
    }

    private void RefreshMerchantData()
    {
        if (MerchantDataGrid == null || ItemTextBox == null)
        {
            return;
        }

        string item = ItemTextBox.Text.Trim();

        if (string.IsNullOrEmpty(item))
        {
            MerchantDataGrid.ItemsSource = _merchantTracker.GetEntries();
        }
        else
        {
            MerchantDataGrid.ItemsSource = _merchantTracker.GetPriceHistory(item);
        }
    }

    private void UpdateBestSell()
    {
        string item = ItemTextBox.Text.Trim();
        PriceEntry best = _merchantTracker.GetBestSellPrice(item);

        if (best == null)
        {
            string label = string.IsNullOrEmpty(item) ? "the selected item" : item;
            BestSellTextBlock.Text = "No price entries for " + label + " yet.";
            return;
        }

        BestSellTextBlock.Text =
            "Best sell: " + best.Merchant + " at " + best.SellPrice + " for " + best.Item +
            " (buy " + best.BuyPrice + ", logged " + best.Timestamp.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + ")";
    }
}
