using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MvcMusicStore.Models
{
    public class Album
    {
        [ScaffoldColumn(false)]
        public int AlbumId { get; set; }

        [DisplayName("Жанр")]
        public int GenreId { get; set; }

        [DisplayName("Исполнитель")]
        public int ArtistId { get; set; }

        [Required(ErrorMessage = "Требуется название альбома")]
        [StringLength(160)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Требуется цена")]
        [Range(0.01, 100.00,
            ErrorMessage = "Цена должна быть от 0,01 до 100,00")]
        public decimal Price { get; set; }

        [DisplayName("URL-адрес обложки альбома")]
        [StringLength(1024)]
        public string AlbumArtUrl { get; set; }

        [ValidateNever]
        public Genre Genre { get; set; }

        [ValidateNever]
        public Artist Artist { get; set; }

        [ValidateNever]
        public virtual List<OrderDetail> OrderDetails { get; set; }

    }
}
