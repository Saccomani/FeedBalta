namespace Feed;

using System.Collections.ObjectModel;
using System.Windows.Input;

public class Post
{
    public string Author { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string UrlImage { get; set; }

    //Nova propriedade para tags e exemplo de conveters
    public string Tags { get; set; }
}

public class FeedViewModel : BaseViewModel
{
    public ObservableCollection<Post> Posts { get; set; }

    public ICommand LoadPostsCommand { get; }

    public FeedViewModel()
    {
        Posts = new ObservableCollection<Post>();
        LoadPostsCommand = new Command(LoadPosts);

        LoadPosts();
    }

    private void LoadPosts()
    {
        Posts.Clear();

        Posts.Add(new Post
        {
            Author = "Fulano de Tal",
            Title = "Bem-vindo ao mundo .net MAUI",
            Content = "Este é nosso primeiro post no aplicativo.",
            UrlImage="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTpVToIeS40IA12ELF6H-5ydnezu_kHW7tTjQ&s",
            Tags = "maui, ui, feed"
        });

        Posts.Add(new Post
        {
            Author = "Sistema",
            Title = "Atualização",
            Content = "Conheça todos os controles disponíveis no .net MAUI.",
            UrlImage="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ92VXwP2ME9mOgvEaEXbOBR6MUcDgbLUXcow&s",
            Tags = "maui, ui"
        });

        Posts.Add(new Post
        {
            Author = "Admin",
            Title = "Novidade",
            Content = "Você conhece bem a plataforma .net standard? Veja o que é e quais as vantagens de usar essa plataforma.",
            UrlImage="https://learn.microsoft.com/pt-br/dotnet/standard/library-guidance/media/cross-platform-targeting/platforms-netstandard.png",
            Tags = "backend, feed"
        });
    }
}