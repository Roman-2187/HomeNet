using HomeNetCore.Enums.Navigation;

namespace HomeNetCore.Interfaces.ViewModels.MainZone
{
    public interface ITitleBarVm
    {
        // 🔥 ВОЗВРАЩАЕМ ДВА ПАРАМЕТРА: Полная макро-картина для шапки и триггеров XAML!
        record MacroZoneChanged(MainTab ActiveZone, ClientSubTab ActiveClientTab);

        record ToggleWidescreen;
    }
}
