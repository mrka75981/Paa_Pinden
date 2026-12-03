using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared.Models;
using System.Reflection.Emit;

namespace PaaPindenAPI.Data
{
    public class PaaPindenContext : IdentityDbContext<User>
    {
        public DbSet<ContentPicture> ContentPictures { get; set; }
        public DbSet<ContentVideo> ContentVideos { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<KnittingPost> KnittingPosts { get; set; }
        public DbSet<Project> Projects { get; set; }

        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatPicture> ChatPictures { get; set; }
        public DbSet<ChatRoom_Message> Chat_RoomMessages {get;set;}
        public DbSet<ChatRoom_Pictures> Chat_RoomPictures { get; set; }
        public PaaPindenContext(DbContextOptions<PaaPindenContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            List<IdentityUser> users = new List<IdentityUser>()
            {
                new User()
                {
                    Id = "84cd148c-e055-4d01-8a32-d06e7489e2a3",
                    UserName = "test",
                    NormalizedUserName = "TEST",
                    Email = "test@test.test",
                    NormalizedEmail = "TEST@TEST.TEST",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEDU5ss3/xPgY9SmYXgjbzqrnwgKE4cQpHkYP+zu0cfUKVes0+fsTo/Y1micgg+lFrQ==",
                    SecurityStamp = "E6PKSVRQKLTX6JM23QOOG7NSEMZAT47O",
                    ConcurrencyStamp = "451190ea-b605-4320-980a-6b863f169b73",
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = true,
                    AccessFailedCount = 0
                }
            };
            modelbuilder.Entity<User>().HasData(users);

            List<Project> projects = new List<Project>()
            {
                new Project()
                {
                    Id = 1,
                    Title = "Min nye halsedisse",
                    Note = null,
                    PicturePath = null,
                    Needle = "2mm",
                    YarnType = "Rødt garn",
                    Recipe = "big text",
                    Round = 0,
                    Stitch = 0,
                    UserId = "84cd148c-e055-4d01-8a32-d06e7489e2a3"
                }
            };
            modelbuilder.Entity<Project>().HasData(projects);

            modelbuilder.Entity<KnittingPost>();

            modelbuilder.Entity<Content>()
                .HasOne<KnittingPost>()
                .WithOne(k => k.KnittingPostContent)
                .HasForeignKey<Content>(c => c.KnittingPostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<ContentPicture>().HasKey(c => c.Path);

            modelbuilder.Entity<ContentPicture>()
                .HasOne<Content>()
                .WithMany(c => c.Pictures)
                .HasForeignKey(c => c.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<ContentVideo>().HasKey(c => c.Path);

            modelbuilder.Entity<ContentVideo>()
                .HasOne<Content>()
                .WithMany(c => c.Videos)
                .HasForeignKey(c => c.ContentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<Comment>()
                .HasOne<KnittingPost>()
                .WithMany(k => k.Comments)
                .HasForeignKey(c => c.CommentKnittingPostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelbuilder.Entity<Comment>()
           .HasOne<User>()
           .WithMany(u => u.Comments)
           .HasForeignKey(u => u.UserId)
           .OnDelete(DeleteBehavior.NoAction);

            modelbuilder.Entity<ChatRoom>()
                .HasOne<User>()
                .WithMany(u => u.ChatRooms)
                .HasForeignKey(u => u.UserId1)
                .OnDelete(DeleteBehavior.NoAction);

            modelbuilder.Entity<ChatRoom>()
           .HasOne<User>()
           .WithMany(u => u.ChatRooms)
           .HasForeignKey(u => u.UserId2)
           .OnDelete(DeleteBehavior.NoAction);

            modelbuilder.Entity<ChatMessage>()
                .HasOne<User>()
                .WithMany(c => c.ChatMessages)
                .HasForeignKey(c => c.UserId);

            modelbuilder.Entity<ChatPicture>()
                .HasOne<User>()
                .WithMany(c => c.ChatPictures)
                .HasForeignKey(c => c.UserId);

            modelbuilder.Entity<ChatPicture>().HasKey(c => c.Path);

            modelbuilder.Entity<ChatRoom_Message>(entity =>
            {
                entity.HasKey(e => e.MessageId);

                entity.HasOne(e => e.ChatMessage)
                .WithOne(c => c.LinkChatRoomMessage)
                .HasForeignKey<ChatRoom_Message>(e => e.MessageId)
                .IsRequired();

                entity.HasOne(e => e.ChatRoom)
                .WithMany(p => p.ChatMessages)
                .HasForeignKey(p => p.ChatId)
                .IsRequired();
            });

            modelbuilder.Entity<ChatRoom_Pictures>(entity =>
            {
                entity.HasKey(e => e.Path);

                entity.HasOne(e => e.ChatPicture)
                .WithOne(c => c.LinkChatRoomPicture)
                .HasForeignKey<ChatPicture>(e => e.Path)
                .IsRequired();

                entity.HasOne(e => e.ChatRoom)
                .WithMany(p => p.ChatPictures)
                .HasForeignKey(p => p.ChatId)
                .IsRequired();
            });


        }
    }
}