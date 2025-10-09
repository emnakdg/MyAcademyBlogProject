namespace Blogy.Business.DTOs.BlogDtos
{
    public class CreateBlogDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? BlogImage1Url { get; set; }
        public string? BlogImage2Url { get; set; }
        public int CategoryId { get; set; }
    }
}
