using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeNet.Models.Shared.Entity
{



    public partial class UserEntity : BaseEntity
    {

       // Текущее устройство пользователя. 
        // Клиент подставляет его из настроек при старте, а сервер по нему сразу 
        // понимает, с какого именно девайса прилетел запрос, без лишних поисков!
        [ObservableProperty]
        public partial Guid DeviceId { get; set; }
        public Guid SessionId { get; set; }




        // ==========================================
        // ОСТАЛЬНЫЕ ПЕРЕПИСЫВАЕМЫЕ ПОЛЯ ПРОФИЛЯ
        // ==========================================
        [ObservableProperty]
        public partial string? FirstName { get; set; }= string.Empty;

        [ObservableProperty]
        public partial string? LastName { get; set; }= string.Empty;

        [ObservableProperty]
        public partial string? PhoneNumber { get; set; }= string.Empty;

        [ObservableProperty]
        public partial string? Email { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? Password { get; set; }= string.Empty;

        [field: NotMapped]
        [ObservableProperty]
        public partial string ConfirmPassword { get; set; } = string.Empty;

       
    }
}


