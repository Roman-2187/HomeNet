namespace HomeNetCore.Interfaces.ViewModels.UserZone
{
    public interface IDeviceSettingsVm
    {

        /// <summary>
        /// Событие: активная сессия пользователя успешно записана в SQLite (device_settings) и готова для синхронизации.
        /// </summary>
        // ReSharper disable once NotAccessedPositionalProperty.Global
        record SessionPersisted(Guid UserId);
    }
}
