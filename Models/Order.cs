using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace MvcMusicStore.Models
{
    public class Order
    {
        [ScaffoldColumn(false)]
        public int OrderId { get; set; }

        [ScaffoldColumn(false)]
        public System.DateTime OrderDate { get; set; }

        [ScaffoldColumn(false)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [DisplayName("Имя")]
        [StringLength(160)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [DisplayName("Фамилия")]
        [StringLength(160)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Страна обязательна для заполнения")]
        [StringLength(40)]
        [DisplayName("Страна")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Город обязателен для заполнения")]
        [StringLength(40)]
        [DisplayName("Город")]
        public string City { get; set; }

        [Required(ErrorMessage = "Район обязателен для заполнения")]
        [StringLength(40)]
        [DisplayName("Район")]
        public string State { get; set; }

        [Required(ErrorMessage = "Адрес обязателен для заполнения")]
        [StringLength(70)]
        [DisplayName("Адрес")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Почтовый индекс обязателен для заполнения")]
        [DisplayName("Почтовый индекс")]
        [StringLength(10)]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [StringLength(24)]
        [DisplayName("Телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Электронная почта обязательна для заполнения")]
        [DisplayName("Электронная почта")]
        [RegularExpression(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}", ErrorMessage = "Электронная почта недействительна.")]
        //[DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [ScaffoldColumn(false)]
        public decimal Total { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }
    }
}
