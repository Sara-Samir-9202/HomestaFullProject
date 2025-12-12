

namespace  HomeFinish.Application.Review.DTOs
{
    public class ReviewResponseDto
    {
        public int ReviewId { get; set; }
        public string Comment { get; set; } = null!;
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }
        public string UserName { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string StoreName { get; set; } = null!;
    }

}
