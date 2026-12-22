using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class CommentManeger : IcommentServis
    {
        private readonly IcommentDal _comment;

        public CommentManeger(IcommentDal comment)
        {
            _comment = comment;
        }

        public void addcomment(comment comment) => _comment.insert(comment);

        public void deletecomment(comment comment) => _comment.delete(comment);

        public void updatecomment(comment comment) => _comment.update(comment);

        public comment? getbyID(int id) => _comment.getById(id);

        public List<comment> GETLİST(int id) =>
            _comment.getlisral(x => x.blogID == id && x.commentstatus == "true")
                    .OrderByDescending(x => x.commentDate).ToList();

        public List<comment> GetAll() =>
            _comment.getlisrall().OrderByDescending(x => x.commentDate).ToList();

        public int Count() => _comment.count();
    }
}
