using ChattingAppBackEnd.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChattingAppBackEnd.DataBase
{
    public class ChattingDBContext : DbContext
    {
        public ChattingDBContext(DbContextOptions<ChattingDBContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ChatRoom> ChatRoom { get; set; }
        public DbSet<UserChatRoom> UserChatRoom { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<UserChatRoom>()
                .HasOne(x => x.User)
                .WithMany(u => u.UserChatRooms)
                .HasForeignKey(x => x.UserId);

            modelBuilder.Entity<UserChatRoom>()
                .HasOne(x => x.ChatRoom)
                .WithMany(c => c.UserChatRooms)
                .HasForeignKey(x => x.ChatRoomId);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(x => x.ChatRoom)
                .WithMany(c => c.Messages)
                .HasForeignKey(x => x.ChatRoomId);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(x => x.User)
                .WithMany(x => x.Messages)
                .HasForeignKey(x => x.UserId);


        }
    }
}
