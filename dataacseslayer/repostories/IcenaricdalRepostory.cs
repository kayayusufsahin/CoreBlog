using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using System.Linq.Expressions;

namespace dataacseslayer.repostories
{
    public class IcenaricdalRepostory<T> : Icenericdal<T> where T : class
    {
        protected readonly context c;

        public IcenaricdalRepostory(context context)
        {
            c = context;
        }

        public void delete(T t)
        {
            c.Remove(t);
            c.SaveChanges();
        }

        public T? getById(int id)
        {
            return c.Set<T>().Find(id);
        }

        public List<T> getlisrall()
        {
            return c.Set<T>().ToList();
        }

        public void insert(T t)
        {
            c.Add(t);
            c.SaveChanges();
        }

        public List<T> getlisral(Expression<Func<T, bool>> filter)
        {
            return c.Set<T>().Where(filter).ToList();
        }

        public int count(Expression<Func<T, bool>>? filter = null)
        {
            return filter == null ? c.Set<T>().Count() : c.Set<T>().Count(filter);
        }

        public void update(T t)
        {
            c.Update(t);
            c.SaveChanges();
        }
    }
}
