using entity.conti;
using FluentValidation;

namespace bussineslayer.validationrules
{
    public class blogvalidator : AbstractValidator<blog>
    {
        public blogvalidator()
        {
            RuleFor(x => x.title).NotEmpty().WithMessage("Blog başlığını boş geçemezsiniz.")
                .MaximumLength(150).WithMessage("Başlık en fazla 150 karakter olabilir.");
            RuleFor(x => x.blogcontent).NotEmpty().WithMessage("Blog içeriğini boş geçemezsiniz.")
                .MinimumLength(20).WithMessage("Blog içeriği en az 20 karakter olmalıdır.");
            RuleFor(x => x.blogbüyükresim).NotEmpty().WithMessage("Blog görselini eklemeden geçemezsiniz.");
            RuleFor(x => x.katagoriID).GreaterThan(0).WithMessage("Lütfen bir kategori seçiniz.");
        }
    }

    public class katagorivalidator : AbstractValidator<katagori>
    {
        public katagorivalidator()
        {
            RuleFor(x => x.katagoriName).NotEmpty().WithMessage("Kategori adı boş geçilemez.")
                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir.");
        }
    }
}
