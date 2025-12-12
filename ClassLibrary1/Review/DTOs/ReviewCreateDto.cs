

namespace HomeFinish.Application.Review.DTOs
{
    public class ReviewCreateDto
    {
        public string Comment { get; set; } = null!;
        public int Rating { get; set; }
        public string UserId { get; set; } = null!;
        public int ProductId { get; set; }
        public int StoreId { get; set; }
    }

}
