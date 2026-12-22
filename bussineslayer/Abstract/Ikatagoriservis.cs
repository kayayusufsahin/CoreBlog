using entity.conti;

namespace bussineslayer.Abstract
{
    public interface Ikatagoriservis : IGenericservis<katagori>
    {
        List<katagori> GetActive();

        int Count();
    }
}
