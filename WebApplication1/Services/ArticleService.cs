using Models;

namespace WebApplication1.Services
{
    public class ArticleService
    {
        private List<Article> _articles = [];
        public List<Article> GetArticles() {
            return _articles;
        }
        public Article AddArticle(Article article) { 
        _articles.Add(article);
            return article;
        }
    }
}
