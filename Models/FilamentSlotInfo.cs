namespace CrealitySparkXWidget.Models;

public class FilamentSlotInfo
{
    public int SlotIndex { get; set; }
    public string ColorHex { get; set; } = "#71717A";
    public string Material { get; set; } = "PLA";
    public bool IsActive { get; set; }
    public bool IsLoaded { get; set; } = true;
    public int? RemainingPercent { get; set; }

    public string SlotCode => $"T1{(char)('A' + Math.Max(0, SlotIndex - 1))}";
    public string DisplayName => $"{SlotCode} · {Material}";
}
