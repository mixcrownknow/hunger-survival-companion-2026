using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace HungerCompanion;

/// <summary>
/// Merchant price tracker for the companion.
/// Keeps price entries in memory and saves them as a JSON file in the user application data folder.
/// </summary>
public class MerchantTracker
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    private readonly List<PriceEntry> _entries = new List<PriceEntry>();

    public MerchantTracker()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "HungerCompanion");

        StoragePath = Path.Combine(folder, "prices.json");
    }

    public string StoragePath { get; }

    /// <summary>
    /// Records one merchant price observation and saves the file.
    /// </summary>
    public void LogPrice(string merchant, string item, int buyPrice, int sellPrice)
    {
        if (string.IsNullOrWhiteSpace(merchant) || string.IsNullOrWhiteSpace(item))
        {
            return;
        }

        _entries.Add(new PriceEntry
        {
            Merchant = merchant.Trim(),
            Item = item.Trim(),
            BuyPrice = Math.Max(buyPrice, 0),
            SellPrice = Math.Max(sellPrice, 0),
            Timestamp = DateTime.Now
        });

        Save();
    }

    /// <summary>
    /// Returns the price history for one item, newest first.
    /// </summary>
    public List<PriceEntry> GetPriceHistory(string item)
    {
        List<PriceEntry> history = new List<PriceEntry>();

        if (string.IsNullOrWhiteSpace(item))
        {
            return history;
        }

        string needle = item.Trim();

        foreach (PriceEntry entry in _entries)
        {
            if (string.Equals(entry.Item, needle, StringComparison.OrdinalIgnoreCase))
            {
                history.Add(entry);
            }
        }

        history.Sort((left, right) => right.Timestamp.CompareTo(left.Timestamp));

        return history;
    }

    /// <summary>
    /// Returns the entry with the highest sell price for one item, or null when there is no entry.
    /// </summary>
    public PriceEntry GetBestSellPrice(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            return null;
        }

        string needle = item.Trim();
        PriceEntry best = null;

        foreach (PriceEntry entry in _entries)
        {
            if (!string.Equals(entry.Item, needle, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (best == null || entry.SellPrice > best.SellPrice)
            {
                best = entry;
            }
        }

        return best;
    }

    /// <summary>
    /// Returns a copy of all recorded entries.
    /// </summary>
    public List<PriceEntry> GetEntries()
    {
        return new List<PriceEntry>(_entries);
    }

    /// <summary>
    /// Loads the price file. A missing or unreadable file leaves the tracker empty.
    /// </summary>
    public void Load()
    {
        try
        {
            if (!File.Exists(StoragePath))
            {
                return;
            }

            string json = File.ReadAllText(StoragePath);
            List<PriceEntry> stored = JsonSerializer.Deserialize<List<PriceEntry>>(json, Options);

            if (stored == null)
            {
                return;
            }

            _entries.Clear();
            _entries.AddRange(stored);
        }
        catch (Exception)
        {
            // A broken file must not stop the companion. The in-memory list stays as it is.
        }
    }

    /// <summary>
    /// Saves the price entries to the JSON file.
    /// </summary>
    public void Save()
    {
        try
        {
            string folder = Path.GetDirectoryName(StoragePath);

            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(_entries, Options);
            File.WriteAllText(StoragePath, json);
        }
        catch (Exception)
        {
            // The price history stays in memory when the file cannot be written.
        }
    }
}
