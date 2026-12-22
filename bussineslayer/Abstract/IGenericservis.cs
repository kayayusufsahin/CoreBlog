namespace bussineslayer.Abstract
{
    public interface IGenericservis<T>
    {
        void Tadd(T t);

        void Tdelete(T t);

        void Tupdate(T t);

        List<T> GETLİST();

        T? TgetbyID(int id);
    }
}
