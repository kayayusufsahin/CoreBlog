using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class katagoriManeger : Ikatagoriservis
    {
        private readonly IkatagoriDel _ıkatagoriDel;

        public katagoriManeger(IkatagoriDel ıkatagoriDel)
        {
            _ıkatagoriDel = ıkatagoriDel;
        }

        public katagori? TgetbyID(int id) => _ıkatagoriDel.getById(id);

        public List<katagori> GETLİST() => _ıkatagoriDel.getlisrall();

        public List<katagori> GetActive() => _ıkatagoriDel.getlisral(x => x.katagoristatus);

        public int Count() => _ıkatagoriDel.count();

        public void Tadd(katagori t) => _ıkatagoriDel.insert(t);

        public void Tdelete(katagori t) => _ıkatagoriDel.delete(t);

        public void Tupdate(katagori t) => _ıkatagoriDel.update(t);
    }
}
