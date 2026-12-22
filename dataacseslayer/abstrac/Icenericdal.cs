using System.Linq.Expressions;

namespace dataacseslayer.abstrac
{
    public interface Icenericdal<T> where T : class
    {
        void insert(T t);

        void delete(T t);

        void update(T t);

        List<T> getlisrall();

        T? getById(int id);

        List<T> getlisral(Expression<Func<T, bool>> filter);

        int count(Expression<Func<T, bool>>? filter = null);
    }
}
