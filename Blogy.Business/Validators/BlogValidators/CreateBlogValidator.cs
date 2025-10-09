using Blogy.Business.DTOs.BlogDtos;
using FluentValidation;

namespace Blogy.Business.Validators.BlogValidators
{
    public class CreateBlogValidator : AbstractValidator<CreateBlogDto>
    {
        public CreateBlogValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık Boş Bırakılamaz.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama Boş Bırakılamaz.");

            RuleFor(x => x.CoverImageUrl)
                .NotEmpty().WithMessage("Kapak Resmi Boş Bırakılamaz.");

            RuleFor(x => x.BlogImage1Url)
                .NotEmpty().WithMessage("Blog Resmi 1 Boş Bırakılamaz.");

            RuleFor(x => x.BlogImage2Url)
                .NotEmpty().WithMessage("Blog Resmi 2 Boş Bırakılamaz.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Kategori Boş Bırakılamaz");
        }
    }
}
