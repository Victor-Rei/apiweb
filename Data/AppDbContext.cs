using Microsoft.EntityFrameworkCore;
using DBheartzAPI.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.ComponentModel.DataAnnotations.Schema;
using DBheartzAPI.DTO;
namespace DBheartzAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Comunidade> Comunidades { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Membro> Membros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Artista> Artistas { get; set; }
        public DbSet<MensagemChat> MensagemChats { get; set; }
        public DbSet<Mural> Murais  { get; set; }
        public DbSet<MensagemMural> MensagemMurais { get; set; }
        public DbSet<ArtistaFavorito> ArtistaFavoritos { get; set; }
        public DbSet<CurtidaMensagemMural> CurtidaMensagemMurais { get; set; }
        public DbSet<SeguidorUsuario> SeguidorUsuarios { get; set; }
        public DbSet<Show> Shows { get; set; }
        public DbSet<ArtistaShow> ArtistaShows { get; set; }
        public DbSet<Album> Albuns { get; set; }
        public DbSet<AlbumFavorito> AlbumFavoritos { get; set; }
        public DbSet<SeguidorArtista> SeguidorArtistas { get; set; }
        public DbSet<Foto> Fotos { get; set; }
        public DbSet<Denuncia> Denuncias { get; set; }
        public DbSet<UsuarioFoto> UsuarioFotos { get; set; }
        public DbSet<Musica> Musicas { get; set; }
        public DbSet<Quiz> Quizes { get; set; }
        public DbSet<MensagemArtista> MensagemArtistas { get; set; }
        public DbSet<CurtidaMensagemArtista> CurtidaMensagemArtistas { get; set; }
        public DbSet<Anexo> Anexos { get; set; }
        public DbSet<ComentarioAlbum> ComentarioAlbuns { get; set; }
        public DbSet<CurtidaComentarioAlbum> CurtidaComentarioAlbuns { get; set; }
        public DbSet<Pergunta> Perguntas { get; set; }
        public DbSet<Alternativa> Alternativas { get; set; }
        public DbSet<RespostaUsuario> RespostaUsuarios { get; set; }
        public DbSet<ShowFavorito> ShowFavoritos { get; set; }
        public DbSet<MusicaFavorito> MusicaFavoritos { get; set; }
        public DbSet<ComentarioMusica> ComentarioMusicas { get; set; }
        public DbSet<BloquearUsuario> BloquearUsuarios { get; set; }
        public DbSet<ComentarioShow> ComentarioShows { get; set; }
        public DbSet<CurtidaComentarioShow> CurtidaComentarioShows { get; set; }
        public DbSet<CurtidaComentarioMusica> CurtidaComentarioMusicas { get; set; }
        public DbSet<RespostaComentarioAlbum> RespostaComentarioAlbuns { get; set; }
        public DbSet<UsuarioDTO> UsuarioDTO { get; set; } // Só pra poder mapear
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           foreach (var entity in modelBuilder.Model.GetEntityTypes())
    {
        // ignorar tabelas com TableAttribute
        var tableAttr = entity.ClrType.GetCustomAttributes(typeof(TableAttribute), true).FirstOrDefault();
        if (tableAttr == null)
            entity.SetTableName(entity.DisplayName()); 
    }
            var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
     d => d.ToDateTime(TimeOnly.MinValue),     // Como salvar no banco (DateOnly -> DateTime)
     d => DateOnly.FromDateTime(d));           // Como ler do banco (DateTime -> DateOnly)

            modelBuilder.Entity<Funcionario>()
                .Property(f => f.Datacriacao)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("date");  // Diz que no banco é tipo date
            modelBuilder.Entity<Membro>().HasKey(op => new { op.CodComunidade, op.CodUsuario });
            modelBuilder.Entity<ArtistaFavorito>().HasKey(op => new { op.CodArtista, op.CodUsuario });
            modelBuilder.Entity<CurtidaMensagemMural>().HasKey(op => new { op.CodUsuario, op.CodMural });
            modelBuilder.Entity<SeguidorUsuario>().HasKey(op => new { op.CodSeguido, op.CodSeguidor });
            modelBuilder.Entity<ArtistaShow>().HasKey(op => new { op.CodArtista, op.CodShow });
            modelBuilder.Entity<AlbumFavorito>().HasKey(op => new { op.CodUsuario, op.CodAlbum });
            modelBuilder.Entity<SeguidorArtista>().HasKey(op => new { op.CodSeguidor, op.CodSeguido });
            modelBuilder.Entity<UsuarioFoto>().HasKey(op => new { op.CodUsuario, op.CodFoto });
            modelBuilder.Entity<CurtidaMensagemArtista>().HasKey(op => new { op.CodUsuario, op.CodMensagemArtista });
            modelBuilder.Entity<CurtidaComentarioAlbum>().HasKey(op => new { op.CodUsuario, op.CodComentarioAlbum });
            modelBuilder.Entity<RespostaUsuario>().HasKey(op => new { op.CodUsuario, op.CodPergunta });
            modelBuilder.Entity<ShowFavorito>().HasKey(op => new { op.CodUsuario, op.CodShow });
            modelBuilder.Entity<MusicaFavorito>().HasKey(op => new { op.CodUsuario, op.CodMusica });
            modelBuilder.Entity<BloquearUsuario>().HasKey(op => new { op.CodBloqueador, op.CodBloqueado });
            base.OnModelCreating(modelBuilder);
        }
    }
}









