using Blogy.Business.DTOs.CategoryDtos;
using Blogy.Business.DTOs.Common;

namespace Blogy.Business.DTOs.BlogDtos
{
    public class ResultBlogDto : BaseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public string BlogImage1Url { get; set; }
        public string BlogImage2Url { get; set; }
        public int CategoryId { get; set; }
        public ResultCategoryDto Category { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
