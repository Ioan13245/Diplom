using Diplom_Leontiev.Data.Models;

namespace Diplom_Leontiev.Data
{
    public class ArticleService
    {
        private List<Article> articles = new List<Article>();

        public void AddArticle(Article article)
        {
            article.Id = articles.Count + 1;
            article.DateTime = DateTime.Now;
            articles.Add(article);
        }

        public List<Article> GetArticles()
        {
            return articles;
        }
    }
}
